import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { map } from 'rxjs';
import { AuthStore } from './data-access/auth-store';

export const authGuard: CanActivateFn = () => {
  const authStore = inject(AuthStore);
  const router = inject(Router);

  return authStore.checkSignedIn().pipe(
    map(isSignedIn => isSignedIn || router.createUrlTree(['/login']))
  );
};