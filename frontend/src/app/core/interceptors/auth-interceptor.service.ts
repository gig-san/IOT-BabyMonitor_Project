import { inject } from '@angular/core';
import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { Router } from '@angular/router';
import { catchError, throwError } from 'rxjs';
import { environment } from '../../../environments/environment';
import { SessionService } from '../services/session.service';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const session = inject(SessionService);
  const router = inject(Router);
  const token = session.token;

  // Samo naš API prima token. Prijava se šalje bez tokena.
  if (
    !token ||
    !req.url.startsWith(environment.apiUrl + '/') ||
    req.url === environment.apiUrl + '/auth/login'
  )
    return next(req);

  const signed = req.clone({ setHeaders: { Authorization: 'Bearer ' + token } });
  return next(signed).pipe(
    catchError((err: HttpErrorResponse) => {
      if (err.status === 401 && session.token === token) {
        session.clear(true);
        void router.navigateByUrl('/prijava');
      }
      return throwError(() => err);
    }),
  );
};
