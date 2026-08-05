import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { API_CONFIG } from '../config/api-endpoints.config';
import { Restaurant } from '../models/restaurant.model';

@Injectable({
  providedIn: 'root'
})
export class RestaurantService {
  private http = inject(HttpClient);

  public getAllRestaurants(includePending = false): Observable<Restaurant[]> {
    const url = `${API_CONFIG.BASE_URL}${API_CONFIG.ENDPOINTS.restaurants}?includePending=${includePending}`;
    return this.http.get<Restaurant[]>(url);
  }

  public getRestaurantById(id: string): Observable<Restaurant> {
    const url = `${API_CONFIG.BASE_URL}${API_CONFIG.ENDPOINTS.restaurants}/${id}`;
    return this.http.get<Restaurant>(url);
  }

  public getMyRestaurant(): Observable<Restaurant> {
    const url = `${API_CONFIG.BASE_URL}${API_CONFIG.ENDPOINTS.restaurants}/my-restaurant`;
    return this.http.get<Restaurant>(url);
  }

  public createRestaurant(payload: { name: string; address: string; cuisineType: string }): Observable<Restaurant> {
    const url = `${API_CONFIG.BASE_URL}${API_CONFIG.ENDPOINTS.restaurants}`;
    return this.http.post<Restaurant>(url, payload);
  }

  public approveRestaurant(id: string, isApproved = true): Observable<Restaurant> {
    const url = `${API_CONFIG.BASE_URL}${API_CONFIG.ENDPOINTS.restaurants}/${id}/approve?isApproved=${isApproved}`;
    return this.http.put<Restaurant>(url, {});
  }
}
