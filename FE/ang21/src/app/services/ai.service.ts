import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { API_CONFIG } from '../config/api-endpoints.config';
import { EtaPredictionRequest, EtaPredictionResponse, SmartSearchResponse } from '../models/ai.model';

@Injectable({
  providedIn: 'root'
})
export class AiService {
  private http = inject(HttpClient);
  private baseUrl = `${API_CONFIG.BASE_URL}${API_CONFIG.ENDPOINTS.ai}`;

  public smartSearch(query: string, vegOnly?: boolean, maxPrice?: number): Observable<SmartSearchResponse> {
    return this.http.post<SmartSearchResponse>(`${this.baseUrl}/smart-search`, {
      query,
      veg_only: vegOnly,
      max_price: maxPrice
    });
  }

  public predictEta(request: EtaPredictionRequest): Observable<EtaPredictionResponse> {
    return this.http.post<EtaPredictionResponse>(`${this.baseUrl}/predict-eta`, request);
  }
}

