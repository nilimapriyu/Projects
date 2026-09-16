import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { OrderService } from '../../../services/order.service';
import { DataTableComponent } from '../../shared/data-table/data-table.component';
import { ColumnConfig , ActionConfig} from '../../../models/table-config.model';
import { Order } from '../../../models/order.model';

@Component({
  selector: 'app-admin-orders',
  standalone: true,
  imports: [CommonModule, DataTableComponent],
  templateUrl: './admin-orders.component.html',
  styleUrls: ['./admin-orders.component.scss']
})
export class AdminOrdersComponent implements OnInit {
  private orderService = inject(OrderService);

  public ordersList: Order[] = [];
   // ⏳ Export Loading State
  public isExporting: boolean = false;
  public tableActions: ActionConfig[] = [
    { label: '📥', name: 'invoice', class: 'btn-icon', title: 'Download Invoice' }
  ];


  public columns: ColumnConfig[] = [
    { header: 'Order ID', field: 'id' },
    { header: 'Restaurant', field: 'restaurantName' },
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
  ngOnInit(): void {
    this.loadOrders();
  }

  private loadOrders(): void {
    this.orderService.getMyOrders().subscribe({
      next: (list) => this.ordersList = list
    });
  }

  public handleAction(event: { action: string; item: Order }): void {
    if (event.action === 'invoice') {
      this.downloadOrderInvoice(event.item);
    }
  }
  private downloadOrderInvoice(order: Order): void {
    this.orderService.downloadInvoice(order.id).subscribe({
      next: (blob: Blob) => {
        const url = window.URL.createObjectURL(blob);
        const link = document.createElement('a');
        link.href = url;
        link.download = `Invoice_ORD-${order.id.substring(0, 6).toUpperCase()}.html`;
        link.click();
        window.URL.revokeObjectURL(url);
      },
      error: (err) => console.error('Invoice download failed', err)
    });
  }
  public exportAllOrders(): void {
    this.isExporting = true;
    this.orderService.exportAllOrdersCsv().subscribe({
      next: (blob: Blob) => {
        const url = window.URL.createObjectURL(blob);
        const link = document.createElement('a');
        link.href = url;
        link.download = `Zwigy_Global_Orders_${new Date().toISOString().slice(0, 10)}.csv`;
        link.click();
        window.URL.revokeObjectURL(url);
        this.isExporting = false;
      },
      error: (err) => {
        console.error('CSV Export failed', err);
        this.isExporting = false;
      }
    });
  }
}
