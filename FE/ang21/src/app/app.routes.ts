import { Routes } from '@angular/router';
import { LoginComponent } from './components/login/login.component';
import { AdminComponent } from './components/admin/admin.component';
import { AdminRestaurantsComponent } from './components/admin/admin-restaurants/admin-restaurants.component';
import { AdminUsersComponent } from './components/admin/admin-users/admin-users.component';
import { AdminRidersComponent } from './components/admin/admin-riders/admin-riders.component';
import { AdminOrdersComponent } from './components/admin/admin-orders/admin-orders.component';
import { HotelComponent } from './components/hotel/hotel.component';
import { HotelMenuComponent } from './components/hotel/hotel-menu/hotel-menu.component';
import { HotelOrdersComponent } from './components/hotel/hotel-orders/hotel-orders.component';
import { CustomerComponent } from './components/customer/customer.component';
import { DeliveryComponent } from './components/delivery/delivery.component';
import { authGuard } from './services/auth.guard';

export const routes: Routes = [
  { path: '', redirectTo: 'login', pathMatch: 'full' },
  { path: 'login', component: LoginComponent },
  { 
    path: 'admin', 
    component: AdminComponent, 
    canActivate: [authGuard], 
    data: { roles: ['Admin'] },
    children: [
      { path: '', redirectTo: 'restaurants', pathMatch: 'full' },
      { path: 'restaurants', component: AdminRestaurantsComponent },
      { path: 'users', component: AdminUsersComponent },
      { path: 'riders', component: AdminRidersComponent },
      { path: 'orders', component: AdminOrdersComponent }
    ]
  },
  { 
    path: 'hotel', 
    component: HotelComponent, 
    canActivate: [authGuard], 
    data: { roles: ['Hotel'] },
    children: [
      { path: '', redirectTo: 'menu', pathMatch: 'full' },
      { path: 'menu', component: HotelMenuComponent },
      { path: 'orders', component: HotelOrdersComponent }
    ]
  },
  { 
    path: 'customer', 
    component: CustomerComponent, 
    canActivate: [authGuard], 
    data: { roles: ['User'] } 
  },
  { 
    path: 'delivery', 
    component: DeliveryComponent, 
    canActivate: [authGuard], 
    data: { roles: ['DeliveryPartner'] } 
  },
  { path: '**', redirectTo: 'login' }
];
