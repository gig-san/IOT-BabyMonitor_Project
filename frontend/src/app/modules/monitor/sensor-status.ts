// Radne vrijednosti dok ne izmjerimo stvarne raspone na ESP32.
// Veće očitanje ovdje znači više svjetla ili glasniji zvuk.
export const calibration = {
  maxValue: 4095,
  reverseLight: false,
  lightLimits: [10 / 4095, 100 / 4095, 300 / 4095],
  soundLimit: 150 / 4095,
};

export const lightLabels = ['Potpuni mrak', 'Malo je svjetla', 'Svijetlo je', 'Baš je svijetlo'];
export type SoundMode = 'quiet' | 'short' | 'long' | 'missing';
export type Sample = { time: number; level: number };

// Ako ESP32 šalje postotak, obrađujemo ga na istoj skali kao sirovo očitanje.
export function level(value: number, unit: string | null): number {
  const maximum = unit?.trim() === '%' ? 100 : calibration.maxValue;
  return Math.max(0, Math.min(1, value / maximum));
}

export function lightDescription(fraction: number) {
  const brightness = calibration.reverseLight ? 1 - fraction : fraction;
  const i = calibration.lightLimits.filter((limit) => brightness >= limit).length;
  return lightLabels[i];
}

// Dva osvježavanja ekrana s istim mjerenjem nisu dva zvuka.
export function soundMode(samples: Sample[], intervalMs: number): SoundMode {
  const sorted = samples
    .filter(s => Number.isFinite(s.time) && Number.isFinite(s.level))
    .sort((a, b) => b.time - a.time);

  if (!sorted.length) return 'missing';

  const latest = sorted[0];

  if (latest.level < calibration.soundLimit)
    return 'quiet';

  let previous = latest;
  let count = 1;

  for (const sample of sorted.slice(1)) {
    const gap = previous.time - sample.time;

    if (gap <= 0) continue;
    if (gap > intervalMs * 2.5) break;
    if (sample.level < calibration.soundLimit) break;

    previous = sample;
    count++;

    if (count >= 3 && latest.time - sample.time > 2000)
      return 'long';
  }

  return 'short';
}

export function safeNotice(text: string | null) {
  // Server ponekad u tekst uključi i sirovo očitanje.
  const content = text ?? '';
  const clean = content
    .replace(/(?:[=:·–-]?\s*[-+]?\d+(?:[.,]\d+)?\s*|\b)(?:ADC|dBA?|lux|lx|raw)\b/gi, '')
    .replace(/\(\s*\)/g, '')
    .replace(/\s+([.,!?])/g, '$1')
    .trim();
  if (/zvuk|šum|buka|jačin|svjet|osvjet|light|sound|noise|ldr/i.test(clean)) {
    return clean.replace(/\s*\d+(?:[.,]\d+)?\s*%/g, '').replace(/\s*[=:–-]\s*$/, '');
  }
  return clean;
}
