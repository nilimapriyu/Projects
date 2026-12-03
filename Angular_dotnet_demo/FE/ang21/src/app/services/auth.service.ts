import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable, tap } from 'rxjs';
import { Router } from '@angular/router';
import { API_CONFIG } from '../config/api-endpoints.config';
import { UI_CONSTANTS } from '../config/ui-constants';
import { User } from '../models/user.model';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private http = inject(HttpClient);
  private router = inject(Router);

  private currentUserSubject = new BehaviorSubject<User | null>(null);
  public currentUser$ = this.currentUserSubject.asObservable();

  constructor() {
    const cachedUser = localStorage.getItem(UI_CONSTANTS.STORAGE_KEYS.USER);
    if (cachedUser) {
      try {
        this.currentUserSubject.next(JSON.parse(cachedUser));
      } catch {
        this.logout();
      }
    }
  }

  public get currentUserValue(): User | null {
    return this.currentUserSubject.value;
  }

  public register(payload: any): Observable<User> {
    const url = `${API_CONFIG.BASE_URL}${API_CONFIG.ENDPOINTS.register}`;
    return this.http.post<User>(url, payload).pipe(
      tap(user => this.setCurrentUser(user))
    );
  }

  public login(credentials: any): Observable<User> {
    const url = `${API_CONFIG.BASE_URL}${API_CONFIG.ENDPOINTS.login}`;
    return this.http.post<User>(url, credentials).pipe(
      tap(user => this.setCurrentUser(user))
    );
  }

  public logout(): void {
    const url = `${API_CONFIG.BASE_URL}${API_CONFIG.ENDPOINTS.revoke}`;
    this.http.post(url, {}).subscribe({
      next: () => {},
      error: () => {}
    });

    localStorage.removeItem(UI_CONSTANTS.STORAGE_KEYS.USER);
    localStorage.removeItem(UI_CONSTANTS.STORAGE_KEYS.ACCESS_TOKEN);
    localStorage.removeItem(UI_CONSTANTS.STORAGE_KEYS.REFRESH_TOKEN);
    this.currentUserSubject.next(null);
    this.router.navigate(['/login']);
  }

  public getAllUsers(): Observable<User[]> {
    const url = `${API_CONFIG.BASE_URL}/auth/users`;
    return this.http.get<User[]>(url);
  }

  private setCurrentUser(user: User): void {
    localStorage.setItem(UI_CONSTANTS.STORAGE_KEYS.USER, JSON.stringify(user));
    if (user.token) {
      localStorage.setItem(UI_CONSTANTS.STORAGE_KEYS.ACCESS_TOKEN, user.token);
    }
    if (user.refreshToken) {
      localStorage.setItem(UI_CONSTANTS.STORAGE_KEYS.REFRESH_TOKEN, user.refreshToken);
    }
    this.currentUserSubject.next(user);
  }

  public updateCurrentUser(user: Partial<User>): void {
    const currentUser = this.currentUserValue;
    const currentToken = localStorage.getItem(UI_CONSTANTS.STORAGE_KEYS.ACCESS_TOKEN) || currentUser?.token || '';
    const currentRefreshToken = localStorage.getItem(UI_CONSTANTS.STORAGE_KEYS.REFRESH_TOKEN) || currentUser?.refreshToken || '';

    const mergedUser: User = {
      ...currentUser,
      ...user,
      token: user.token || currentToken,
      refreshToken: user.refreshToken || currentRefreshToken
    } as User;

    localStorage.setItem(UI_CONSTANTS.STORAGE_KEYS.USER, JSON.stringify(mergedUser));
    if (mergedUser.token) {
      localStorage.setItem(UI_CONSTANTS.STORAGE_KEYS.ACCESS_TOKEN, mergedUser.token);
    }
    if (mergedUser.refreshToken) {
      localStorage.setItem(UI_CONSTANTS.STORAGE_KEYS.REFRESH_TOKEN, mergedUser.refreshToken);
    }
    this.currentUserSubject.next(mergedUser);
  }

 public updateUser(
  id: string,
  payload: {
    name: string;
    email: string;
    role: string;
    profileImageUrl?: string | null;
    vehicleNumber?: string | null;
    isAvailable?: boolean | null;
  }
): Observable<User> {
  const url = `${API_CONFIG.BASE_URL}/auth/users/${id}`;

  return this.http.put<User>(url, payload);
}
}
