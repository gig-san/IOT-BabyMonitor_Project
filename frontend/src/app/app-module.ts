import { NgModule, provideZoneChangeDetection } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { AppComponent } from './app.component';
import { AppRoutingModule } from './app-routing-module';
import { authInterceptor } from './core/interceptors/auth-interceptor.service';
import { AuthModule } from './modules/auth/auth-module';
import { MonitorModule } from './modules/monitor/monitor-module';

@NgModule({
  declarations: [AppComponent],
  imports: [BrowserModule, AuthModule, MonitorModule, AppRoutingModule],
  providers: [provideZoneChangeDetection(), provideHttpClient(withInterceptors([authInterceptor]))],
  bootstrap: [AppComponent],
})
export class AppModule {}
