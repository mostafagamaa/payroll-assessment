import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from './auth.service';

// Guards only improve navigation; the API enforces every permission itself.

export const authGuard: CanActivateFn = () =>
  inject(AuthService).isAuthenticated() || inject(Router).createUrlTree(['/login']);

export const hrGuard: CanActivateFn = () => {
  const auth = inject(AuthService);
  return auth.isHr() || inject(Router).parseUrl(auth.homeUrl());
};

export const homeRedirectGuard: CanActivateFn = () =>
  inject(Router).parseUrl(inject(AuthService).homeUrl());
