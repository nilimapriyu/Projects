import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AuthService } from '../../../services/auth.service';
import { DataTableComponent } from '../../shared/data-table/data-table.component';
import { ColumnConfig } from '../../../models/table-config.model';
import { User } from '../../../models/user.model';

@Component({
  selector: 'app-admin-users',
  standalone: true,
  imports: [CommonModule, DataTableComponent],
  templateUrl: './admin-users.component.html',
  styleUrls: ['./admin-users.component.scss']
})
export class AdminUsersComponent implements OnInit {
  private authService = inject(AuthService);

  public usersList: User[] = [];

  public columns: ColumnConfig[] = [
    { header: 'User ID', field: 'id' },
    { header: 'Full Name', field: 'name' },
    { header: 'Email Address', field: 'email' },
    { header: 'System Role', field: 'role' }
  ];

  ngOnInit(): void {
    this.loadUsers();
  }

  private loadUsers(): void {
    this.authService.getAllUsers().subscribe({
      next: (list) => {
        this.usersList = list.filter(u => u.role !== 'DeliveryPartner');
      }
    });
  }
}
