import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { OrderService } from '../../../services/order.service';
import { DataTableComponent } from '../../shared/data-table/data-table.component';
import { ColumnConfig, ActionConfig } from '../../../models/table-config.model';
import { Order } from '../../../models/order.model';
import { DetailModalComponent, ModalField } from '../../shared/detail-modal/detail-modal.component';
import { DatePickerComponent } from "../../shared/date-picker/date-picker.component";

@Component({
  selector: 'app-hotel-orders',
  standalone: true,
  imports: [CommonModule, FormsModule, DataTableComponent, DetailModalComponent, DatePickerComponent],
  templateUrl: './hotel-orders.component.html',
  styleUrls: ['./hotel-orders.component.scss']
})
export class HotelOrdersComponent implements OnInit {
  private orderService = inject(OrderService);


  public allOrders: Order[] = [];
  public incomingOrders: Order[] = [];
  public selectedStatus: string = '';
  public selectedDate: string = '';

  public onDateSelected(date: string): void {
    this.selectedDate = date;
    console.log('Selected date:', date);
  }

  public orderColumns: ColumnConfig[] = [
    { header: 'Order ID', field: 'id' },
    { header: 'Customer', field: 'customerName' },
    { header: 'Drop Address', field: 'deliveryAddress' },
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
    }
  ];

  public isModalOpen = false;
  public selectedItem: any = null;
  public isEditable = true;
  public modalFields: ModalField[] = [
    { label: 'Order ID', key: 'id', type: 'text' },
    { label: 'Customer', key: 'customerName', type: 'text' },
    { label: 'Drop Address', key: 'deliveryAddress', type: 'text' },
    { label: 'Total Price', key: 'totalAmount', type: 'text' },
    { label: 'Status', key: 'status', type: 'text' }
  ];
  // 📊 Export Hotel Orders to CSV
  public exportOrdersCsv(): void {
    if (!this.incomingOrders || this.incomingOrders.length === 0) {
      alert('No orders available to export.');
      return;
    }

    // 1. CSV Headers
    const headers = ['Order ID', 'Order Number', 'Customer Name', 'Drop Address', 'Total Amount (INR)', 'Status', 'Order Date'];

    // 2. Data Rows with proper escaping
    const rows = this.incomingOrders.map(order => [
      order.id,
      order.orderNumber || `#ORD-${order.id.substring(0, 6).toUpperCase()}`,
      `"${(order.customerName || 'N/A').replace(/"/g, '""')}"`,
      `"${(order.deliveryAddress || '').replace(/"/g, '""')}"`,
      order.totalAmount.toFixed(2),
      order.status,
      order.createdAt ? new Date(order.createdAt).toLocaleString() : 'N/A'
    ]);

    // 3. UTF-8 BOM (\uFEFF) for Excel compatibility
    const csvContent = '\uFEFF' + [headers.join(','), ...rows.map(r => r.join(','))].join('\r\n');
    const blob = new Blob([csvContent], { type: 'text/csv;charset=utf-8;' });

    // 4. File name with date
    const dateStr = new Date().toISOString().slice(0, 10);
    const fileName = `Hotel_Orders_${dateStr}.csv`;

    // 5. Trigger download
    const url = window.URL.createObjectURL(blob);
    const a = document.createElement('a');
    a.href = url;
    a.download = fileName;
    a.click();
    window.URL.revokeObjectURL(url);
  }

  public orderActions: ActionConfig[] = [
    {
      label: 'View Details',
      name: 'details',
      class: 'btn-secondary'
    },
    {
      label: 'Accept & Prepare',
      name: 'prepare',
      class: 'btn-success',
      showIf: (order) => order.status === 'Placed'
    }
  ];

  ngOnInit(): void {
    this.loadIncomingOrders();
  }

  public onStatusChange(status: string): void {
    this.selectedStatus = status;
    if (!status) {
      this.loadIncomingOrders();
      return;
    }

    this.orderService.getOrdersByStatus(status).subscribe({
      next: (list) => {
        this.incomingOrders = list;
      },
      error: (err) => {
        console.error('Failed to filter orders by status', err);
      }
    });
  }

  private loadIncomingOrders(): void {
    this.orderService.getMyOrders().subscribe({
      next: (list) => {
        this.incomingOrders = list;
      }
    });
  }

  public handleOrderAction(event: { action: string; item: any }): void {
    if (event.action === 'details') {
      this.selectedItem = event.item;
      this.isEditable = true;
      this.isModalOpen = true;
      return;
    }

    if (event.action === 'prepare') {
      this.orderService.updateOrderStatus(event.item.id, 'Preparing').subscribe({
        next: () => this.loadIncomingOrders()
      });
    }
  }

  public onModalClose(): void {
    this.isModalOpen = false;
  }

  public onModalSave(updatedData: any): void {
    if (this.selectedItem) {
      Object.assign(this.selectedItem, updatedData);
    }
    this.isModalOpen = false;
  }
}
