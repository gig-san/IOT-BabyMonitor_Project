import { Component, inject, DestroyRef, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { interval } from 'rxjs';
import { MonitorApiService } from '../../api-services/monitor/monitor-api.service';
import { SessionService } from '../../core/services/session.service';

import { RoomService } from './room.service';
import { WakeLogService } from './wake-log.service';

@Component({
  providers: [WakeLogService, RoomService],
  selector: 'app-monitor',
  standalone: false,
  templateUrl: './monitor.component.html',
  styleUrl: './monitor.component.scss',
})
export class MonitorComponent implements OnInit {
  session = inject(SessionService);
  private api = inject(MonitorApiService);
  private router = inject(Router);
  private destroy = inject(DestroyRef);
  room = inject(RoomService);
  private serverUnread = 0;
  get unread() {
    return this.serverUnread + (this.room.promptAt !== null && !this.room.seen ? 1 : 0);
  }
  ngOnInit() {
    this.room.start();
    this.refreshCount();
    if (!this.session.demo) {
      interval(30000)
        .pipe(takeUntilDestroyed(this.destroy))
        .subscribe(() => this.refreshCount());
    }
  }

  refreshCount() {
    this.api
      .unreadCount()
      .pipe(takeUntilDestroyed(this.destroy))
      .subscribe({
        next: (count) => (this.serverUnread = count),
        error: () => (this.serverUnread = 0),
      });
  }

  logout() {
    this.session.clear();
    void this.router.navigateByUrl('/prijava');
  }
}
