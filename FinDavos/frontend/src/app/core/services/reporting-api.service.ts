import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiResponse } from '../models/auth.model';
import {
  DashboardMetricsDto,
  FolderDto,
  ReportConfigurationDto,
  ReportDto,
  ReportPreviewDto
} from '../models/reporting.model';

@Injectable({ providedIn: 'root' })
export class ReportingApiService {
  private readonly http = inject(HttpClient);
  private readonly apiBaseUrl = 'http://localhost:5100/api';

  getDashboardMetrics(): Observable<ApiResponse<DashboardMetricsDto>> {
    return this.http.get<ApiResponse<DashboardMetricsDto>>(`${this.apiBaseUrl}/dashboard/metrics`);
  }

  getFolders(search?: string): Observable<ApiResponse<FolderDto[]>> {
    let params = new HttpParams();
    if (search) {
      params = params.set('search', search);
    }
    return this.http.get<ApiResponse<FolderDto[]>>(`${this.apiBaseUrl}/folders`, { params });
  }

  createFolder(name: string, parentFolderId?: string): Observable<ApiResponse<FolderDto>> {
    return this.http.post<ApiResponse<FolderDto>>(`${this.apiBaseUrl}/folders`, { name, parentFolderId });
  }

  renameFolder(id: string, name: string): Observable<ApiResponse<FolderDto>> {
    return this.http.put<ApiResponse<FolderDto>>(`${this.apiBaseUrl}/folders/${id}`, { name });
  }

  deleteFolder(id: string): Observable<ApiResponse<unknown>> {
    return this.http.delete<ApiResponse<unknown>>(`${this.apiBaseUrl}/folders/${id}`);
  }

  getReports(folderId?: string, search?: string): Observable<ApiResponse<ReportDto[]>> {
    let params = new HttpParams();
    if (folderId) {
      params = params.set('folderId', folderId);
    }
    if (search) {
      params = params.set('search', search);
    }
    return this.http.get<ApiResponse<ReportDto[]>>(`${this.apiBaseUrl}/reports`, { params });
  }

  createReport(payload: {
    title: string;
    description?: string;
    folderId: string;
    layoutJson?: string;
    datasetId?: string;
  }): Observable<ApiResponse<ReportDto>> {
    return this.http.post<ApiResponse<ReportDto>>(`${this.apiBaseUrl}/reports`, payload);
  }

  deleteReport(id: string): Observable<ApiResponse<unknown>> {
    return this.http.delete<ApiResponse<unknown>>(`${this.apiBaseUrl}/reports/${id}`);
  }

  saveReportConfiguration(
    reportId: string,
    layoutJson: string,
    datasetId?: string
  ): Observable<ApiResponse<ReportConfigurationDto>> {
    return this.http.put<ApiResponse<ReportConfigurationDto>>(
      `${this.apiBaseUrl}/reports/${reportId}/configuration`,
      { layoutJson, datasetId }
    );
  }

  previewReport(reportId: string): Observable<ApiResponse<ReportPreviewDto>> {
    return this.http.post<ApiResponse<ReportPreviewDto>>(
      `${this.apiBaseUrl}/reports/${reportId}/preview`,
      {}
    );
  }

  exportReport(reportId: string, format: 1 | 2): Observable<Blob> {
    return this.http.post(
      `${this.apiBaseUrl}/reports/${reportId}/export`,
      { format },
      { responseType: 'blob' }
    );
  }
}
