import { Component, inject } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { finalize } from 'rxjs';
import { AuthApiService } from '../../../api-services/auth/auth-api.service';
import { MonitorApiService } from '../../../api-services/monitor/monitor-api.service';
import { SessionService } from '../../../core/services/session.service';

@Component({
  selector: 'app-login',
  standalone: false,
  templateUrl: './login.component.html',
  styleUrl: './login.component.scss',
})
export class LoginComponent {
  private auth = inject(AuthApiService);
  private monitor = inject(MonitorApiService);
  private session = inject(SessionService);
  private router = inject(Router);
  readonly offline = location.protocol === 'file:';
  showPassword = false;
  busy = false;
  error = this.session.expired ? 'Prijava je istekla. Prijavi se ponovo.' : '';

  // Nazivi kontrola su isti kao polja u Swaggerovom LoginCommand.
  form = inject(FormBuilder).nonNullable.group({
    username: ['', [Validators.required, Validators.pattern(/\S/)]],
    password: ['', Validators.required],
  });

  constructor() {
    if (this.session.token || this.session.demo) void this.router.navigateByUrl('/pregled');
  }

  login() {
    if (this.offline || this.busy) return;
    if (this.form.invalid) {
      this.error = 'Unesi korisničko ime i lozinku.';
      return;
    }
    this.error = '';
    this.busy = true;
    const data = this.form.getRawValue();
    data.username = data.username.trim();
    this.auth
      .login(data)
      .pipe(finalize(() => (this.busy = false)))
      .subscribe({
        next: (result) => {
          if (!result?.accessToken) {
            this.error = 'Prijava nije potvrđena. Pokušaj ponovo.';
            return;
          }
          this.session.start(data.username, result.accessToken);
          this.form.reset();
          void this.router.navigateByUrl('/pregled');
        },
        error: (err: HttpErrorResponse) => {
          this.error = [400, 401, 403].includes(err.status)
            ? 'Provjeri korisničko ime i lozinku.'
            : 'Povezivanje s API-jem nije uspjelo. Pokušaj ponovo.';
        },
      });
  }

  enterDemo() {
    this.monitor.resetDemo();
    this.session.startDemo();
    void this.router.navigateByUrl('/pregled');
  }
}
