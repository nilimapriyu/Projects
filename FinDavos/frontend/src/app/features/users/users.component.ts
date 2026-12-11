import { Component, OnInit, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { MatCardModule } from '@angular/material/card';
import { MatTableModule } from '@angular/material/table';
import { ApiResponse, UserProfile } from '../../core/models/auth.model';

@Component({
  selector: 'app-users',
  standalone: true,
  imports: [MatCardModule, MatTableModule],
  template: `
    <h1>User Management</h1>
    <mat-card appearance="outlined">
      <mat-card-content>
        <table mat-table [dataSource]="users()" class="full-width">
          <ng-container matColumnDef="fullName">
            <th mat-header-cell *matHeaderCellDef>Name</th>
            <td mat-cell *matCellDef="let u">{{ u.fullName }}</td>
          </ng-container>
          <ng-container matColumnDef="email">
            <th mat-header-cell *matHeaderCellDef>Email</th>
            <td mat-cell *matCellDef="let u">{{ u.email }}</td>
          </ng-container>
          <ng-container matColumnDef="roles">
            <th mat-header-cell *matHeaderCellDef>Roles</th>
            <td mat-cell *matCellDef="let u">{{ u.roles.join(', ') }}</td>
          </ng-container>
          <tr mat-header-row *matHeaderRowDef="cols"></tr>
          <tr mat-row *matRowDef="let row; columns: cols;"></tr>
        </table>
      </mat-card-content>
    </mat-card>
  `,
  styles: [`.full-width { width: 100%; }`]
})
export class UsersComponent implements OnInit {
  private readonly http = inject(HttpClient);
  readonly users = signal<UserProfile[]>([]);
  readonly cols = ['fullName', 'email', 'roles'];

  ngOnInit(): void {
    this.http.get<ApiResponse<UserProfile[]>>('http://localhost:5100/api/users').subscribe(res => {
      if (res.success && res.data) this.users.set(res.data);
    });
  }
}
