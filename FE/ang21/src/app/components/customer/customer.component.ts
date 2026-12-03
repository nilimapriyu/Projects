import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RestaurantService } from '../../services/restaurant.service';
import { MenuService } from '../../services/menu.service';
import { OrderService } from '../../services/order.service';
import { AuthService } from '../../services/auth.service';
import { DataTableComponent } from '../shared/data-table/data-table.component';
import { ActionConfig, ColumnConfig } from '../../models/table-config.model';
import { Restaurant } from '../../models/restaurant.model';
import { MenuItem } from '../../models/menu-item.model';
import { Order } from '../../models/order.model';
import { DetailModalComponent, ModalField } from '../shared/detail-modal/detail-modal.component';
import { NavbarComponent } from '../shared/navbar/navbar.component';
import { DatePickerComponent } from '../shared/date-picker/date-picker.component';
import { AiService } from '../../services/ai.service';
import { SmartSearchRecommendation } from '../../models/ai.model';

@Component({
  selector: 'app-customer',
  standalone: true,
  imports: [CommonModule, FormsModule, DataTableComponent, DetailModalComponent, NavbarComponent, DatePickerComponent],
  templateUrl: './customer.component.html',
  styleUrls: ['./customer.component.scss']
})
export class CustomerComponent implements OnInit {
  private restaurantService = inject(RestaurantService);
  private menuService = inject(MenuService);
  private orderService = inject(OrderService);
  private authService = inject(AuthService);
  private aiService = inject(AiService);

  public restaurants: Restaurant[] = [];
  public selectedRestaurant: Restaurant | null = null;
  public menuItems: MenuItem[] = [];
  public myOrders: Order[] = [];
  public selectedStatus: string = '';
  public currentUserName = '';

  // AI Assistant Properties
  public aiQuery: string = '';
  public isAiSearching: boolean = false;
  public aiRecommendations: SmartSearchRecommendation[] = [];
  public aiSearchPerformed: boolean = false;
  public aiEta: number | null = null;
  public isAiEtaLoading: boolean = false;

  public cart: Array<{ item: MenuItem; quantity: number }> = [];
  public deliveryAddress = '';
  public showCart = false;

  public isModalOpen = false;
  public selectedItem: any = null;
  public isEditable = false;
  public startDate: string = ''; // 👈 From Date
  public endDate: string = '';   // 👈 To Date
  public allOrders: Order[] = []; // Store all orders for filtering

  public loadMyOrders(): void {
    this.orderService.getMyOrders().subscribe({
      next: (list) => {
        this.allOrders = list; // Store all orders for filtering
        this.myOrders = list;
      }
    });
  }
  public filterByDateRange(): void {
    // Agar dono dates empty hain toh sare orders dikhao
    if (!this.startDate && !this.endDate) {
      this.myOrders = [...this.allOrders];
      return;
    }

    this.myOrders = this.allOrders.filter(order => {
      if (!order.createdAt) return false;

      // Order date: "YYYY-MM-DD"
      const orderDate = new Date(order.createdAt).toISOString().split('T')[0];

      // Case 1: Dono dates select ki hain (Between startDate and endDate)
      if (this.startDate && this.endDate) {
        return orderDate >= this.startDate && orderDate <= this.endDate;
      }

      // Case 2: Sirf From date select ki hai (From se aage ka data)
      if (this.startDate) {
        return orderDate >= this.startDate;
      }

      // Case 3: Sirf To date select ki hai (To tak ka data)
      return orderDate <= this.endDate;
    });
  }

  public modalFields: ModalField[] = [
    { label: 'Order ID', key: 'id', type: 'text', editable: false },
    { label: 'Restaurant', key: 'restaurantName', type: 'text', editable: false },
    { label: 'Delivery Address', key: 'deliveryAddress', type: 'text', editable: true },
    { label: 'Total Price', key: 'totalAmount', type: 'text', editable: false },
    { label: 'Status', key: 'status', type: 'text', editable: false }
  ];

  public tableActions: ActionConfig[] = [
    { label: 'View Details', name: 'details', class: 'btn-secondary' },
    {
      label: 'Cancel Order',
      name: 'cancel',
      class: 'btn-danger',
      showIf: (order: Order) => order.status === 'Placed'
    }
  ];

  public orderColumns: ColumnConfig[] = [
    { header: 'Order ID', field: 'id' },
    { header: 'Restaurant', field: 'restaurantName' },
    { header: 'Delivery Address', field: 'deliveryAddress' },
    { header: 'Total Price', field: 'totalAmount', type: 'currency' },
    {
      header: 'Status',
      field: 'status',
      type: 'badge',
      badgeMapping: {
        'Placed': 'status-placed',
        'Preparing': 'status-preparing',
        'OutForDelivery': 'status-out',
        'Delivered': 'status-delivered',
        'Cancelled': 'status-cancelled'
      }
    },
    { header: 'Date', field: 'createdAt', type: 'date' }

  ];

  ngOnInit(): void {
    this.currentUserName = this.authService.currentUserValue?.name || 'Gourmet';
    this.loadRestaurants();
    this.loadMyOrders();
  }

  public handleAction(event: { action: string; item: any }): void {
    if (event.action === 'details') {
      this.selectedItem = event.item;
      this.isEditable = true;
      this.isModalOpen = true;
    } else if (event.action === 'cancel') {
      this.cancelOrder(event.item);
    }
  }

  public onStatusChange(status: string): void {
    this.selectedStatus = status;
    if (!status) {
      this.loadMyOrders();
      return;
    }

    this.orderService.getOrdersByStatus(status).subscribe({
      next: (list) => {
        this.allOrders = list; // 👈 Add this
        this.myOrders = list;
        this.filterByDateRange(); // 👈 Agar date pehle se select ho toh filter apply ho jaye
      },
      error: (err) => {
        console.error('Failed to filter orders by status', err);
      }
    });
  }

  public cancelOrder(order: Order): void {
    if (!confirm('Are you sure you want to cancel this order?')) {
      return;
    }

    this.orderService.cancelOrder(order.id).subscribe({
      next: (updatedOrder) => {
        if (this.selectedStatus && this.selectedStatus !== updatedOrder.status) {
          this.myOrders = this.myOrders.filter(o => o.id !== updatedOrder.id);
        } else {
          const index = this.myOrders.findIndex(o => o.id === updatedOrder.id);
          if (index !== -1) {
            this.myOrders[index] = updatedOrder;
            this.myOrders = [...this.myOrders];
          }
        }
        alert('Order has been cancelled successfully.');
      },
      error: (err) => {
        console.error('Cancel order failed', err);
        alert(err.error?.message || 'Failed to cancel order.');
      }
    });
  }

  public openDetails(item: any): void {
    this.selectedItem = item;
    this.isModalOpen = true;
  }

  public onModalClose(): void {
    this.isModalOpen = false;
  }

  public onModalSave(updated: any): void {
    if (!this.selectedItem) {
      this.isModalOpen = false;
      return;
    }

    const payload = {
      restaurantId: updated.restaurantId ?? this.selectedItem.restaurantId,
      deliveryAddress: updated.deliveryAddress ?? this.selectedItem.deliveryAddress,
      totalAmount: updated.totalAmount ?? this.selectedItem.totalAmount,
      status: updated.status ?? this.selectedItem.status
    };

    this.orderService.updateOrder(this.selectedItem.id, payload).subscribe({
      next: (updatedOrder) => {
        const index = this.myOrders.findIndex(order => order.id === updatedOrder.id);
        if (index !== -1) {
          this.myOrders[index] = updatedOrder;
        }
        this.selectedItem = updatedOrder;
        this.isModalOpen = false;
      },
      error: (err) => {
        console.error('Order update failed', err);
      }
    });
  }

  private loadRestaurants(): void {
    this.restaurantService.getAllRestaurants(false).subscribe({
      next: (list) => this.restaurants = list
    });
  }

  public selectRestaurant(restaurant: Restaurant): void {
    this.selectedRestaurant = restaurant;
    this.cart = [];
    this.menuService.getMenuItemsByRestaurant(restaurant.id, true).subscribe({
      next: (list) => this.menuItems = list
    });
  }

  public onAiSearch(): void {
    if (!this.aiQuery.trim()) {
      return;
    }
    this.isAiSearching = true;
    this.aiSearchPerformed = true;
    this.aiService.smartSearch(this.aiQuery.trim()).subscribe({
      next: (res) => {
        this.aiRecommendations = res.recommendations;
        this.isAiSearching = false;
      },
      error: (err) => {
        console.error('AI smart search failed', err);
        this.isAiSearching = false;
      }
    });
  }

  public clearAiSearch(): void {
    this.aiQuery = '';
    this.aiRecommendations = [];
    this.aiSearchPerformed = false;
  }

  public updateEtaPrediction(): void {
    if (this.cart.length === 0) {
      this.aiEta = null;
      return;
    }
    const totalItems = this.cart.reduce((sum, entry) => sum + entry.quantity, 0);
    this.isAiEtaLoading = true;
    this.aiService.predictEta({ distance_km: 4.5, item_count: totalItems }).subscribe({
      next: (res) => {
        this.aiEta = res.estimated_minutes;
        this.isAiEtaLoading = false;
      },
      error: () => {
        this.isAiEtaLoading = false;
      }
    });
  }

  public addToCart(item: MenuItem): void {
    const existing = this.cart.find(c => c.item.id === item.id);
    if (existing) {
      existing.quantity += 1;
    } else {
      this.cart.push({ item, quantity: 1 });
    }
    this.showCart = true;
    this.updateEtaPrediction();
  }

  public removeFromCart(itemId: string): void {
    const idx = this.cart.findIndex(c => c.item.id === itemId);
    if (idx !== -1) {
      if (this.cart[idx].quantity > 1) {
        this.cart[idx].quantity -= 1;
      } else {
        this.cart.splice(idx, 1);
      }
    }
    this.updateEtaPrediction();
  }

  public getCartTotal(): number {
    return this.cart.reduce((sum, entry) => sum + (entry.item.price * entry.quantity), 0);
  }

  public placeOrder(): void {
    if (!this.selectedRestaurant || this.cart.length === 0 || !this.deliveryAddress.trim()) {
      return;
    }

    const payload = {
      restaurantId: this.selectedRestaurant.id,
      deliveryAddress: this.deliveryAddress.trim(),
      items: this.cart.map(c => ({ menuItemId: c.item.id, quantity: c.quantity }))
    };

    this.orderService.placeOrder(payload).subscribe({
      next: () => {
        this.cart = [];
        this.selectedRestaurant = null;
        this.showCart = false;
        this.deliveryAddress = '';
        this.selectedStatus = '';
        this.loadMyOrders();
      }
    });
  }
}
