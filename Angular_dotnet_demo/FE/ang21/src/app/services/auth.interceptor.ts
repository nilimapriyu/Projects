import { HttpInterceptorFn, HttpErrorResponse, HttpEvent, HttpRequest, HttpHandlerFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, switchMap, throwError, BehaviorSubject, filter, take, Observable } from 'rxjs';
import { Router } from '@angular/router';
import { UI_CONSTANTS } from '../config/ui-constants';
import { API_CONFIG } from '../config/api-endpoints.config';
import { HttpClient } from '@angular/common/http';

let isRefreshing = false;
const refreshTokenSubject = new BehaviorSubject<string | null>(null);

export const authInterceptor: HttpInterceptorFn = (req: HttpRequest<unknown>, next: HttpHandlerFn): Observable<HttpEvent<unknown>> => {
  const router = inject(Router);
  const http = inject(HttpClient);
  
  if (req.url.includes(API_CONFIG.ENDPOINTS.login) || req.url.includes(API_CONFIG.ENDPOINTS.register)) {
    return next(req);
  }

  const token = localStorage.getItem(UI_CONSTANTS.STORAGE_KEYS.ACCESS_TOKEN);
  let authReq = req;

  if (token && token !== 'undefined' && token !== 'null' && token.trim() !== '') {
    authReq = req.clone({
      setHeaders: { Authorization: `Bearer ${token}` }
    });
  }

  return next(authReq).pipe(
    catchError((error) => {
      if (error instanceof HttpErrorResponse && error.status === 401) {
        return handle401Error(authReq, next, http, router) as Observable<HttpEvent<unknown>>;
      }
      return throwError(() => error);
    })
  );
};

function handle401Error(req: HttpRequest<any>, next: HttpHandlerFn, http: HttpClient, router: Router): Observable<HttpEvent<any>> {
  if (!isRefreshing) {
    isRefreshing = true;
    refreshTokenSubject.next(null);

    const accessToken = localStorage.getItem(UI_CONSTANTS.STORAGE_KEYS.ACCESS_TOKEN) || '';
    const refreshToken = localStorage.getItem(UI_CONSTANTS.STORAGE_KEYS.REFRESH_TOKEN) || '';

    const refreshUrl = `${API_CONFIG.BASE_URL}${API_CONFIG.ENDPOINTS.refresh}`;
    
    return http.post<any>(refreshUrl, { accessToken, refreshToken }).pipe(
      switchMap((res: any) => {
        isRefreshing = false;
        
        localStorage.setItem(UI_CONSTANTS.STORAGE_KEYS.ACCESS_TOKEN, res.token);
        localStorage.setItem(UI_CONSTANTS.STORAGE_KEYS.REFRESH_TOKEN, res.refreshToken);
        
        refreshTokenSubject.next(res.token);

        return next(req.clone({
          setHeaders: { Authorization: `Bearer ${res.token}` }
        }));
      }),
      catchError((err) => {
        isRefreshing = false;
        
        localStorage.removeItem(UI_CONSTANTS.STORAGE_KEYS.USER);
        localStorage.removeItem(UI_CONSTANTS.STORAGE_KEYS.ACCESS_TOKEN);
        localStorage.removeItem(UI_CONSTANTS.STORAGE_KEYS.REFRESH_TOKEN);
        
        router.navigate(['/login']);
        return throwError(() => err);
      })
    );
  } else {
    return refreshTokenSubject.pipe(
      filter(token => token !== null),
      take(1),
      switchMap((token) => {
        return next(req.clone({
          setHeaders: { Authorization: `Bearer ${token}` }
        }));
      })
    );
  }
}
