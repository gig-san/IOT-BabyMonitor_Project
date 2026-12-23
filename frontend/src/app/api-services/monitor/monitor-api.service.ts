import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { of } from 'rxjs';
import { SessionService } from '../../core/services/session.service';
import { environment } from '../../../environments/environment';
import { DemoData } from './demo-data';
import {
  Device,
  LatestReading,
  Notice,
  Page,
  PendingCommand,
  Reading,
  Sensor,
} from './monitor-api.models';

@Injectable({ providedIn: 'root' })
export class MonitorApiService {
  private http = inject(HttpClient);
  private session = inject(SessionService);
  private api = environment.apiUrl;
  private demo = new DemoData();

  resetDemo() {
    this.demo = new DemoData();
  }

  // Ova mjerenja tražimo samo nakon stvarne prijave.
  latest() {
    return this.http.get<LatestReading[]>(this.api + '/SensorReadings/latest');
  }

  sensors() {
    return this.http.get<Sensor[]>(this.api + '/sensors');
  }

  settings() {
    return this.http.get<{ readingIntervalSeconds: number }>(this.api + '/MonitorSettings');
  }

  recentSound(sensorId: number) {
    return this.http.get<Page<Reading>>(this.api + '/SensorReadings/history', {
      params: { SensorId: sensorId, PageNumber: 1, PageSize: 8 },
    });
  }

  devices() {
    if (this.session.demo) return of(this.demo.devices);
    return this.http.get<Device[]>(this.api + '/Actuators');
  }

  pending() {
    if (this.session.demo) return of<PendingCommand[]>([]);
    return this.http.get<PendingCommand[]>(this.api + '/DeviceCommands/pending');
  }

  sendCommand(actuatorId: number, desiredState: boolean) {
    if (this.session.demo) {
      const device = this.demo.devices.find((d) => d.id === actuatorId);
      if (device) device.isOn = desiredState;
      return of(0);
    }
    // Prihvaćena komanda čeka potvrdu ESP32. Frontend ne potvrđuje njeno izvršenje.
    return this.http.post<number>(this.api + '/DeviceCommands', { actuatorId, desiredState });
  }

  unreadCount() {
    if (this.session.demo) return of(0);
    return this.http.get<number>(this.api + '/Notifications/unread-count');
  }

  notices(page: number) {
    if (this.session.demo)
      return of<Page<Notice>>({ items: [], pageNumber: 1, totalPages: 1, totalCount: 0 });
    return this.http.get<Page<Notice>>(this.api + '/Notifications', {
      params: { PageNumber: page, PageSize: 10 },
    });
  }

  markRead(id: number) {
    if (this.session.demo) return of(undefined);
    return this.http.put<void>(this.api + '/Notifications/' + id + '/read', {});
  }
}
