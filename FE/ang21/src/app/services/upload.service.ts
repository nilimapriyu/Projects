import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { API_CONFIG } from '../config/api-endpoints.config';

@Injectable({
  providedIn: 'root'
})
export class UploadService {
  private http = inject(HttpClient);

  public uploadImage(file: File): Observable<{ url: string; fileName: string }> {
    const url = `${API_CONFIG.BASE_URL}${API_CONFIG.ENDPOINTS.uploads}/image`;
    const formData = new FormData();
    formData.append('file', file);
    return this.http.post<{ url: string; fileName: string }>(url, formData);
  }
}
