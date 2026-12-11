import { Injectable, computed, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { Observable, tap } from 'rxjs';
import { ApiResponse, UserProfile } from '../models/auth.model';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);
  private readonly apiBaseUrl = 'http://localhost:5100/api';
  private readonly tokenStorageKey = 'findavos_access_token';

  private readonly _currentUser = signal<UserProfile | null>(null);
  private readonly _hasToken = signal<boolean>(!!sessionStorage.getItem(this.tokenStorageKey));
  readonly currentUser = this._currentUser.asReadonly();
  readonly isAuthenticated = this._hasToken.asReadonly();
  readonly isAdmin = computed(() => this._currentUser()?.roles.includes('Admin') ?? false);

  getAccessToken(): string | null {
    return sessionStorage.getItem(this.tokenStorageKey);
  }

  setAccessToken(token: string): void {
    sessionStorage.setItem(this.tokenStorageKey, token);
    this._hasToken.set(true);
  }

  loadCurrentUser(): Observable<ApiResponse<UserProfile>> {
    return this.http.get<ApiResponse<UserProfile>>(`${this.apiBaseUrl}/auth/me`).pipe(
      tap((res) => {
        if (res.success && res.data) {
          this._currentUser.set(res.data);
        }
      })
    );
  }

  devLogin(
    email: string,
    fullName: string,
    role: 'Admin' | 'Analyst' | 'Viewer'
  ): Observable<ApiResponse<{ accessToken: string; profile: UserProfile }>> {
    return this.http
      .post<ApiResponse<{ accessToken: string; profile: UserProfile }>>(`${this.apiBaseUrl}/auth/dev-login`, {
        email,
        fullName,
        role
      })
      .pipe(
        tap((res) => {
          if (res.success && res.data) {
            this.setAccessToken(res.data.accessToken);
            this._currentUser.set(res.data.profile);
          }
        })
      );
  }

  hasRole(role: string): boolean {
    return this._currentUser()?.roles.includes(role) ?? false;
  }

  logout(): void {
    sessionStorage.removeItem(this.tokenStorageKey);
    this._hasToken.set(false);
    this._currentUser.set(null);
    this.router.navigate(['/login']);
  }
}
