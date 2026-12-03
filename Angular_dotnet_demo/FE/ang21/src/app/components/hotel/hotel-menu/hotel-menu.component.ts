import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RestaurantService } from '../../../services/restaurant.service';
import { MenuService } from '../../../services/menu.service';
import { DataTableComponent } from '../../shared/data-table/data-table.component';
import { ColumnConfig, ActionConfig } from '../../../models/table-config.model';
import { Restaurant } from '../../../models/restaurant.model';
import { MenuItem } from '../../../models/menu-item.model';
import { UploadService } from '../../../services/upload.service';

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
  private uploadService = inject(UploadService);

  public myRestaurant: Restaurant | null = null;
  public menuItems: MenuItem[] = [];
  public showAddDishForm = false;
  public isUploading = false;
  public selectedFile: File | null = null;
  public imagePreviewUrl: string | null = null;
  public editingDishId: string | null = null;

  public dishData = {
    name: '',
    description: '',
    price: 0,
    category: 'Main Course',
    isVeg: true,
    imageUrl: '',
    isBestSeller: false
  };

  // 1. Jab user device se photo choose kare
  public onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (input.files && input.files[0]) {
      const file = input.files[0];
      if (file.size > 2 * 1024 * 1024) {
        alert('File size must be less than 2MB');
        return;
      }
      this.selectedFile = file;
      this.imagePreviewUrl = URL.createObjectURL(file); // Instant preview ke liye
    }
  }

  // 2. Selected photo ko remove/cancel karne ke liye
  public removePhoto(): void {
    this.selectedFile = null;
    this.imagePreviewUrl = null;
  }

  // 3. Form submit hone par photo upload + dish save flow
  public onSubmitDish(): void {
    if (!this.myRestaurant) return;
    this.isUploading = true;

    if (this.selectedFile) {
      // Pehle backend par image upload karein
      this.uploadService.uploadImage(this.selectedFile).subscribe({
        next: (res) => {
          this.saveMenuItemToDb(res.url);
        },
        error: (err) => {
          this.isUploading = false;
          alert('Failed to upload image. Please try again.');
        }
      });
    } else {
      this.saveMenuItemToDb(undefined);
    }
  }

  // 4. Final Dish record database me save karna
  private saveMenuItemToDb(uploadedImageUrl?: string): void {
    const payload = {
      restaurantId: this.myRestaurant!.id,
      name: this.dishData.name,
      description: this.dishData.description,
      price: this.dishData.price,
      category: this.dishData.category,
      isVeg: this.dishData.isVeg,
      imageUrl: uploadedImageUrl !== undefined ? uploadedImageUrl : this.dishData.imageUrl,
      isBestSeller: this.dishData.isBestSeller
    };

    if (this.editingDishId) {
      // Edit / Update Flow
      this.menuService.updateMenuItem(this.editingDishId, payload).subscribe({
        next: () => {
          this.loadMenuItems(this.myRestaurant!.id);
          this.resetForm();
        },
        error: () => {
          this.isUploading = false;
        }
      });
    } else {
      // Create / New Dish Flow
      this.menuService.createMenuItem(payload).subscribe({
        next: () => {
          this.loadMenuItems(this.myRestaurant!.id);
          this.resetForm();
        },
        error: () => {
          this.isUploading = false;
        }
      });
    }
  }

  // Form reset helper
  public resetForm(): void {
    this.showAddDishForm = false;
    this.editingDishId = null;
    this.isUploading = false;
    this.removePhoto();
    this.dishData = {
      name: '',
      description: '',
      price: 0,
      category: 'Main Course',
      isVeg: true,
      imageUrl: '',
      isBestSeller: false
    };
  }



  public categories: string[] = ['Starters', 'Main Course', 'Breads & Rice', 'Desserts', 'Beverages', 'Fast Food'];

  public menuColumns: ColumnConfig[] = [
  { header: 'Dish Name', field: 'name' },
  { header: 'Category', field: 'category' },
  { header: 'Type', field: 'isVeg', type: 'badge', badgeMapping: { 'true': 'badge-delivered', 'false': 'badge-cancelled' } },
  { header: 'Price', field: 'price', type: 'currency' },
  { header: 'Description', field: 'description' },
  { header: 'Available', field: 'isAvailable', type: 'boolean' }
];

  public menuActions: ActionConfig[] = [
  { label: 'Toggle Available', name: 'toggle', class: 'btn-secondary' },
  { label: 'Edit', name: 'edit', class: 'btn-primary' },
  { label: 'Delete', name: 'delete', class: 'btn-danger' }
];

  // 📊 Export Menu to CSV
  public exportMenuCsv(): void {
    if (!this.menuItems || this.menuItems.length === 0) {
      alert('No menu items available to export.');
      return;
    }

    // 1. CSV Headers
    const headers = ['Dish Name', 'Category', 'Dietary Type', 'Price (INR)', 'Availability', 'Bestseller', 'Description'];

    // 2. Data Rows with proper escaping
    const rows = this.menuItems.map(item => [
      `"${(item.name || '').replace(/"/g, '""')}"`,
      `"${(item.category || '').replace(/"/g, '""')}"`,
      item.isVeg ? 'Vegetarian' : 'Non-Vegetarian',
      item.price.toFixed(2),
      item.isAvailable ? 'Available' : 'Unavailable',
      item.isBestSeller ? 'Yes' : 'No',
      `"${(item.description || '').replace(/"/g, '""')}"`
    ]);

    // 3. UTF-8 BOM (\uFEFF) so Excel opens Hindi/special characters correctly
    const csvContent = '\uFEFF' + [headers.join(','), ...rows.map(r => r.join(','))].join('\r\n');
    const blob = new Blob([csvContent], { type: 'text/csv;charset=utf-8;' });

    // 4. File name with Restaurant Name and Date
    const restName = (this.myRestaurant?.name || 'Restaurant').replace(/[^a-zA-Z0-9]/g, '_');
    const dateStr = new Date().toISOString().slice(0, 10);
    const fileName = `${restName}_Menu_${dateStr}.csv`;

    // 5. Trigger download
    const url = window.URL.createObjectURL(blob);
    const a = document.createElement('a');
    a.href = url;
    a.download = fileName;
    a.click();
    window.URL.revokeObjectURL(url);
  }
  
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
  if(!this.myRestaurant) return ;

  if(event.action === 'edit'){
  //1. Set Editing Mode
  this.editingDishId = event.item.id;

  //2.load existing data into form
  this.dishData = {
    name: event.item.name,
    description: event.item.description,
    price: event.item.price,
    category: event.item.category || 'Main Course',
    isVeg: event.item.isVeg ?? true,
    imageUrl: event.item.imageUrl ?? '',
    isBestSeller: event.item.isBestSeller ?? false
  };

  //3. set existing photo in preview
  this.selectedFile = null;
  this.imagePreviewUrl = event.item.imageUrl || null;

  //4.open the form and scroll on top
  this.showAddDishForm = true;
  window.scrollTo({ top: 0, behavior: 'smooth' });

}else if (event.action === 'toggle') {
  const updatedAvailable = !event.item.isAvailable;
  this.menuService.updateMenuItem(event.item.id, {
    isAvailable: updatedAvailable
  }).subscribe({
    next: () => this.loadMenuItems(this.myRestaurant!.id)
  });

} else if (event.action === 'delete') {
  const confirmed = confirm(`Are you sure you want to delete this dish "${event.item.name}"?`);
  if (confirmed) {
    this.menuService.deleteMenuItem(event.item.id).subscribe({
      next: () => this.loadMenuItems(this.myRestaurant!.id)
    });
  }
}
}
}
