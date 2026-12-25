import { HttpErrorResponse } from '@angular/common/http';
import { computed, inject, Injectable, signal } from '@angular/core';
import { catchError, finalize, map, Observable, of, switchMap, tap, throwError } from 'rxjs';
import { AuthUser, Credentials } from '../models/auth';
import { AuthApi } from './auth-api';

@Injectable({
  providedIn: 'root'
})
export class AuthStore {
  private readonly api = inject(AuthApi);

  private readonly _user = signal<AuthUser | null>(null);
  private readonly _loading = signal(false);
  private readonly _error = signal<string | null>(null);

  readonly user = this._user.asReadonly();
  readonly loading = this._loading.asReadonly();
  readonly error = this._error.asReadonly();
  readonly isSignedIn = computed(() => this._user() !== null);

  register(credentials: Credentials) {
    return this.signIn(this.api.register(credentials));
  }

  login(credentials: Credentials) {
    // Login only sets the cookie, so ask the API who we are afterwards
    return this.signIn(
      this.api.login(credentials).pipe(switchMap(() => this.api.getMe()))
    );
  }

  logout() {
    return this.api.logout().pipe(tap(() => this._user.set(null)));
  }

  // After a page refresh, checks if the login cookie is still good
  checkSignedIn(): Observable<boolean> {
    if (this.isSignedIn()) return of(true);

    return this.api.getMe().pipe(
      tap(user => this._user.set(user)),
      map(() => true),
      catchError(() => of(false))
    );
  }

  clearError() {
    this._error.set(null);
  }

  private signIn(request: Observable<AuthUser>) {
    this._loading.set(true);
    this._error.set(null);

    return request.pipe(
      tap(user => this._user.set(user)),
      catchError((error: HttpErrorResponse) => {
        const errors = error.error?.errors;

        this._error.set(
          Array.isArray(errors) ? errors.join(' ') : 'Something went wrong. Please try again.'
        );

        return throwError(() => error);
      }),
      finalize(() => this._loading.set(false))
    );
  }
}