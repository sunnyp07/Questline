import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { AuthUser, Credentials } from '../models/auth';

@Injectable({
  providedIn: 'root'
})
export class AuthApi {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = '/api/auth';

  register(credentials: Credentials) {
    return this.http.post<AuthUser>(`${this.baseUrl}/register`, credentials);
  }

  login(credentials: Credentials) {
    return this.http.post<void>(`${this.baseUrl}/login`, credentials);
  }

  logout() {
    return this.http.post<void>(`${this.baseUrl}/logout`, {});
  }

  getMe() {
    return this.http.get<AuthUser>(`${this.baseUrl}/me`);
  }
}