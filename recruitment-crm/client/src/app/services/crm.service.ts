import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable, catchError, of, tap } from 'rxjs';
import {
  ActivityDto,
  ApplicationDto,
  CandidateDto,
  CandidateMatchResultDto,
  ClientDto,
  CopilotQueryResponse,
  DashboardSummaryDto,
  JobDto,
  RecruitmentStage,
  ResumeParseResultDto,
  ResumeEnhancementRequest,
  ResumeEnhancementResultDto
} from '../models/crm.models';

@Injectable({
  providedIn: 'root'
})
export class CrmService {
  private apiUrl = 'http://localhost:5150/api/v1';

  // Reactive State Streams
  private isDarkModeSubject = new BehaviorSubject<boolean>(true);
  public isDarkMode$ = this.isDarkModeSubject.asObservable();

  private selectedJobSubject = new BehaviorSubject<JobDto | null>(null);
  public selectedJob$ = this.selectedJobSubject.asObservable();

  private applicationsSubject = new BehaviorSubject<ApplicationDto[]>([]);
  public applications$ = this.applicationsSubject.asObservable();

  constructor(private http: HttpClient) {}

  public toggleTheme(): void {
    this.isDarkModeSubject.next(!this.isDarkModeSubject.value);
  }

  public setSelectedJob(job: JobDto | null): void {
    this.selectedJobSubject.next(job);
  }

  // Dashboard API
  public getDashboardSummary(): Observable<DashboardSummaryDto> {
    return this.http.get<DashboardSummaryDto>(`${this.apiUrl}/dashboard/summary`).pipe(
      catchError(err => {
        console.error('Error fetching dashboard summary:', err);
        return of({
          totalOpenJobs: 5,
          totalCandidates: 48,
          totalActiveApplications: 12,
          pendingFollowUpsCount: 3,
          totalPlacementsRevenueNormalized: 350000,
          stageBreakdown: { 'MatchingShortlist': 4, 'ScreeningInterview': 3, 'Submission': 2, 'OfferNegotiation': 1 },
          recentActivities: []
        });
      })
    );
  }

  // Analytics Intelligence API
  public getAnalytics(role?: string, jobId?: string): Observable<any> {
    let url = `${this.apiUrl}/dashboard/analytics`;
    const params: string[] = [];
    if (role) params.push(`role=${encodeURIComponent(role)}`);
    if (jobId) params.push(`jobId=${encodeURIComponent(jobId)}`);
    if (params.length > 0) url += `?${params.join('&')}`;
    return this.http.get<any>(url).pipe(
      catchError(err => {
        console.error('Error fetching analytics:', err);
        return of(null);
      })
    );
  }

  // Jobs API
  public getJobs(): Observable<JobDto[]> {
    return this.http.get<JobDto[]>(`${this.apiUrl}/jobs`).pipe(
      tap(jobs => {
        if (jobs.length > 0 && !this.selectedJobSubject.value) {
          this.selectedJobSubject.next(jobs[0]);
        }
      }),
      catchError(err => {
        console.error('Error fetching jobs:', err);
        return of([]);
      })
    );
  }

  // Candidate Matching Engine API (Explainable 5-factor scoring)
  public getJobMatches(jobId: string): Observable<CandidateMatchResultDto[]> {
    return this.http.get<CandidateMatchResultDto[]>(`${this.apiUrl}/jobs/${jobId}/matches`).pipe(
      catchError(err => {
        console.error('Error fetching matches:', err);
        return of([]);
      })
    );
  }

  // Applications & Kanban Pipeline API
  public getApplications(jobId?: string): Observable<ApplicationDto[]> {
    const url = jobId ? `${this.apiUrl}/applications?jobId=${jobId}` : `${this.apiUrl}/applications`;
    return this.http.get<ApplicationDto[]>(url).pipe(
      tap(apps => this.applicationsSubject.next(apps)),
      catchError(err => {
        console.error('Error fetching applications:', err);
        return of([]);
      })
    );
  }

  public updateApplicationStage(
    applicationId: string,
    newStage: RecruitmentStage,
    newStatus: number,
    comments?: string
  ): Observable<ApplicationDto> {
    const payload = {
      newStage,
      newStatus,
      comments: comments || `Moved to stage ${newStage}`
    };
    return this.http.patch<ApplicationDto>(`${this.apiUrl}/applications/${applicationId}/stage`, payload).pipe(
      tap(updatedApp => {
        const current = this.applicationsSubject.value;
        const index = current.findIndex(a => a.id === updatedApp.id);
        if (index > -1) {
          current[index] = updatedApp;
          this.applicationsSubject.next([...current]);
        }
      })
    );
  }

  public createApplication(jobId: string, candidateId: string): Observable<ApplicationDto> {
    return this.http.post<ApplicationDto>(`${this.apiUrl}/applications`, {
      jobId,
      candidateId,
      initialStage: RecruitmentStage.MatchingShortlist
    }).pipe(
      tap(newApp => {
        const current = this.applicationsSubject.value;
        this.applicationsSubject.next([newApp, ...current]);
      })
    );
  }

  // Automated Process Pipeline Engine API
  public autoAdvancePipeline(jobId?: string): Observable<{ count: number; totalScanned: number; messages: string[] }> {
    const url = jobId 
      ? `${this.apiUrl}/applications/auto-advance-pipeline?jobId=${jobId}` 
      : `${this.apiUrl}/applications/auto-advance-pipeline`;
    return this.http.post<{ count: number; totalScanned: number; messages: string[] }>(url, {}).pipe(
      tap(() => this.getApplications(jobId).subscribe())
    );
  }

  // Resume Parsing & Ingestion (Prompt Injection Defense + Field Confidence)
  public uploadResume(fileName: string, resumeContent: string): Observable<ResumeParseResultDto> {
    return this.http.post<ResumeParseResultDto>(`${this.apiUrl}/candidates/resume`, {
      fileName,
      resumeContent
    });
  }

  public uploadResumeFile(file: File): Observable<ResumeParseResultDto> {
    const formData = new FormData();
    formData.append('file', file, file.name);
    return this.http.post<ResumeParseResultDto>(`${this.apiUrl}/candidates/upload-file`, formData);
  }

  // 1-Click AI Resume Enhancer & ATS Optimizer
  public enhanceResume(request: ResumeEnhancementRequest): Observable<ResumeEnhancementResultDto> {
    return this.http.post<ResumeEnhancementResultDto>(`${this.apiUrl}/candidates/enhance-resume`, request);
  }

  public enhanceAndSaveResume(candidateId: string, request: ResumeEnhancementRequest): Observable<ResumeEnhancementResultDto> {
    return this.http.post<ResumeEnhancementResultDto>(`${this.apiUrl}/candidates/${candidateId}/enhance-and-save`, request);
  }

  // Recruiter Copilot Bot NLP Query API
  public queryCopilot(query: string, contextJobId?: string): Observable<CopilotQueryResponse> {
    return this.http.post<CopilotQueryResponse>(`${this.apiUrl}/copilot/query`, {
      query,
      contextJobId
    });
  }

  // Clients API
  public getClients(): Observable<ClientDto[]> {
    return this.http.get<ClientDto[]>(`${this.apiUrl}/clients`).pipe(
      catchError(err => of([]))
    );
  }

  // Activities API
  public getActivities(): Observable<ActivityDto[]> {
    return this.http.get<ActivityDto[]>(`${this.apiUrl}/activities`).pipe(
      catchError(err => of([]))
    );
  }
}

