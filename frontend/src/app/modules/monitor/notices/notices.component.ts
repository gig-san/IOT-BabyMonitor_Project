import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { MonitorApiService } from '../../../api-services/monitor/monitor-api.service';
import { Notice, Page } from '../../../api-services/monitor/monitor-api.models';
import { MonitorComponent } from '../monitor.component';
import { RoomService } from '../room.service';
import { safeNotice } from '../sensor-status';
import { localTime, clock } from '../display';

@Component({
  selector: 'app-notices',
  standalone: false,
  templateUrl: './notices.component.html',
  styleUrl: './notices.component.scss',
})
export class NoticesComponent implements OnInit {
  private api = inject(MonitorApiService);
  private destroy = inject(DestroyRef);
  private monitor = inject(MonitorComponent);
  room = inject(RoomService);
  safeNotice = safeNotice;
  clock = clock;
  localTime = localTime;
  page?: Page<Notice>;
  error = '';
  busy = false;

  ngOnInit() {
    // Zaglavlje s brojem obavijesti je već iscrtano u ovom ciklusu.
    queueMicrotask(() => (this.room.seen = true));
    this.load(1);
  }

  load(page: number) {
    this.busy = true;
    this.error = '';
    this.api
      .notices(page)
      .pipe(takeUntilDestroyed(this.destroy))
      .subscribe({
        next: (result) => {
          this.page = result;
          this.busy = false;
          this.monitor.refreshCount();
        },
        error: () => {
          this.error = 'Učitavanje obavijesti nije uspjelo.';
          this.busy = false;
        },
      });
  }

  mark(n: Notice) {
    this.busy = true;
    this.error = '';
    this.api
      .markRead(n.id)
      .pipe(takeUntilDestroyed(this.destroy))
      .subscribe({
        next: () => {
          n.isRead = true;
          this.busy = false;
          this.monitor.refreshCount();
        },
        error: () => {
          this.error = 'Izmjena nije potvrđena.';
          this.busy = false;
        },
      });
  }
}
