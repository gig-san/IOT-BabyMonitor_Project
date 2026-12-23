import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { MonitorComponent } from './monitor.component';
import { DashboardComponent } from './dashboard/dashboard.component';
import { HistoryComponent } from './history/history.component';
import { NoticesComponent } from './notices/notices.component';
import { WakeListComponent } from './wake-list/wake-list.component';

@NgModule({
  imports: [CommonModule, RouterModule],
  declarations: [
    MonitorComponent,
    DashboardComponent,
    WakeListComponent,
    HistoryComponent,
    NoticesComponent,
  ],
})
export class MonitorModule {}
