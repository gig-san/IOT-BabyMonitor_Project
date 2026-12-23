import { Injectable } from '@angular/core';

@Injectable({ providedIn: 'root' })
export class SessionService {
  // Token ostaje u memoriji samo dok je aplikacija otvorena.
  token = '';
  demo = location.protocol === 'file:';
  username = this.demo ? 'Demo' : '';
  expired = false;

  start(username: string, token: string) {
    this.username = username;
    this.token = token;
    this.demo = false;
    this.expired = false;
  }

  startDemo() {
    this.clear();
    this.demo = true;
    this.username = 'Demo';
  }

  clear(expired = false) {
    this.token = '';
    this.username = '';
    this.demo = false;
    this.expired = expired;
  }
}
