
import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { TokenService } from '../services/token';

export const adminGuard: CanActivateFn = () => {

  const tokenService = inject(TokenService);
  const router = inject(Router);

  const token = tokenService.getToken();

  if (!token) {
    return router.createUrlTree(['/login']);
  }

  try {
    const payload = token.split('.')[1];

    const decodedPayload = JSON.parse(
      atob(
        payload.replace(/-/g, '+').replace(/_/g, '/')
      )
    );

    const role =
      decodedPayload.role ??
      decodedPayload[
        'http://schemas.microsoft.com/ws/2008/06/identity/claims/role'
      ];

    if (role === 'Admin') {
      return true;
    }

    return router.createUrlTree(['/home']);

  } catch {
    tokenService.removeToken();
    return router.createUrlTree(['/login']);
  }
};
