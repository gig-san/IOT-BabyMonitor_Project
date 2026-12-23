import { Component, Input } from '@angular/core';
import { clock, dateText, duration } from '../display';
import { Wake } from '../wake-log.service';

@Component({
  selector: 'app-wake-list',
  standalone: false,
  templateUrl: './wake-list.component.html',
  styleUrl: './wake-list.component.scss',
})
export class WakeListComponent {
  @Input() records: Wake[] = [];
  clock = clock;
  dateText = dateText;
  duration = duration;
}
