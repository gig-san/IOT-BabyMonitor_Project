import { DestroyRef, inject, Injectable } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { catchError, finalize, forkJoin, interval, of, switchMap } from 'rxjs';
import { MonitorApiService } from '../../api-services/monitor/monitor-api.service';
import { LatestReading, Sensor } from '../../api-services/monitor/monitor-api.models';
import { SessionService } from '../../core/services/session.service';
import { numberText, timestamp } from './display';
import {
  level,
  lightDescription,
  lightLabels,
  Sample,
  soundMode,
  SoundMode,
} from './sensor-status';
import { WakeLogService } from './wake-log.service';

@Injectable()
export class RoomService {
  private api = inject(MonitorApiService);
  private destroy = inject(DestroyRef);

  session = inject(SessionService);
  log = inject(WakeLogService);

  checked = Date.now();

  temperature = 'Bez očitanja';
  light = 'Bez očitanja';
  airQuality = 'Bez očitanja';

  mode: SoundMode = 'missing';

  busy = false;
  error = '';

  promptAt: number | null = null;
  seen = false;

  private dismissed = false;
  private ignoreThrough = 0;
  private sensors: Sensor[] = [];
  private intervalMs = 1000;
  private lastConfig = 0;
  private lastSound: number | null = null;
  private lastLongSoundEventId: number | null = null;

  get sound() {
    if (this.mode === 'missing') return 'Bez očitanja';
    if (this.mode === 'quiet') return 'Tiho je';
    if (this.mode === 'short') return 'Kratak zvuk';

    return this.promptAt === null
      ? 'Čuje se zvuk'
      : 'Mogući plač';
  }

  start() {
    if (this.session.demo) {
      this.temperature = '22,8 °C';
      this.light = lightLabels[1];
      this.airQuality = 'Zrak je čist';

      this.simulate('quiet');

      return;
    }

    this.refresh();

    interval(2000)
      .pipe(takeUntilDestroyed(this.destroy))
      .subscribe(() => {
        if (!document.hidden) this.refresh();
      });
  }

  simulate(mode: SoundMode) {
    if (!this.session.demo) return;

    this.checked = Date.now();

    if (mode !== 'long') this.promptAt = null;

    this.apply(mode, this.checked);
  }

  private apply(mode: SoundMode, time: number) {
    this.mode = mode;

    if (
      mode === 'quiet' ||
      (mode === 'short' && this.session.demo)
    ) {
      this.dismissed = false;
    }

    if (
      mode === 'long' &&
      !this.dismissed &&
      !this.log.active &&
      this.promptAt === null
    ) {
      this.promptAt = time;
      this.seen = false;
    }
  }

  confirm() {
    if (this.promptAt === null) return;

    this.log.confirm(this.promptAt);
    this.dismiss();
  }

  dismiss() {
    this.promptAt = null;
    this.ignoreThrough = this.lastSound ?? 0;
    this.dismissed = this.mode === 'long';

    if (this.session.demo) this.simulate('quiet');
  }

  sleep() {
    this.log.finish();
    this.ignoreThrough = this.lastSound ?? 0;
    this.dismissed = this.mode === 'long';

    if (this.session.demo) this.simulate('quiet');
  }

  private config() {
    if (Date.now() - this.lastConfig < 60000)
      return of(null);

    return forkJoin({
      sensors: this.api.sensors().pipe(
        catchError(() => of(this.sensors))
      ),
      settings: this.api.settings().pipe(
        catchError(() => of(null))
      ),
    });
  }

  refresh() {
    if (this.session.demo || this.busy) return;

    this.busy = true;

    forkJoin({
      config: this.config(),
      readings: this.api.latest(),
    })
      .pipe(
        switchMap(({ config, readings }) => {
          if (config) {
            this.sensors = config.sensors ?? [];

            const seconds =
              config.settings?.readingIntervalSeconds;

            if (seconds && seconds > 0) {
              this.intervalMs = seconds * 1000;
            }

            this.lastConfig = Date.now();
          }

          this.error = '';
          this.checked = Date.now();

          const temp = this.find(
            readings,
            'Temperature',
            /temp/i
          );

          const light = this.find(
            readings,
            'Light',
            /svjet|svet|light|ldr/i
          );

          const sound = this.find(
            readings,
            'Sound',
            /zvuk|buk|sound|noise|mikrofon/i
          );

          const air = this.find(
            readings,
            'AirQuality',
            /zrak|air|mq/i
          );

          // TEMPERATURA

          this.temperature =
            temp?.value != null
              ? numberText(temp.value) + ' °C'
              : 'Bez očitanja';

          // SVJETLOST

          this.light =
            light?.value != null
              ? lightDescription(level(light.value, light.unit))
              : 'Bez očitanja';

          // KVALITET ZRAKA

          if (air?.value == null) {
            this.airQuality = 'Bez očitanja';
          } else if (air.value > 250) {
            this.airQuality = 'Zrak nije čist';
          } else if (air.value < 200) {
            this.airQuality = 'Zrak je čist';
          } else if (this.airQuality === 'Bez očitanja') {
            this.airQuality = 'Na granici';
          }

          // ZVUK: trajanje određuje ESP32; historija HTTP očitanja nije tajmer.
          this.updateSound(sound);
          return of(null);
        }),

        takeUntilDestroyed(this.destroy),

        finalize(() => (this.busy = false))
      )
      .subscribe({
        error: () => {
          this.temperature = 'Bez očitanja';
          this.light = 'Bez očitanja';
          this.airQuality = 'Bez očitanja';

          this.mode = 'missing';
          this.lastSound = null;

          this.error =
            'Osvježavanje nije uspjelo. Provjeri vezu i pokušaj ponovo.';
        },
      });
  }

  private updateSound(sound?: LatestReading) {
    if (!sound?.recordedAt || sound.value === null) {
      this.lastSound = null;
      this.dismissed = false;
      this.mode = 'missing';
      return;
    }

    const time = timestamp(sound.recordedAt);
    const eventId = sound.lastLongSoundEventId;
    const eventAt = sound.lastLongSoundEventAt
      ? timestamp(sound.lastLongSoundEventAt)
      : NaN;

    // Backend zadrži posljednji događaj i nakon novih, običnih mjerenja.
    // Jedan događaj se obrađuje jednom, ne pri svakom osvježavanju.
    if (
      typeof eventId === 'number' &&
      Number.isSafeInteger(eventId) &&
      eventId > 0 &&
      eventId !== this.lastLongSoundEventId
    ) {
      this.lastLongSoundEventId = eventId;
      const age = Date.now() - eventAt;

      // Stariji događaji ostaju u obavijestima, bez ponovnog otvaranja popupa.
      if (
        Number.isFinite(eventAt) &&
        age >= -5000 &&
        age <= 60000 &&
        eventAt > this.ignoreThrough
      ) {
        this.lastSound = time;
        this.dismissed = false;
        this.apply('long', eventAt);
        return;
      }
    }

    if (this.lastSound === time) return;
    this.lastSound = time;

    const latest: Sample = {
      time,
      level: level(sound.value, sound.unit),
    };

    // Samo posljednji uzorak ne može dokazati trajanje zvuka.
    // Koristi ga za prikaz tišine ili kratkog zvuka.
    this.apply(soundMode([latest], this.intervalMs), time);
  }

  private find(
    rows: LatestReading[],
    type: Sensor['type'],
    pattern: RegExp
  ) {
    const candidates = rows.filter((r) => {
      const sensor = this.sensors.find(
        (s) => s.id === r.sensorId
      );

      if (
        sensor
          ? !(sensor.isEnabled && sensor.type === type)
          : !pattern.test(r.sensorName ?? '')
      ) {
        return false;
      }

      if (!r.recordedAt || !Number.isFinite(r.value)) {
        return false;
      }

      const age = Date.now() - timestamp(r.recordedAt);

      return (
        age >= -5000 &&
        age <= Math.max(30000, this.intervalMs * 3)
      );
    });

    return candidates.sort(
      (a, b) =>
        timestamp(b.recordedAt!) - timestamp(a.recordedAt!)
    )[0];
  }
}