import { Component, inject } from '@angular/core';
import { MatCardModule } from '@angular/material/card';
import { AuthService } from '../../core/auth/auth.service';

@Component({
  selector: 'app-settings',
  standalone: true,
  imports: [MatCardModule],
  template: `
    <h1>Application Settings</h1>
    <mat-card appearance="outlined">
      <mat-card-content>
        <p><strong>Signed-in User:</strong> {{ auth.currentUser()?.fullName ?? 'Not loaded' }}</p>
        <p><strong>Email:</strong> {{ auth.currentUser()?.email ?? '-' }}</p>
        <p><strong>Roles:</strong> {{ auth.currentUser()?.roles?.join(', ') || '-' }}</p>
      </mat-card-content>
    </mat-card>
  `
})
export class SettingsComponent {
  readonly auth = inject(AuthService);
}
