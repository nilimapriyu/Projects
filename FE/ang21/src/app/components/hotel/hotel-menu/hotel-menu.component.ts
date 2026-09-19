import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RestaurantService } from '../../../services/restaurant.service';
import { MenuService } from '../../../services/menu.service';
import { DataTableComponent } from '../../shared/data-table/data-table.component';
import { ColumnConfig, ActionConfig } from '../../../models/table-config.model';
import { Restaurant } from '../../../models/restaurant.model';
import { MenuItem } from '../../../models/menu-item.model';

@Component({
  selector: 'app-hotel-menu',
  standalone: true,
  imports: [CommonModule, FormsModule, DataTableComponent],
  templateUrl: './hotel-menu.component.html',
  styleUrls: ['./hotel-menu.component.scss']
})
export class HotelMenuComponent implements OnInit {
  private restaurantService = inject(RestaurantService);
  private menuService = inject(MenuService);

  public myRestaurant: Restaurant | null = null;
  public menuItems: MenuItem[] = [];
  public showAddDishForm = false;
  
  public dishData = {
    name: '',
    description: '',
    price: 0
  };

  public menuColumns: ColumnConfig[] = [
    { header: 'Dish Name', field: 'name' },
    { header: 'Price', field: 'price', type: 'currency' },
    { header: 'Description', field: 'description' },
    { header: 'Available', field: 'isAvailable', type: 'boolean' }
  ];

  public menuActions: ActionConfig[] = [
    { label: 'Toggle Available', name: 'toggle', class: 'btn-secondary' },
    { label: 'Delete', name: 'delete', class: 'btn-danger' }
  ];

  ngOnInit(): void {
    this.loadRestaurantProfile();
  }

  private loadRestaurantProfile(): void {
    this.restaurantService.getMyRestaurant().subscribe({
      next: (profile) => {
        this.myRestaurant = profile;
        if (profile.isApproved) {
          this.loadMenuItems(profile.id);
        }
      }
    });
  }

  private loadMenuItems(restaurantId: string): void {
    this.menuService.getMenuItemsByRestaurant(restaurantId).subscribe({
      next: (list) => this.menuItems = list
    });
  }

  public handleMenuAction(event: { action: string; item: any }): void {
    if (!this.myRestaurant) return;
    
    if (event.action === 'toggle') {
      const updatedAvailable = !event.item.isAvailable;
      this.menuService.updateMenuItem(event.item.id, { isAvailable: updatedAvailable }).subscribe({
        next: () => this.loadMenuItems(this.myRestaurant!.id)
      });
    } else if (event.action === 'delete') {
      this.menuService.deleteMenuItem(event.item.id).subscribe({
        next: () => this.loadMenuItems(this.myRestaurant!.id)
      });
    }
  }

  public onSubmitDish(): void {
    if (!this.myRestaurant) return;

    const payload = {
      restaurantId: this.myRestaurant.id,
      name: this.dishData.name,
      description: this.dishData.description,
      price: this.dishData.price
    };

    this.menuService.createMenuItem(payload).subscribe({
      next: () => {
        this.loadMenuItems(this.myRestaurant!.id);
        this.showAddDishForm = false;
        this.dishData = { name: '', description: '', price: 0 };
      }
    });
  }
}
