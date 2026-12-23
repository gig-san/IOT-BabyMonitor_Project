import { Component, inject } from '@angular/core';
import { WakeLogService } from '../wake-log.service';
import { SessionService } from '../../../core/services/session.service';

@Component({
  selector: 'app-history',
  standalone: false,
  templateUrl: './history.component.html',
  styleUrl: './history.component.scss',
})
export class HistoryComponent {
  log = inject(WakeLogService);
  session = inject(SessionService);
  days = this.log.groups();
}
