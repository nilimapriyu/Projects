import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { UI_CONSTANTS } from '../config/ui-constants';
import { User } from '../models/user.model';

export const authGuard: CanActivateFn = (route, state) => {
  const router = inject(Router);
  
  const userJson = localStorage.getItem(UI_CONSTANTS.STORAGE_KEYS.USER);
  if (!userJson) {
    router.navigate(['/login']);
    return false;
  }

  try {
    const user: User = JSON.parse(userJson);
    const expectedRoles = route.data['roles'] as Array<string>;
    
    if (expectedRoles && expectedRoles.length > 0 && !expectedRoles.includes(user.role)) {
      if (user.role === 'Admin') router.navigate(['/admin']);
      else if (user.role === 'Hotel') router.navigate(['/hotel']);
      else if (user.role === 'User') router.navigate(['/customer']);
      else if (user.role === 'DeliveryPartner') router.navigate(['/delivery']);
      else router.navigate(['/login']);
      return false;
    }

    return true;
  } catch {
    router.navigate(['/login']);
    return false;
  }
};
