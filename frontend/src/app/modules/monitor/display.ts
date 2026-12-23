// DateTime iz SQLite može doći bez završnog Z. Za vrijeme bez zone pretpostavljamo UTC.
export function localTime(date?: string | null, withDay = false): string {
  if (!date) return 'Bez očitanja';
  return clock(timestamp(date), withDay);
}

export function timestamp(date: string): number {
  const utc = /T/.test(date) && !/(Z|[+-]\d\d:\d\d)$/i.test(date) ? date + 'Z' : date;
  return Date.parse(utc);
}

export function clock(value: number, withDay = false) {
  const t = new Date(value);
  if (!Number.isFinite(t.getTime())) return '—';
  const two = (n: number) => String(n).padStart(2, '0');
  const day = withDay ? two(t.getDate()) + '.' + two(t.getMonth() + 1) + '.  ' : '';
  return day + two(t.getHours()) + ':' + two(t.getMinutes());
}

export function numberText(n?: number | null): string {
  if (n == null || !Number.isFinite(n)) return '—';
  return n.toLocaleString('bs-BA', { maximumFractionDigits: 2, useGrouping: false }).replace('.', ',');
}

export function dateText(value: number, relative = true) {
  const date = new Date(value);
  const today = new Date();
  const yesterday = new Date();
  yesterday.setDate(today.getDate() - 1);
  if (relative && date.toDateString() === today.toDateString()) return 'Danas';
  if (relative && date.toDateString() === yesterday.toDateString()) return 'Jučer';
  return date.getDate() + '. ' + (date.getMonth() + 1) + '. ' + date.getFullYear() + '.';
}
export function duration(start: number, end: number | null) {
  if (end === null) return 'U toku';
  const minutes = Math.floor((end - start) / 60000);
  if (minutes === 0) return 'Kraće od minute';
  if (minutes < 60) return minutes + ' min';
  return Math.floor(minutes / 60) + ' h' + (minutes % 60 ? ' ' + (minutes % 60) + ' min' : '');
}
