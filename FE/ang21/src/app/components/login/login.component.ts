import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { RestaurantService } from '../../services/restaurant.service';
import { UI_CONSTANTS } from '../../config/ui-constants';
import { ThemeToggleComponent } from '../shared/theme-toggle/theme-toggle.component';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, FormsModule, ThemeToggleComponent],
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.scss']
})
export class LoginComponent {
  private authService = inject(AuthService);
  private restaurantService = inject(RestaurantService);
  private router = inject(Router);

  public activeTab: 'login' | 'register' = 'login';
  public errorMessage = '';
  public validationErrors: { [key: string]: string } = {};

  public loginData = {
    email: '',
    password: ''
  };

  public registerData = {
    name: '',
    email: '',
    password: '',
    role: 'User',
    vehicleNumber: '',
    restaurantName: '',
    cuisineType: '',
    restaurantAddress: '',
    phoneNumber: ''
  };

  public onSubmitLogin(): void {
    this.errorMessage = '';
    this.authService.login(this.loginData).subscribe({
      next: (user) => {
        this.redirectUser(user.role);
      },
      error: (err) => {
        this.errorMessage = err.error?.message || 'Invalid email or password';
      }
    });
  }

  public onSubmitRegister(): void {
    this.errorMessage = '';
    this.validationErrors = {};

    const payload: any = {
      name: this.registerData.name,
      email: this.registerData.email,
      password: this.registerData.password,
      role: this.registerData.role,
      phoneNumber: this.registerData.phoneNumber
    };

    if (this.registerData.role === 'DeliveryPartner') {
      payload.vehicleNumber = this.registerData.vehicleNumber;
    }

    this.authService.register(payload).subscribe({
      next: (user) => {
        if (user.role === 'Hotel' && this.registerData.restaurantName) {
          this.createRestaurantOnRegister();
        } else {
          this.redirectUser(user.role);
        }
      },
      error: (err) => {
        if (err.status === 400 && err.error?.errors) {
          this.validationErrors = {};

          Object.keys(err.error.errors).forEach(key => {
            this.validationErrors[key.toLowerCase()] =
              err.error.errors[key][0];
          });
        } else {
          this.errorMessage = err.error?.message || 'Registration failed';
        }
      }
    });
  }

  private createRestaurantOnRegister(): void {
    const restaurantPayload = {
      name: this.registerData.restaurantName,
      address: this.registerData.restaurantAddress,
      cuisineType: this.registerData.cuisineType
    };

    this.restaurantService.createRestaurant(restaurantPayload).subscribe({
      next: () => {
        this.redirectUser('Hotel');
      },
      error: () => {
        this.redirectUser('Hotel');
      }
    });
  }

  private redirectUser(role: string): void {
    if (role === UI_CONSTANTS.ROLES.ADMIN) {
      this.router.navigate(['/admin']);
    } else if (role === UI_CONSTANTS.ROLES.HOTEL) {
      this.router.navigate(['/hotel']);
    } else if (role === UI_CONSTANTS.ROLES.USER) {
      this.router.navigate(['/customer']);
    } else if (role === UI_CONSTANTS.ROLES.RIDER) {
      this.router.navigate(['/delivery']);
    } else {
      this.router.navigate(['/login']);
    }
  }
}
