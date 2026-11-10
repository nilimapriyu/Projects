import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { API_CONFIG } from '../config/api-endpoints.config';

export type ExportType = 'users' | 'riders' | 'restaurants' | 'orders';

@Injectable({
  providedIn: 'root'
})
export class ExportService {
  private http = inject(HttpClient);

  // 1. API Call to get CSV as Blob
  public getCsvBlob(entityType: ExportType): Observable<Blob> {
    const url = `${API_CONFIG.BASE_URL}${API_CONFIG.ENDPOINTS.export}/${entityType}`;
    return this.http.get(url, { responseType: 'blob' });
  }

  // 2. Browser file download trigger
  public triggerDownload(blob: Blob, defaultFileName: string): void {
    const url = window.URL.createObjectURL(blob);
    const anchor = document.createElement('a');
    anchor.href = url;
    anchor.download = defaultFileName;
    anchor.click();
    window.URL.revokeObjectURL(url);
  }

  // 3. One-step export and download helper
  public exportAndDownload(entityType: ExportType, fileNamePrefix: string): Observable<Blob> {
    const observable = this.getCsvBlob(entityType);
    observable.subscribe({
      next: (blob) => {
        const dateStr = new Date().toISOString().slice(0, 10);
        this.triggerDownload(blob, `${fileNamePrefix}_${dateStr}.csv`);
      },
      error: (err) => {
        console.error(`Export failed for ${entityType}`, err);
      }
    });
    return observable;
  }
}
