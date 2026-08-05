import { Routes } from '@angular/router';
import { HotelComponent } from '../components/hotel/hotel.component';
import { HotelMenuComponent } from '../components/hotel/hotel-menu/hotel-menu.component';
import { HotelOrdersComponent } from '../components/hotel/hotel-orders/hotel-orders.component';

export const HOTEL_ROUTES: Routes = [
  {
    path: '',
    component: HotelComponent,
    children: [
      { path: '', redirectTo: 'menu', pathMatch: 'full' },
      { path: 'menu', component: HotelMenuComponent },
      { path: 'orders', component: HotelOrdersComponent }
    ]
  }
];
