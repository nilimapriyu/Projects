import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { PagedResult } from '../../../services/order.service';  
import { OrderService } from '../../../services/order.service';
import { DataTableComponent } from '../../shared/data-table/data-table.component';
import { ColumnConfig } from '../../../models/table-config.model';
import { Order } from '../../../models/order.model';

@Component({
  selector: 'app-admin-orders',
  standalone: true,
  imports: [CommonModule, DataTableComponent, FormsModule],
  templateUrl: './admin-orders.component.html',
  styleUrls: ['./admin-orders.component.scss']
})
export class AdminOrdersComponent implements OnInit {
  private orderService = inject(OrderService);

  public ordersList: Order[] = [];
  public selectedStatus: string = '';

  public isLoading: boolean = false;

  // 📄 Pagination State
  public currentPage: number = 1;
  public pageSize: number = 5;
  public totalCount: number = 0;
  public totalPages: number = 0;
  public hasPreviousPage: boolean = false;
  public hasNextPage: boolean = false;


  public columns: ColumnConfig[] = [
    { header: 'Order ID', field: 'orderNumber' },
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
    this.loadOrders(this.currentPage, this.pageSize);
  }

  public onStatusChange(status: string): void {
    this.selectedStatus = status;
    if (!status) {
      this.currentPage = 1;
      this.loadOrders(this.currentPage, this.pageSize);
      return;
    }

    this.isLoading = true;
    this.orderService.getOrdersByStatus(status).subscribe({
      next: (list) => {
        this.ordersList = list;
        this.totalCount = list.length;
        this.currentPage = 1;
        this.totalPages = 1;
        this.hasPreviousPage = false;
        this.hasNextPage = false;
        this.isLoading = false;
      },
      error: (err) => {
        console.error('Failed to filter orders by status', err);
        this.isLoading = false;
      }
    });
  }
  public loadOrders(page: number, size: number): void {
    this.isLoading = true;
    this.orderService.getPagedOrders(page, size).subscribe({
      next: (response: PagedResult<Order>) => {
        this.ordersList = response.items;
        this.totalCount = response.totalCount;
        this.currentPage = response.pageNumber;
        this.pageSize = response.pageSize;
        this.totalPages = response.totalPages;
        this.hasPreviousPage = response.hasPreviousPage;
        this.hasNextPage = response.hasNextPage;
        this.isLoading = false;
      },
      error: (err) => {
        console.error('Failed to load paged orders', err);
        this.isLoading = false;
      }
    });
  }
  public onPreviousPage(): void {
    if (this.hasPreviousPage) {
      this.loadOrders(this.currentPage - 1, this.pageSize);
    }
  }
 
  public onNextPage(): void {
    if (this.hasNextPage) {
      this.loadOrders(this.currentPage + 1, this.pageSize);
    }
  }
  
  public onPageSizeChange(newSize: number): void {
    this.pageSize = newSize;
    this.currentPage = 1;
    this.loadOrders(1, this.pageSize);
  }
  }

