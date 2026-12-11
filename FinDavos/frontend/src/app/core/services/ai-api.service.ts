import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiResponse } from '../models/auth.model';

export interface GeneratedReportDraft {
  needsClarification: boolean;
  clarificationQuestion?: string;
  suggestedTitle?: string;
  datasetId?: string;
  layoutJson?: string;
  disclaimer: string;
}

export interface GenerateSqlResponse {
  generatedSql: string;
  isValidatedReadOnly: boolean;
  columns: string[];
  rows: Record<string, unknown>[];
  disclaimer: string;
}

export interface ChatResponse {
  sessionId: string;
  reply: string;
  generatedSql?: string;
  disclaimer: string;
}

@Injectable({ providedIn: 'root' })
export class AiApiService {
  private readonly http = inject(HttpClient);
  private readonly apiBaseUrl = 'http://localhost:5100/api/ai';

  generateReport(prompt: string, preferredDatasetId?: string): Observable<ApiResponse<GeneratedReportDraft>> {
    return this.http.post<ApiResponse<GeneratedReportDraft>>(`${this.apiBaseUrl}/generate-report`, {
      prompt,
      preferredDatasetId
    });
  }

  generateSql(question: string, execute = true): Observable<ApiResponse<GenerateSqlResponse>> {
    return this.http.post<ApiResponse<GenerateSqlResponse>>(`${this.apiBaseUrl}/generate-sql`, {
      question,
      execute
    });
  }

  chat(message: string, sessionId?: string): Observable<ApiResponse<ChatResponse>> {
    return this.http.post<ApiResponse<ChatResponse>>(`${this.apiBaseUrl}/chat`, {
      message,
      sessionId
    });
  }
}
