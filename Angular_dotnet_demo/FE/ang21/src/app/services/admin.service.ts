import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { API_CONFIG } from '../config/api-endpoints.config';

// 1. Backend के DTOs के अनुसार TypeScript Interfaces
export interface TopSellingItem {
  menuItemId: string;
  itemName: string;
  restaurantName: string;
  price: number;
  totalQuantitySold: number;
  totalRevenueGenerated: number;
}

export interface TopRestaurant {
  restaurantId: string;
  restaurantName: string;
  ownerName: string;
  totalOrdersReceived: number;
  totalEarnings: number;
}

export interface RecentOrderSummary {
  orderId: string;
  customerName: string;
  restaurantName: string;
  deliveryPartnerName: string | null;
  totalAmount: number;
  status: string;
  createdAt: string;
}

export interface AdminDashboardStats {
  totalRevenue: number;
  totalOrders: number;
  totalCustomers: number;
  totalRestaurants: number;
  totalRiders: number;
  topSellingItems: TopSellingItem[];
  topRestaurants: TopRestaurant[];
  recentOrders: RecentOrderSummary[];
}

@Injectable({
  providedIn: 'root'
})
export class AdminService {
  private http = inject(HttpClient);

  // Backend API (GET: api/Admin/dashboard-stats) को कॉल करने का मेथड
  public getDashboardStats(): Observable<AdminDashboardStats> {
    const url = `${API_CONFIG.BASE_URL}/Admin/dashboard-stats`;
    return this.http.get<AdminDashboardStats>(url);
  }
}
