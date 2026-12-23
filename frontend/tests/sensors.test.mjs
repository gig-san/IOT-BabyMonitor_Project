import { test } from 'node:test';
import assert from 'node:assert/strict';
import {
  level,
  lightDescription,
  safeNotice,
  soundMode,
} from '../src/app/modules/monitor/sensor-status.ts';
import { duration } from '../src/app/modules/monitor/display.ts';

const samples = (...levels) =>
  levels.map((value, index) => ({ time: 20000 - index * 5000, level: value }));
test('Tišina, jedan ili dva glasna uzorka ne pokreću upozorenje', () => {
  assert.equal(soundMode([], 5000), 'missing');
  assert.equal(soundMode(samples(0.01), 5000), 'quiet');
  assert.equal(soundMode(samples(0.9, 0.01, 0.01), 5000), 'short');
  assert.equal(soundMode(samples(0.9, 0.8), 5000), 'short');
});
test('Trajan ili ponovljen zvuk mora uključiti najnovije očitanje', () => {
  assert.equal(soundMode(samples(0.7, 0.8, 0.9), 5000), 'long');
  assert.equal(soundMode(samples(0.7, 0, 0.9, 0.7), 5000), 'long');
  assert.equal(soundMode(samples(0, 0.7, 0.9, 0.7), 5000), 'quiet');
});
test('Isti uzorak i prekid u mjerenju ne računaju se kao trajan zvuk', () => {
  const [r] = samples(1);
  assert.equal(soundMode([r, r, r], 5000), 'short');
  assert.equal(soundMode([r, { time: 0, level: 1 }, { time: 5000, level: 1 }], 5000), 'short');
});
test('Četiri opisa svjetlosti', () => {
  assert.deepEqual(
    [0, 10, 40, 75].map((n) => lightDescription(level(n, '%'))),
    ['Potpuni mrak', 'Malo je svjetla', 'Svijetlo je', 'Baš je svijetlo'],
  );
  assert.equal(lightDescription(level(4095, 'ADC')), 'Baš je svijetlo');
});
test('Tekst obavijesti sakriva jačinu zvuka i svjetlosti', () => {
  for (const text of ['Zvuk 900 ADC', 'Zvuk 64dB', 'Svjetlost 900 lux', 'Svjetlost 50 %']) {
    assert.doesNotMatch(safeNotice(text), /\d|ADC|lux|dB|%/);
  }
  assert.equal(safeNotice('Temperatura 23 °C'), 'Temperatura 23 °C');
});
test('Trajanje otvorenog i završenog buđenja', () => {
  assert.equal(duration(2000, null), 'U toku');
  assert.equal(duration(2000, 6000), 'Kraće od minute');
  assert.equal(duration(0, 3720000), '1 h 2 min');
});
