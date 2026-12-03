import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import {
  SmtpSettings,
  SmtpTestResponse,
  CandidateProfile,
  EmailTemplate,
  SendResponse,
  ExcelRecipient,
  BulkSendEvent,
  ScheduledEmailJob,
  TemplatePreviewResponse,
  AtsCheckResult,
  AtsImproveRequest,
  AtsImproveResponse
} from '../models/email.models';

type CustomTemplateRequest = Pick<EmailTemplate, 'name' | 'description' | 'defaultSubject' | 'htmlBody'>;

@Injectable({
  providedIn: 'root'
})
export class EmailApiService {
  private readonly baseUrl = 'http://localhost:5210/api/Email';

  constructor(private http: HttpClient) {}

  getSettings(): Observable<SmtpSettings> {
    return this.http.get<SmtpSettings>(`${this.baseUrl}/settings`);
  }

  saveSettings(settings: SmtpSettings): Observable<{ success: boolean; message: string }> {
    return this.http.post<{ success: boolean; message: string }>(`${this.baseUrl}/settings`, settings);
  }

  testSmtp(settings?: SmtpSettings): Observable<SmtpTestResponse> {
    return this.http.post<SmtpTestResponse>(`${this.baseUrl}/settings/test`, settings || {});
  }

  getTemplates(): Observable<EmailTemplate[]> {
    return this.http.get<EmailTemplate[]>(`${this.baseUrl}/templates`);
  }

  addTemplate(template: CustomTemplateRequest): Observable<EmailTemplate> {
    return this.http.post<EmailTemplate>(`${this.baseUrl}/templates`, template);
  }

  updateTemplate(id: string, template: CustomTemplateRequest): Observable<EmailTemplate> {
    return this.http.put<EmailTemplate>(`${this.baseUrl}/templates/${encodeURIComponent(id)}`, template);
  }

  deleteTemplate(id: string): Observable<{ success: boolean }> {
    return this.http.delete<{ success: boolean }>(`${this.baseUrl}/templates/${encodeURIComponent(id)}`);
  }

  getSampleProfile(): Observable<CandidateProfile> {
    return this.http.get<CandidateProfile>(`${this.baseUrl}/profile/sample`);
  }

  previewTemplate(payload: {
    templateId: string;
    profile: CandidateProfile;
    recipientName?: string;
    recipientCompany?: string;
    subjectTemplate?: string;
  }): Observable<TemplatePreviewResponse> {
    return this.http.post<TemplatePreviewResponse>(`${this.baseUrl}/templates/preview`, payload);
  }

  sendSingleEmail(formData: FormData): Observable<SendResponse> {
    return this.http.post<SendResponse>(`${this.baseUrl}/send`, formData);
  }

  scheduleSingleEmail(formData: FormData): Observable<ScheduledEmailJob> {
    return this.http.post<ScheduledEmailJob>(`${this.baseUrl}/schedule/single`, formData);
  }

  scheduleBulkEmails(formData: FormData): Observable<ScheduledEmailJob> {
    return this.http.post<ScheduledEmailJob>(`${this.baseUrl}/schedule/bulk`, formData);
  }

  getScheduledEmails(): Observable<ScheduledEmailJob[]> {
    return this.http.get<ScheduledEmailJob[]>(`${this.baseUrl}/scheduled`);
  }

  cancelScheduledEmail(id: string): Observable<{ success: boolean }> {
    return this.http.delete<{ success: boolean }>(`${this.baseUrl}/scheduled/${encodeURIComponent(id)}`);
  }

  parseResume(file: File): Observable<CandidateProfile> {
    const formData = new FormData();
    formData.append('file', file, file.name);
    return this.http.post<CandidateProfile>(`${this.baseUrl}/resume/parse`, formData);
  }

  parseExcel(file: File): Observable<ExcelRecipient[]> {
    const formData = new FormData();
    formData.append('file', file, file.name);
    return this.http.post<ExcelRecipient[]>(`${this.baseUrl}/excel/parse`, formData);
  }

  downloadSampleCsv(): Observable<Blob> {
    return this.http.get(`${this.baseUrl}/excel/sample`, { responseType: 'blob' });
  }

  sendBulkEmails(formData: FormData): Observable<BulkSendEvent> {
    return new Observable<BulkSendEvent>((observer) => {
      const controller = new AbortController();

      void (async () => {
        try {
          const response = await fetch(`${this.baseUrl}/send-bulk`, {
            method: 'POST',
            body: formData,
            signal: controller.signal
          });

          if (!response.ok) {
            const body = await response.text();
            let message = `Bulk send failed (${response.status})`;
            try {
              const error = JSON.parse(body) as {
                error?: string;
                title?: string;
                errors?: Record<string, string | string[]>;
              };
              const validationMessage = Object.values(error.errors ?? {})
                .flatMap(messages => Array.isArray(messages) ? messages : [messages])
                .find(Boolean);
              message = validationMessage || error.error || error.title || message;
            } catch {
              message = body || message;
            }
            throw new Error(message);
          }

          if (!response.body) {
            throw new Error('The server did not provide a progress stream.');
          }

          const reader = response.body.getReader();
          const decoder = new TextDecoder();
          let bufferedText = '';

          const emitLine = (line: string): void => {
            if (line.trim()) {
              observer.next(JSON.parse(line) as BulkSendEvent);
            }
          };

          while (true) {
            const { done, value } = await reader.read();
            if (done) break;

            bufferedText += decoder.decode(value, { stream: true });
            const lines = bufferedText.split('\n');
            bufferedText = lines.pop() ?? '';
            lines.forEach(emitLine);
          }

          bufferedText += decoder.decode();
          emitLine(bufferedText);
          observer.complete();
        } catch (error) {
          if (!controller.signal.aborted) {
            observer.error(error);
          }
        }
      })();

      return () => controller.abort();
    });
  }

  checkAts(file: File, targetRole?: string, jobDescription?: string): Observable<AtsCheckResult> {
    const formData = new FormData();
    formData.append('file', file, file.name);
    if (targetRole) formData.append('targetRole', targetRole);
    if (jobDescription) formData.append('jobDescription', jobDescription);
    return this.http.post<AtsCheckResult>(`${this.baseUrl}/ats/check`, formData);
  }

  improveAtsResume(request: AtsImproveRequest): Observable<AtsImproveResponse> {
    return this.http.post<AtsImproveResponse>(`${this.baseUrl}/ats/improve`, request);
  }

  downloadImprovedDocx(request: AtsImproveRequest): Observable<Blob> {
    return this.http.post(`${this.baseUrl}/ats/download-docx`, request, { responseType: 'blob' });
  }
}
