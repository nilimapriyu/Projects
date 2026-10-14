import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AuthService } from '../../../services/auth.service';
import { UploadService } from '../../../services/upload.service';

@Component({
  selector: 'app-user-profile-bar',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './user-profile-bar.component.html',
  styleUrls: ['./user-profile-bar.component.scss']
})
export class UserProfileBarComponent implements OnInit {
  private authService = inject(AuthService);
  private uploadService = inject(UploadService);

  public currentUser: any = null;
  public isModalOpen: boolean = false; // Modal open/close flag
  public imageError: boolean = false;

  ngOnInit(): void {
    this.authService.currentUser$.subscribe((user) => {
      this.currentUser = user || this.authService.currentUserValue;
      this.imageError = false;
    });
  }

  public onImageError(): void {
    this.imageError = true;
  }

  public openPhotoModal(): void {
    this.isModalOpen = true;
  }

  public closePhotoModal(): void {
    this.isModalOpen = false;
  }

  public resetFileInput(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (input) input.value = '';
  }

  // REPLACE PHOTO FUNCTIONALITY
  public onPhotoSelected(event: Event): void {
    debugger;
    const input = event.target as HTMLInputElement;
    if (!input.files || input.files.length === 0 || !this.currentUser) return;

    const file = input.files[0];
    if (file.size > 2 * 1024 * 1024) {
      alert('File size exceeds 2MB limit.');
      return;
    }

    this.uploadService.uploadImage(file).subscribe({
      next: (response: any) => {
        const imageUrl = response.url || response.imageUrl;
        this.updateProfilePhoto(imageUrl);
      },
      error: (err) => console.error('Image upload failed:', err)
    });
  }

  // DELETE PHOTO FUNCTIONALITY
  public onDeletePhoto(): void {
    if (!this.currentUser) return;

    const confirmDelete = confirm('Are you sure you want to delete your profile photo?');
    if (!confirmDelete) return;

    // Send empty string or null to remove image from DB
    this.updateProfilePhoto('');
  }

  // Common DB update helper
  private updateProfilePhoto(newImageUrl: string): void {
    const payload = {
      ...this.currentUser,
      profileImageUrl: newImageUrl
    };

    this.authService.updateUser(this.currentUser.id, payload).subscribe({
      next: (updatedUser: any) => {
        this.authService.updateCurrentUser(updatedUser);
        this.closePhotoModal(); // Close modal on success
      },
      error: (err) => console.error('Failed to update DB image profile:', err)
    });
  }
}