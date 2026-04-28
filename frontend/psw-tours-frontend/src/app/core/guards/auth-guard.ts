import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from '../services/auth.service';

export const authGuard: CanActivateFn = (route) => {
  const authService = inject(AuthService);
  const router = inject(Router);

  const token = authService.getToken();
  const role = authService.getRole();

  if (!token) {
    router.navigate(['/login']);
    return false;
  }

  const allowedRoles = route.data?.['roles'] as string[];

  if (allowedRoles && !allowedRoles.includes(role!)) {
    if (role === 'Tourist') router.navigate(['/tourist']);
    if (role === 'Guide') router.navigate(['/guide']);
    if (role === 'Administrator') router.navigate(['/admin']);
    
    return false;
  }

  return true;
};