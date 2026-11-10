import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { API_CONFIG } from '../config/api-endpoints.config';
import { Order } from '../models/order.model';

export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
  totalPages: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
}

@Injectable({
  providedIn: 'root'
})


export class OrderService {
  private http = inject(HttpClient);

  public getMyOrders(): Observable<Order[]> {
    const url = `${API_CONFIG.BASE_URL}${API_CONFIG.ENDPOINTS.orders}`;
    return this.http.get<Order[]>(url);
  }

  public getOrderById(id: string): Observable<Order> {
    const url = `${API_CONFIG.BASE_URL}${API_CONFIG.ENDPOINTS.orders}/${id}`;
    return this.http.get<Order>(url);
  }

  public placeOrder(payload: { restaurantId: string; deliveryAddress: string; items: Array<{ menuItemId: string; quantity: number }> }): Observable<Order> {
    const url = `${API_CONFIG.BASE_URL}${API_CONFIG.ENDPOINTS.orders}`;
    return this.http.post<Order>(url, payload);
  }

  public getPendingDeliveries(): Observable<Order[]> {
    const url = `${API_CONFIG.BASE_URL}${API_CONFIG.ENDPOINTS.orders}/pending-delivery`;
    return this.http.get<Order[]>(url);
  }

  public claimOrder(id: string): Observable<Order> {
    const url = `${API_CONFIG.BASE_URL}${API_CONFIG.ENDPOINTS.orders}/${id}/claim`;
    return this.http.put<Order>(url, {});
  }

  public updateOrderStatus(id: string, status: string): Observable<Order> {
    const url = `${API_CONFIG.BASE_URL}${API_CONFIG.ENDPOINTS.orders}/${id}/status?status=${status}`;
    return this.http.put<Order>(url, {});
  }
  public updateOrder(
    id: string,
    payload: { restaurantId?: string | null; deliveryAddress?: string; totalAmount?: number; status?: string }
  ): Observable<Order> {
    const url = `${API_CONFIG.BASE_URL}${API_CONFIG.ENDPOINTS.orders}/${id}`;
    return this.http.put<Order>(url, payload);
  }

    // ❌ Cancel Order (sirf User, sirf Placed order)
  public cancelOrder(id: string): Observable<Order> {
    const url = `${API_CONFIG.BASE_URL}${API_CONFIG.ENDPOINTS.orders}/${id}/cancel`;
    return this.http.put<Order>(url, {});
  }
  // 📄 1. Single Order HTML Invoice Download
  public downloadInvoice(orderId: string): Observable<Blob> {
    const url = `${API_CONFIG.BASE_URL}${API_CONFIG.ENDPOINTS.orders}/${orderId}/invoice`;
    return this.http.get(url, { responseType: 'blob' });
  }

  // 📊 2. Bulk All Orders CSV Export
  public exportAllOrdersCsv(): Observable<Blob> {
    const url = `${API_CONFIG.BASE_URL}${API_CONFIG.ENDPOINTS.orders}/export-csv`;
    return this.http.get(url, { responseType: 'blob' });
  }

  // 📄 Backend Pagination API को कॉल करने का मेथड
  public getPagedOrders(pageNumber: number = 1, pageSize: number = 10): Observable<PagedResult<Order>> {
    const url = `${API_CONFIG.BASE_URL}${API_CONFIG.ENDPOINTS.orders}/paged?pageNumber=${pageNumber}&pageSize=${pageSize}`;
    return this.http.get<PagedResult<Order>>(url);
  }

  public getOrdersByStatus(status: string): Observable<Order[]> {
    const url = `${API_CONFIG.BASE_URL}${API_CONFIG.ENDPOINTS.orders}/by-status?status=${status}`;
    return this.http.get<Order[]>(url);
  }

  public getOrderByStatus(status: string): Observable<Order[]> {
    return this.getOrdersByStatus(status);
  }
}

