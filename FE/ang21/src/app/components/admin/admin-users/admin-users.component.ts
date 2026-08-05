import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AuthService } from '../../../services/auth.service';
import { DataTableComponent } from '../../shared/data-table/data-table.component';
import { DetailModalComponent, ModalField } from '../../shared/detail-modal/detail-modal.component';
import { ColumnConfig, ActionConfig } from '../../../models/table-config.model';
import { User } from '../../../models/user.model';

@Component({
  selector: 'app-admin-users',
  standalone: true,
  imports: [CommonModule, DataTableComponent, DetailModalComponent],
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

  // Table row actions
  public tableActions: ActionConfig[] = [
    { label: 'View Details', name: 'details', class: 'btn-secondary' }
  ];

  // Modal properties
  public isModalOpen = false;
  public selectedUser: User | null = null;
  public isEditable = false; // default false, can be set to true for editing

  public modalFields: ModalField[] = [
    { label: 'User ID', key: 'id', type: 'text' },
    { label: 'Full Name', key: 'name', type: 'text', required: true },
    { label: 'Email Address', key: 'email', type: 'email', required: true },
    { label: 'System Role', key: 'role', type: 'select', options: ['Admin', 'Hotel', 'User', 'DeliveryPartner'], required: true }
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

  public handleAction(event: { action: string; item: any }): void {
    if (event.action === 'details') {
      this.selectedUser = event.item;
      this.isModalOpen = true;
    }
  }

  public handleSave(updatedData: any): void {
    console.log('Saved user data:', updatedData);
    if (this.selectedUser) {
      Object.assign(this.selectedUser, updatedData);
    }
    this.isModalOpen = false;
  }
}
