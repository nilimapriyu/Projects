import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { API_CONFIG } from '../config/api-endpoints.config';
import { MenuItem } from '../models/menu-item.model';

@Injectable({
  providedIn: 'root'
})
export class MenuService {
  private http = inject(HttpClient);

  public getMenuItemsByRestaurant(restaurantId: string, onlyAvailable = false): Observable<MenuItem[]> {
    const url = `${API_CONFIG.BASE_URL}${API_CONFIG.ENDPOINTS.menu}/restaurant/${restaurantId}?onlyAvailable=${onlyAvailable}`;
    return this.http.get<MenuItem[]>(url);
  }

  public getMenuItemById(id: string): Observable<MenuItem> {
    const url = `${API_CONFIG.BASE_URL}${API_CONFIG.ENDPOINTS.menu}/${id}`;
    return this.http.get<MenuItem>(url);
  }

  public createMenuItem(payload: {
    restaurantId: string;
    name: string;
    description: string;
    price: number;
    category?: string;
    isVeg?: boolean;
    imageUrl?: string;
    isBestSeller?: boolean;
  }): Observable<MenuItem> {
    const url = `${API_CONFIG.BASE_URL}${API_CONFIG.ENDPOINTS.menu}`;
    return this.http.post<MenuItem>(url, payload);
  }

  public updateMenuItem(id: string, payload: Partial<MenuItem>): Observable<MenuItem> {
    const url = `${API_CONFIG.BASE_URL}${API_CONFIG.ENDPOINTS.menu}/${id}`;
    return this.http.put<MenuItem>(url, payload);
  }

  public deleteMenuItem(id: string): Observable<any> {
    const url = `${API_CONFIG.BASE_URL}${API_CONFIG.ENDPOINTS.menu}/${id}`;
    return this.http.delete(url);
  }
}
