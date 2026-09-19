import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterOutlet, RouterLink, RouterLinkActive } from '@angular/router';
import { RestaurantService } from '../../services/restaurant.service';
import { AuthService } from '../../services/auth.service';
import { Restaurant } from '../../models/restaurant.model';
import { UserProfileBarComponent } from '../shared/user-profile-bar/user-profile-bar.component';
import { ThemeToggleComponent } from '../shared/theme-toggle/theme-toggle.component';

@Component({
  selector: 'app-hotel',
  standalone: true,
  imports: [CommonModule, RouterOutlet, RouterLink, RouterLinkActive, UserProfileBarComponent, ThemeToggleComponent],
  templateUrl: './hotel.component.html',
  styleUrls: ['./hotel.component.scss']
})
export class HotelComponent implements OnInit {
  private restaurantService = inject(RestaurantService);
  private authService = inject(AuthService);

  public myRestaurant: Restaurant | null = null;
  public currentUserName = '';

  ngOnInit(): void {
    this.currentUserName = this.authService.currentUserValue?.name || 'Chef Partner';
    this.loadRestaurantProfile();
  }

  private loadRestaurantProfile(): void {
    this.restaurantService.getMyRestaurant().subscribe({
      next: (profile) => {
        this.myRestaurant = profile;
      },
      error: () => {
        this.myRestaurant = null;
      }
    });
  }

  public onLogout(): void {
    this.authService.logout();
  }
}
