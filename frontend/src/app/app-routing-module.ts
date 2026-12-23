import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { LoginComponent } from './modules/auth/login/login.component';
import { MonitorComponent } from './modules/monitor/monitor.component';
import { DashboardComponent } from './modules/monitor/dashboard/dashboard.component';
import { HistoryComponent } from './modules/monitor/history/history.component';
import { NoticesComponent } from './modules/monitor/notices/notices.component';
import { authGuard } from './core/guards/auth.guard';

const routes: Routes = [
  { path: 'prijava', component: LoginComponent },
  {
    path: '',
    component: MonitorComponent,
    canActivate: [authGuard],
    children: [
      { path: 'pregled', component: DashboardComponent },
      { path: 'budjenja', component: HistoryComponent },
      { path: 'historija', redirectTo: 'budjenja', pathMatch: 'full' },
      { path: 'obavijesti', component: NoticesComponent },
      { path: '', pathMatch: 'full', redirectTo: 'pregled' },
    ],
  },
  { path: '**', redirectTo: 'pregled' },
];

@NgModule({
  imports: [RouterModule.forRoot(routes, { useHash: true, scrollPositionRestoration: 'enabled' })],
  exports: [RouterModule],
})
export class AppRoutingModule {}
