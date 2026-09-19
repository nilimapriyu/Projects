import { Component, Input, Output, EventEmitter, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterModule } from '@angular/router';
import { AuthService } from '../../../services/auth.service';
import { UserProfileBarComponent } from '../user-profile-bar/user-profile-bar.component';
import { ThemeToggleComponent } from '../theme-toggle/theme-toggle.component';

@Component({
  selector: 'app-navbar',
  standalone: true,
  imports: [CommonModule, RouterModule, UserProfileBarComponent, ThemeToggleComponent],
  templateUrl: './navbar.component.html',
  styleUrls: ['./navbar.component.scss']
})
export class NavbarComponent {
  @Input() roleTitle: string = '';
  @Input() brandTitle: string = 'Zwigy';
  @Input() extraTag: string = '';
  @Input() showBrand: boolean = true;
  @Input() showUserProfile: boolean = true;
  @Input() showThemeToggle: boolean = true;
  @Input() showLogout: boolean = true;

  @Output() logout = new EventEmitter<void>();

  private authService = inject(AuthService);
  private router = inject(Router);

  onLogout(): void {
    if (this.logout.observed) {
      this.logout.emit();
    } else {
      this.authService.logout();
      this.router.navigate(['/login']);
    }
  }
}
