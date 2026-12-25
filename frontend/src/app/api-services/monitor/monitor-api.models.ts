// Polja odgovaraju JSON odgovorima iz BabyMonitor.API Swaggera.
export interface Sensor {
  id: number;
  type: 'Temperature' | 'Light' | 'Sound' | 'AirQuality';
  isEnabled: boolean;
}
export interface LatestReading {
  sensorId: number;
  sensorName: string | null;
  value: number | null;
  unit: string | null;
  recordedAt: string | null;
  lastLongSoundEventId?: number | null;
  lastLongSoundEventAt?: string | null;
}
export interface Reading {
  id: number;
  sensorId: number;
  value: number;
  recordedAt: string;
}
export interface Device {
  id: number;
  name: string | null;
  type: 'Light' | 'Fan' | 'Buzzer';
  isEnabled: boolean;
  isOn: boolean | null;
  lastUpdatedAt: string | null;
}
export interface PendingCommand {
  id: number;
  actuatorId: number;
  desiredState: boolean;
}
export interface Notice {
  id: number;
  title: string | null;
  message: string | null;
  severity: 'Info' | 'Warning';
  isRead: boolean;
  createdAt: string;
}
export interface Page<T> {
  items: T[] | null;
  pageNumber: number;
  totalPages: number;
  totalCount: number;
}
