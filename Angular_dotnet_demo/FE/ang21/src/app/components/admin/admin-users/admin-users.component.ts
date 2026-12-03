import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AuthService } from '../../../services/auth.service';
import { DataTableComponent } from '../../shared/data-table/data-table.component';
import { DetailModalComponent, ModalField } from '../../shared/detail-modal/detail-modal.component';
import { ColumnConfig, ActionConfig } from '../../../models/table-config.model';
import { User } from '../../../models/user.model';
import { UploadService } from '../../../services/upload.service';
import { FormsModule } from '@angular/forms';
import { ExportService } from '../../../services/export.service';

@Component({
  selector: 'app-admin-users',
  standalone: true,
  imports: [CommonModule, DataTableComponent, DetailModalComponent, FormsModule],
  templateUrl: './admin-users.component.html',
  styleUrls: ['./admin-users.component.scss']
})
export class AdminUsersComponent implements OnInit {
  public authService = inject(AuthService);
  private uploadService = inject(UploadService);

   private exportService = inject(ExportService);
  public isExporting: boolean = false;

  public usersList: User[] = [];
  public filteredUsers: User[] = [];
  public searchTerm: string = '';

  public columns: ColumnConfig[] = [
    { header: 'User ID', field: 'userCode' },
    { header: 'Full Name', field: 'name' },
    { header: 'Email Address', field: 'email' },
    { header: 'System Role', field: 'role' }
  ];

  // Table row actions
  public tableActions: ActionConfig[] = [
    { label: 'View Details', name: 'details', class: 'btn-secondary' }
  ];

    public exportUsers(): void {
    this.isExporting = true;
    this.exportService.exportAndDownload('users', 'Zwigy_Users').subscribe({
      next: () => {
        this.isExporting = false;
      },
      error: (err) => {
        console.error('Export failed', err);
        this.isExporting = false;
      }
    });
  }
  // Modal properties
  public isModalOpen = false;
  public selectedUser: User | null = null;
  public isEditable = true;
  public selectedPhoto: File | null = null;
public photoPreview: string | null = null;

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
        this.applyFilter(); // Apply filter after loading users
      }
    });
  }

  public applyFilter(): void {
    const term = this.searchTerm.trim().toLowerCase();
    if (term) {
      this.filteredUsers = this.usersList.filter(user =>
        user.name?.toLowerCase().includes(term)
      );
    } else {
      this.filteredUsers = [...this.usersList];
    }
  }

  public clearSearch(): void {
    this.searchTerm = '';
    this.applyFilter();
  }

  public handleAction(event: { action: string; item: any }): void {
  if (event.action === 'details') {
    this.selectedUser = event.item;

    // Reset previous photo selection/preview
    this.selectedPhoto = null;
    this.photoPreview = null;

    this.isModalOpen = true;
  }
}

 public handleSave(updatedData: any): void {
  if (!this.selectedUser) {
    this.isModalOpen = false;
    return;
  }

  const userId = this.selectedUser.id;

  const payload = {
    name: updatedData.name,
    email: updatedData.email,
    role: updatedData.role,
    profileImageUrl: this.selectedUser.profileImageUrl ?? null
  };

  this.updateUser(userId, payload);
}
private updateUser(
  userId: string,
  payload: {
    name: string;
    email: string;
    role: string;
    profileImageUrl?: string | null;
  }
): void {
  this.authService.updateUser(userId, payload).subscribe({
    next: (updatedUser) => {

      const index = this.usersList.findIndex(
        u => u.id === updatedUser.id
      );
      if (index !== -1) {
        this.usersList[index] = updatedUser;
        this.applyFilter(); // Reapply filter to update filteredUsers
      }

      this.selectedUser = updatedUser;

      this.isModalOpen = false;
      this.selectedPhoto = null;
      this.photoPreview = null;
    },

    error: (err) => {
      console.error('User update failed', err);
    }
  });
}

public resetFileInput(event: Event): void {
  const input = event.target as HTMLInputElement;
  if (input) {
    input.value = '';
  }
}

public onPhotoSelected(event: Event): void {
  console.log('onPhotoSelected called', { selectedUser: this.selectedUser });
  const input = event.target as HTMLInputElement;

  if (!input.files || input.files.length === 0) {
    return;
  }

  const file = input.files[0];

  if (!file.type.startsWith('image/')) {
    alert('Please select an image file.');
    return;
  }

  if (file.size > 5 * 1024 * 1024) {
    alert('Image size should not exceed 5 MB.');
    return;
  }

  // target the currently logged-in user (admin) if no user is selected
  const targetUser = this.selectedUser ?? this.authService.currentUserValue;
  if (!targetUser) {
    console.error('No target user (selected or current) found; upload aborted.');
    return;
  }

  this.selectedPhoto = file;

  const reader = new FileReader();
  reader.onload = () => {
    this.photoPreview = reader.result as string;
  };
  reader.readAsDataURL(file);

  // Upload image immediately for the target user
  console.log('Uploading image for user', targetUser.id);
  this.uploadService.uploadImage(file).subscribe({
    next: (response) => {
      console.log('Image uploaded:', response);

      const payload = {
        name: targetUser.name,
        email: targetUser.email,
        role: targetUser.role,
        profileImageUrl: response.url
      };

      // Save image URL in database
      this.authService.updateUser(targetUser.id, payload).subscribe({
        next: (updatedUser) => {
          console.log('Profile image saved in database for user', updatedUser.id);

          // show preview immediately
          this.photoPreview = response.url;
          this.selectedPhoto = null;

          // update current user state (if the updated user is the logged-in user)
          if (this.authService.currentUserValue && this.authService.currentUserValue.id === updatedUser.id) {
            this.authService.updateCurrentUser(updatedUser);
          }

          // update usersList if present
          const index = this.usersList.findIndex(u => u.id === updatedUser.id);
          if (index !== -1) {
            this.usersList[index] = updatedUser;
          }

          // if the modal is open for this user, update it too
          if (this.selectedUser && this.selectedUser.id === updatedUser.id) {
            this.selectedUser = updatedUser;
          }
        },
        error: (err) => {
          console.error('Failed to save profile image URL:', err);
        }
      });
    },
    error: (err) => {
      console.error('Image upload failed:', err);
    }
  });
}}