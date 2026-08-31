import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { OrderService } from '../../services/order.service';
import { AuthService } from '../../services/auth.service';
import { DataTableComponent } from '../shared/data-table/data-table.component';
import { ColumnConfig, ActionConfig } from '../../models/table-config.model';
import { Order } from '../../models/order.model';
import { DetailModalComponent, ModalField } from '../shared/detail-modal/detail-modal.component';
import { UserProfileBarComponent } from '../shared/user-profile-bar/user-profile-bar.component'; // (Apne path ke according adjust karein)

@Component({
  selector: 'app-delivery',
  standalone: true,
  imports: [CommonModule, DataTableComponent, DetailModalComponent, UserProfileBarComponent],
  templateUrl: './delivery.component.html',
  styleUrls: ['./delivery.component.scss']
})
export class DeliveryComponent implements OnInit {
  private orderService = inject(OrderService);
  private authService = inject(AuthService);

  public pendingClaims: Order[] = [];
  public activeDeliveries: Order[] = [];
  public currentUserName = '';
  public isOnline = true;

  public isModalOpen = false;
  public selectedDelivery: any = null;
  public isEditable = true;
  public modalFields: ModalField[] = [
    { label: 'Order ID', key: 'id', type: 'text' },
    { label: 'Restaurant', key: 'restaurantName', type: 'text' },
    { label: 'Customer', key: 'customerName', type: 'text' },
    { label: 'Drop Address', key: 'deliveryAddress', type: 'text' },
    { label: 'Status', key: 'status', type: 'text' },
    { label: 'Value', key: 'totalAmount', type: 'text' }
  ];

  public claimColumns: ColumnConfig[] = [
    { header: 'Order ID', field: 'id' },
    { header: 'Restaurant', field: 'restaurantName' },
    { header: 'Drop Address', field: 'deliveryAddress' },
    { header: 'Value', field: 'totalAmount', type: 'currency' }
  ];

  public claimActions: ActionConfig[] = [
    { label: 'View Details', name: 'details', class: 'btn-secondary' },
    { label: 'Claim Delivery', name: 'claim', class: 'btn-primary' }
  ];
  public activeColumns: ColumnConfig[] = [
    { header: 'Order ID', field: 'id' },
    { header: 'Restaurant', field: 'restaurantName' },
    { header: 'Customer', field: 'customerName' },
    { header: 'Drop Address', field: 'deliveryAddress' },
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
    }
  ];

  public activeActions: ActionConfig[] = [
    { label: 'View Details', name: 'details', class: 'btn-secondary' },
    {
      label: 'Ship (Out for Delivery)',
      name: 'ship',
      class: 'btn-primary',
      showIf: (order) => order.status === 'Preparing' || order.status === 'Placed'
    },
    {
      label: 'Mark Delivered',
      name: 'deliver',
      class: 'btn-success',
      showIf: (order) => order.status === 'OutForDelivery'
    }
  ];

  ngOnInit(): void {
    this.currentUserName = this.authService.currentUserValue?.name || 'Rider Partner';
    this.loadPendingClaims();
    this.loadActiveDeliveries();
  }

  public loadPendingClaims(): void {
    this.orderService.getPendingDeliveries().subscribe({
      next: (list) => this.pendingClaims = list
    });
  }

  public loadActiveDeliveries(): void {
    this.orderService.getMyOrders().subscribe({
      next: (list) => this.activeDeliveries = list
    });
  }

  public toggleOnlineStatus(): void {
    this.isOnline = !this.isOnline;
    if (this.isOnline) {
      this.loadPendingClaims();
    } else {
      this.pendingClaims = [];
    }
  }

  public handleClaimAction(event: { action: string; item: any }): void {
    if (event.action === 'details') {
      this.selectedDelivery = event.item;
      this.isEditable = true;
      this.isModalOpen = true;
      return;
    }

    if (event.action === 'claim') {
      this.orderService.claimOrder(event.item.id).subscribe({
        next: () => {
          this.loadPendingClaims();
          this.loadActiveDeliveries();
        }
      });
    }
  }

  public handleActiveAction(event: { action: string; item: any }): void {
    if (event.action === 'details') {
      this.selectedDelivery = event.item;
      this.isEditable = true;
      this.isModalOpen = true;
      return;
    }

    if (event.action === 'ship') {
      this.orderService.updateOrderStatus(event.item.id, 'OutForDelivery').subscribe({
        next: () => this.loadActiveDeliveries()
      });
    } else if (event.action === 'deliver') {
      this.orderService.updateOrderStatus(event.item.id, 'Delivered').subscribe({
        next: () => this.loadActiveDeliveries()
      });
    }
  }

  public onModalClose(): void {
    this.isModalOpen = false;
  }

  public onModalSave(updatedData: any): void {
  if (this.selectedDelivery) {
    Object.assign(this.selectedDelivery, updatedData);
  }
  this.isModalOpen = false;
}
  public onLogout(): void {
    this.authService.logout();
  }
}
