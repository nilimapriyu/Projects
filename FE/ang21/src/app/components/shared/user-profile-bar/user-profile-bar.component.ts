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

  ngOnInit(): void {
    // Current logged-in user ko live listen karna
    this.authService.currentUser$.subscribe((user) => {
      this.currentUser = user || this.authService.currentUserValue;
    });
  }

  public resetFileInput(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (input) input.value = '';
  }

  public onPhotoSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (!input.files || input.files.length === 0 || !this.currentUser) return;

    const file = input.files[0];

    // Direct Upload & Global Auth State Update
    this.uploadService.uploadImage(file).subscribe({
      next: (response: any) => {
        const imageUrl = response.url || response.imageUrl;
        const payload = {
          ...this.currentUser,
          profileImageUrl: imageUrl
        };

        this.authService.updateUser(this.currentUser.id, payload).subscribe({
          next: (updatedUser: any) => {
            this.authService.updateCurrentUser(updatedUser);
          },
          error: (err) => console.error('Failed to update DB image URL:', err)
        });
      },
      error: (err) => console.error('Image upload failed:', err)
    });
  }
}