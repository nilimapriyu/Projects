import { Routes } from '@angular/router';
import { AdminComponent } from '../components/admin/admin.component';
import {AdminAnalyticsComponent} from '../components/admin/admin-analytics/admin-analytics.component';
import { AdminRestaurantsComponent } from '../components/admin/admin-restaurants/admin-restaurants.component';
import { AdminUsersComponent } from '../components/admin/admin-users/admin-users.component';
import { AdminRidersComponent } from '../components/admin/admin-riders/admin-riders.component';
import { AdminOrdersComponent } from '../components/admin/admin-orders/admin-orders.component';

export const ADMIN_ROUTES: Routes = [
  {
    path: '',
    component: AdminComponent,
    children: [
      { path: '', redirectTo: 'restaurants', pathMatch: 'full' },
      { path: 'restaurants', component: AdminRestaurantsComponent },
      { path: 'analytics', component: AdminAnalyticsComponent },
      { path: 'users', component: AdminUsersComponent },
      { path: 'riders', component: AdminRidersComponent },
      { path: 'orders', component: AdminOrdersComponent }
    ]
  }
];
