import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RestaurantService } from '../../../services/restaurant.service';
import { DataTableComponent } from '../../shared/data-table/data-table.component';
import { ColumnConfig, ActionConfig } from '../../../models/table-config.model';
import { Restaurant } from '../../../models/restaurant.model';

@Component({
  selector: 'app-admin-restaurants',
  standalone: true,
  imports: [CommonModule, DataTableComponent],
  templateUrl: './admin-restaurants.component.html',
  styleUrls: ['./admin-restaurants.component.scss']
})
export class AdminRestaurantsComponent implements OnInit {
  private restaurantService = inject(RestaurantService);

  public pendingRestaurants: Restaurant[] = [];
  public approvedRestaurants: Restaurant[] = [];

  public columns: ColumnConfig[] = [
    { header: 'Restaurant Name', field: 'name' },
    { header: 'Cuisine', field: 'cuisineType' },
    { header: 'Address', field: 'address' }
  ];

  public pendingActions: ActionConfig[] = [
    { label: 'Approve Restaurant', name: 'approve', class: 'btn-primary' }
  ];

  public approvedActions: ActionConfig[] = [
    { label: 'Reject / Suspend', name: 'reject', class: 'btn-danger' }
  ];

  ngOnInit(): void {
    this.loadRestaurants();
  }

  private loadRestaurants(): void {
    this.restaurantService.getAllRestaurants(true).subscribe({
      next: (list) => {
        this.pendingRestaurants = list.filter(r => !r.isApproved);
        this.approvedRestaurants = list.filter(r => r.isApproved);
      }
    });
  }

  public handlePendingAction(event: { action: string; item: any }): void {
    if (event.action === 'approve') {
      this.restaurantService.approveRestaurant(event.item.id, true).subscribe({
        next: () => this.loadRestaurants()
      });
    }
  }

  public handleApprovedAction(event: { action: string; item: any }): void {
    if (event.action === 'reject') {
      this.restaurantService.approveRestaurant(event.item.id, false).subscribe({
        next: () => this.loadRestaurants()
      });
    }
  }
}
