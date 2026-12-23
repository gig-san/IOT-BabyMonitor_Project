import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { forkJoin, interval } from 'rxjs';
import { Device, PendingCommand } from '../../../api-services/monitor/monitor-api.models';
import { MonitorApiService } from '../../../api-services/monitor/monitor-api.service';
import { SessionService } from '../../../core/services/session.service';
import { clock, dateText } from '../display';
import { RoomService } from '../room.service';
import { lightLabels } from '../sensor-status';

@Component({
  selector: 'app-dashboard',
  standalone: false,
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.scss',
})
export class DashboardComponent implements OnInit {
  private api = inject(MonitorApiService);
  private destroy = inject(DestroyRef);
  session = inject(SessionService);
  room = inject(RoomService);
  log = this.room.log;
  lightLabels = lightLabels;
  clock = clock;
  dateText = dateText;
  cases = [
    { mode: 'quiet', name: 'Tišina' },
    { mode: 'short', name: 'Kratak zvuk' },
    { mode: 'long', name: 'Trajan zvuk' },
  ] as const;
  deviceIcon = { Light: 'LampDesk', Fan: 'Fan', Buzzer: 'Volume2' };

  devices: Device[] = [];
  pending: PendingCommand[] = [];
  commandBusy = false;
  loadingDevices = false;

  deviceError = '';
  commandMessage = '';

  ngOnInit() {
    this.getDevices();
    if (!this.session.demo) {
      interval(30000)
        .pipe(takeUntilDestroyed(this.destroy))
        .subscribe(() => {
          if (!document.hidden && !this.commandBusy) this.getDevices();
        });
    }
  }

  refresh() {
    this.room.refresh();
    if (!this.commandBusy) this.getDevices();
  }
  private getDevices() {
    if (this.loadingDevices) return;
    this.loadingDevices = true;
    this.deviceError = '';
    forkJoin({ devices: this.api.devices(), pending: this.api.pending() })
      .pipe(takeUntilDestroyed(this.destroy))
      .subscribe({
        next: (result) => {
          this.devices = result.devices;
          this.pending = result.pending;
          this.loadingDevices = false;
          if (!this.pending.length) this.commandMessage = '';
        },
        error: () => {
          this.deviceError = 'Nije moguće provjeriti uređaje. Osvježi pregled.';
          this.loadingDevices = false;
        },
      });
  }

  waiting(d: Device) {
    return this.pending.find((p) => p.actuatorId === d.id);
  }

  setState(d: Device, on: boolean) {
    if (this.commandBusy || this.waiting(d) || !d.isEnabled || this.loadingDevices || this.deviceError)
      return;
    this.commandBusy = true;
    this.commandMessage = '';
    this.api
      .sendCommand(d.id, on)
      .pipe(takeUntilDestroyed(this.destroy))
      .subscribe({
        next: () => {
          this.commandBusy = false;
          if (!this.session.demo) {
            this.pending.push({ id: 0, actuatorId: d.id, desiredState: on });
            this.commandMessage = 'Komanda je poslana. Čekamo potvrdu uređaja.';
          }
        },
        error: () => {
          this.commandBusy = false;
          this.deviceError = 'Slanje nije potvrđeno. Osvježi pregled prije novog pokušaja.';
        },
      });
  }
}
