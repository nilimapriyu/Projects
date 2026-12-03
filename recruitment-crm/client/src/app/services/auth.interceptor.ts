import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { AuthService } from './auth.service';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const authService = inject(AuthService);
  const token = authService.token;
  const orgId = authService.currentOrganizationId;

  let headers = req.headers;
  if (token) {
    headers = headers.set('Authorization', `Bearer ${token}`);
  }
  if (orgId) {
    headers = headers.set('X-Tenant-Id', orgId);
  }

  const cloned = req.clone({ headers });
  return next(cloned);
};

