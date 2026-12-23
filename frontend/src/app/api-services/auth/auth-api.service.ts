import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';

export interface LoginCommand {
  username: string;
  password: string;
}
interface AccessTokenResponse {
  accessToken: string;
  expiresIn: number;
}

@Injectable({ providedIn: 'root' })
export class AuthApiService {
  private http = inject(HttpClient);

  login(data: LoginCommand) {
    return this.http.post<AccessTokenResponse>(environment.apiUrl + '/auth/login', data);
  }
}
