import { Routes } from '@angular/router';
import { LoginComponent } from './components/login/login.component';
import { authGuard } from './services/auth.guard';

export const routes: Routes = [
  { path: '', redirectTo: 'login', pathMatch: 'full' },
  { path: 'login', component: LoginComponent },

  // Live Kafka Events Debug Dashboard (no auth required for debugging)
  {
    path: 'kafka',
    loadComponent: () => import('./components/kafka-dashboard/kafka-dashboard.component')
      .then(m => m.KafkaDashboardComponent)
  },

  { 
    path: 'admin', 
    loadChildren: () => import('./routes/admin.routes').then(m => m.ADMIN_ROUTES),
    canActivate: [authGuard],
    data: { roles: ['Admin'] }
  },
  { 
    path: 'hotel', 
    loadChildren: () => import('./routes/hotel.routes').then(m => m.HOTEL_ROUTES),
    canActivate: [authGuard],
    data: { roles: ['Hotel'] }
  },
  { 
    path: 'customer', 
    loadChildren: () => import('./routes/customer.routes').then(m => m.CUSTOMER_ROUTES),
    canActivate: [authGuard],
    data: { roles: ['User'] }
  },
  { 
    path: 'delivery', 
    loadChildren: () => import('./routes/delivery.routes').then(m => m.DELIVERY_ROUTES),
    canActivate: [authGuard],
    data: { roles: ['DeliveryPartner'] }
  },
  { path: '**', redirectTo: 'login' }
];

