import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { AuthService } from '../../core/auth/auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [
    FormsModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule
  ],
  template: `
    <div class="login-container">
      <div class="login-glow"></div>
      <mat-card class="login-card">
        <div class="brand-row">
          <div class="brand-icon">
            <mat-icon>analytics</mat-icon>
          </div>
          <div>
            <h1 class="brand-title">AarogyaCare</h1>
            <p class="brand-subtitle">Hospital Management System</p>
          </div>
        </div>

        <p class="login-copy">
          Sign in to manage hospital operations, clinical records, staff, and care analytics.
        </p>

        @if (errorMessage()) {
          <div class="error-box">{{ errorMessage() }}</div>
        }

        <div class="form-stack">
          <mat-form-field appearance="outline" subscriptSizing="dynamic">
            <mat-label>Full Name</mat-label>
            <input matInput [(ngModel)]="fullName" placeholder="e.g. Hospital Administrator" />
          </mat-form-field>

          <mat-form-field appearance="outline" subscriptSizing="dynamic">
            <mat-label>Email</mat-label>
            <input matInput type="email" [(ngModel)]="email" placeholder="e.g. admin@aarogyacare.local" />
          </mat-form-field>

          <mat-form-field appearance="outline" subscriptSizing="dynamic">
            <mat-label>Role</mat-label>
            <mat-select [(ngModel)]="role">
              <mat-option value="Admin">Hospital Administrator (Full Access)</mat-option>
              <mat-option value="Analyst">Clinical Data Analyst (Reports &amp; Data)</mat-option>
              <mat-option value="Viewer">Hospital Staff (Read-Only)</mat-option>
            </mat-select>
          </mat-form-field>
        </div>

        <div class="login-actions">
          <button
            mat-flat-button
            color="primary"
            class="sso-btn"
            (click)="signInLocal()"
            [disabled]="loading() || !email.trim()">
            <mat-icon>login</mat-icon>
            {{ loading() ? 'Signing in...' : 'Sign In / Create Account' }}
          </button>

          <button mat-stroked-button class="preview-btn" (click)="signInWithOkta()">
            <mat-icon>verified_user</mat-icon>
            Sign in with Okta SSO
          </button>
        </div>

        <div class="login-footer">
          <span>Role-based access · Local demo sign-in · Clinician-reviewed AI</span>
        </div>
      </mat-card>
    </div>
  `,
  styles: [`
    .login-container {
      position: relative;
      min-height: 100vh;
      display: flex;
      align-items: center;
      justify-content: center;
      background: radial-gradient(circle at 20% 20%, #1e3a8a 0%, #0f172a 55%, #020617 100%);
      padding: 1.5rem;
      overflow: hidden;
    }
    .login-glow {
      position: absolute;
      width: 480px;
      height: 480px;
      border-radius: 50%;
      background: radial-gradient(circle, rgba(59, 130, 246, 0.25) 0%, transparent 70%);
      pointer-events: none;
    }
    .login-card {
      position: relative;
      max-width: 440px;
      width: 100%;
      padding: 2rem !important;
      background: #ffffff !important;
      color: #0f172a !important;
      border-radius: 16px !important;
      box-shadow: 0 25px 50px -12px rgba(0, 0, 0, 0.5) !important;
    }
    .brand-row {
      display: flex;
      align-items: center;
      gap: 1rem;
      margin-bottom: 1rem;
    }
    .brand-icon {
      width: 48px;
      height: 48px;
      border-radius: 12px;
      background: linear-gradient(135deg, #2563eb, #1d4ed8);
      color: #ffffff;
      display: flex;
      align-items: center;
      justify-content: center;
      flex-shrink: 0;
    }
    .brand-title {
      font-size: 1.5rem;
      font-weight: 700;
      color: #0f172a;
      line-height: 1.2;
    }
    .brand-subtitle {
      margin: 0.2rem 0 0;
      font-size: 0.875rem;
      color: #64748b;
    }
    .login-copy {
      margin: 0 0 1.25rem;
      color: #475569;
      font-size: 0.92rem;
      line-height: 1.5;
    }
    .form-stack {
      display: flex;
      flex-direction: column;
      gap: 0.85rem;
      margin-bottom: 1.25rem;
    }
    .error-box {
      padding: 0.65rem 0.85rem;
      margin-bottom: 1rem;
      border-radius: 8px;
      background: #fef2f2;
      color: #b91c1c;
      border: 1px solid #fecaca;
      font-size: 0.875rem;
    }
    .login-actions {
      display: flex;
      flex-direction: column;
      gap: 0.75rem;
    }
    .sso-btn {
      height: 44px;
      font-weight: 600;
      border-radius: 8px !important;
    }
    .preview-btn {
      height: 40px;
      border-radius: 8px !important;
      color: #334155 !important;
    }
    .login-footer {
      margin-top: 1.5rem;
      padding-top: 1rem;
      border-top: 1px solid #e2e8f0;
      text-align: center;
      font-size: 0.75rem;
      color: #94a3b8;
    }
  `]
})
export class LoginComponent {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);

  fullName = 'Hospital Administrator';
  email = 'admin@aarogyacare.local';
  role: 'Admin' | 'Analyst' | 'Viewer' = 'Admin';

  readonly loading = signal(false);
  readonly errorMessage = signal<string | null>(null);

  signInLocal(): void {
    if (!this.email.trim()) return;
    this.loading.set(true);
    this.errorMessage.set(null);

    this.auth.devLogin(this.email, this.fullName, this.role).subscribe({
      next: (res) => {
        this.loading.set(false);
        if (res.success) {
          this.router.navigate(['/dashboard']);
        } else {
          this.errorMessage.set(res.message || 'Sign in failed.');
        }
      },
      error: (err) => {
        this.loading.set(false);
        this.errorMessage.set(err.error?.message || 'Unable to reach Identity Service. Ensure backend is running.');
      }
    });
  }

  signInWithOkta(): void {
    if (this.auth.isAuthenticated()) {
      this.router.navigate(['/dashboard']);
    } else {
      this.errorMessage.set('Okta OIDC tenant is not configured yet. Use Sign In / Create Account above for local development.');
    }
  }
}
