import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterOutlet, RouterLink, RouterLinkActive } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { UserProfileBarComponent } from '../shared/user-profile-bar/user-profile-bar.component';
import { ThemeToggleComponent } from '../shared/theme-toggle/theme-toggle.component';

@Component({
  selector: 'app-admin',
  standalone: true,
  imports: [CommonModule, RouterOutlet, RouterLink, RouterLinkActive, UserProfileBarComponent, ThemeToggleComponent],
  templateUrl: './admin.component.html',
  styleUrls: ['./admin.component.scss']
})
export class AdminComponent implements OnInit {
  private authService = inject(AuthService);

  public currentUserName = '';

  ngOnInit(): void {
    this.currentUserName = this.authService.currentUserValue?.name || 'Administrator';
  }

  public onLogout(): void {
    this.authService.logout();
  }
}
