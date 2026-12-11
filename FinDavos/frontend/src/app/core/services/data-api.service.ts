import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiResponse } from '../models/auth.model';
import { DatasetDto, DatasetPreviewDto } from '../models/data.model';

@Injectable({ providedIn: 'root' })
export class DataApiService {
  private readonly http = inject(HttpClient);
  private readonly apiBaseUrl = 'http://localhost:5100/api';

  getDatasets(): Observable<ApiResponse<DatasetDto[]>> {
    return this.http.get<ApiResponse<DatasetDto[]>>(`${this.apiBaseUrl}/datasets`);
  }

  uploadDataset(file: File, name?: string, isShared = false): Observable<ApiResponse<DatasetDto>> {
    const formData = new FormData();
    formData.append('file', file);
    if (name) formData.append('name', name);
    formData.append('isShared', String(isShared));
    return this.http.post<ApiResponse<DatasetDto>>(`${this.apiBaseUrl}/datasets/upload`, formData);
  }

  previewDataset(id: string, maxRows = 50): Observable<ApiResponse<DatasetPreviewDto>> {
    return this.http.get<ApiResponse<DatasetPreviewDto>>(`${this.apiBaseUrl}/datasets/${id}/preview?maxRows=${maxRows}`);
  }

  previewTransformationPipeline(
    datasetId: string,
    steps: { type: number; config: unknown }[],
    maxRows = 100
  ): Observable<ApiResponse<{ columns: string[]; rows: Record<string, unknown>[]; totalRows: number }>> {
    return this.http.post<ApiResponse<{ columns: string[]; rows: Record<string, unknown>[]; totalRows: number }>>(
      `${this.apiBaseUrl}/transformations/preview`,
      { datasetId, steps, maxRows }
    );
  }

  saveTransformationPipeline(
    datasetId: string,
    name: string,
    steps: { type: number; config: unknown }[]
  ): Observable<ApiResponse<unknown>> {
    return this.http.post<ApiResponse<unknown>>(`${this.apiBaseUrl}/transformations/save`, {
      datasetId,
      name,
      steps
    });
  }
}
