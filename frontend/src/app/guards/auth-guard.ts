import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { Auth } from '../core/auth/auth';

export const authGuard: CanActivateFn = (route, state) => {
  const auth=inject(Auth);
  const router=inject(Router);
  
  const token=auth.getToken();

  if(token)
  {
    return true;
  }

  return router.createUrlTree(['/login']);
};
