import { inject, Injectable } from '@angular/core';
import { SessionService } from '../../core/services/session.service';
import { dateText } from './display';

export interface Wake {
  start: number;
  end: number | null;
}

// Jedan dnevnik za vrijeme prijave. U demo režimu nikada ne otvaramo stvarni dnevnik.
@Injectable()
export class WakeLogService {
  private session = inject(SessionService);
  private key = 'baby-monitor.wakes.v1.' + encodeURIComponent(this.session.username);
  records: Wake[] = [];
  warning = '';

  constructor() {
    if (this.session.demo) {
      const now = Date.now();
      this.records = [
        [84, 14],
        [301, 9],
        [512, 22],
        [1055, 16],
        [1620, 8],
        [1930, 13],
        [2280, 6],
      ].map(([ago, minutes]) => ({
        start: now - ago * 60000,
        end: now - (ago - minutes) * 60000,
      }));
      return;
    }
    try {
      const data: unknown = JSON.parse(localStorage.getItem(this.key) ?? '[]');
      if (
        !Array.isArray(data) ||
        !data.every(
          (r, i) =>
            r &&
            Number.isSafeInteger(r.start) &&
            r.start > 0 &&
            ((i === 0 && r.end === null) || (Number.isSafeInteger(r.end) && r.end >= r.start)),
        )
      )
        throw Error();
      this.records = data;
    } catch {
      this.warning = 'Ne mogu otvoriti lokalni dnevnik. Nova buđenja ostaju samo do odjave.';
    }
  }

  get active(): Wake | undefined {
    return this.records[0]?.end === null ? this.records[0] : undefined;
  }

  get count24() {
    return this.records.filter((r) => r.start >= Date.now() - 86400000).length;
  }

  groups() {
    const days = new Map<string, Wake[]>();
    for (const record of this.records) {
      const name = dateText(record.start);
      if (!days.has(name)) days.set(name, []);
      days.get(name)!.push(record);
    }
    return Array.from(days, ([day, entries]) => ({ day, entries }));
  }

  confirm(time: number) {
    if (this.active) return;
    const start = Math.max(this.records[0]?.end ?? 0, Math.min(Date.now(), time));
    this.records = [{ start, end: null }, ...this.records];
    this.save();
  }

  finish() {
    const current = this.active;
    if (!current) return;
    current.end = Math.max(current.start, Date.now());
    this.save();
  }

  private save() {
    if (this.session.demo || this.warning) return;
    try {
      localStorage.setItem(this.key, JSON.stringify(this.records));
    } catch {
      this.warning = 'Preglednik ne može sačuvati promjene. Trenutno su vidljive samo do odjave.';
    }
  }
}
