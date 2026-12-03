import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable, tap } from 'rxjs';

export type UserRoleName =
  | 'SuperAdmin'
  | 'AgencyAdmin'
  | 'Recruiter'
  | 'CorporateHr'
  | 'Client'
  | 'Candidate';

export interface UserSession {
  token: string;
  userId: string;
  fullName: string;
  email: string;
  role: UserRoleName;
  organizationId: string;
  organizationName: string;
  clientId?: string;
  candidateId?: string;
}

export interface DemoAccount {
  label: string;
  role: UserRoleName;
  accessScope: string;
  email: string;
  password: string;
  company: string;
  avatar: string;
}

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private apiUrl = 'http://localhost:5150/api/v1/auth';

  public static readonly DEMO_ACCOUNTS: DemoAccount[] = [
    {
      label: 'Super Admin',
      role: 'SuperAdmin',
      accessScope: 'Entire platform (Cross-tenant overview & all orgs)',
      email: 'superadmin@platform.com',
      password: 'Super@123',
      company: 'Platform Global',
      avatar: '👑'
    },
    {
      label: 'Agency Admin',
      role: 'AgencyAdmin',
      accessScope: "Agency's recruiters and clients (Apex Global)",
      email: 'admin@apexgrm.com',
      password: 'Admin@123',
      company: 'Apex Global Recruitment Ltd',
      avatar: '👔'
    },
    {
      label: 'Recruiter',
      role: 'Recruiter',
      accessScope: 'Candidates and assigned jobs (Apex Global)',
      email: 'recruiter@apexgrm.com',
      password: 'Recruiter@123',
      company: 'Apex Global Recruitment Ltd',
      avatar: '🎯'
    },
    {
      label: 'Corporate HR',
      role: 'CorporateHr',
      accessScope: "Own company's job requirements (TCS)",
      email: 'corporatehr@tcs.com',
      password: 'Hr@123',
      company: 'Tata Consultancy Services',
      avatar: '💼'
    },
    {
      label: 'Client',
      role: 'Client',
      accessScope: 'Submitted candidates and feedback (TCS)',
      email: 'client@tcs.com',
      password: 'Client@123',
      company: 'Tata Consultancy Services',
      avatar: '🏢'
    },
    {
      label: 'Candidate',
      role: 'Candidate',
      accessScope: 'Own application status and documents (Rahul Verma)',
      email: 'rahul.verma@example.com',
      password: 'Candidate@123',
      company: 'Candidate Portal',
      avatar: '🎓'
    },
    {
      label: 'Tenant 2: Agency Admin',
      role: 'AgencyAdmin',
      accessScope: 'Isolated Company (Vertex Search Partners - Zero Apex data)',
      email: 'admin@vertexsearch.com',
      password: 'Vertex@123',
      company: 'Vertex Search Partners Ltd',
      avatar: '🔒'
    }
  ];

  private currentUserSubject = new BehaviorSubject<UserSession | null>(null);
  public currentUser$ = this.currentUserSubject.asObservable();

  constructor(private http: HttpClient) {
    this.loadInitialSession();
  }

  private loadInitialSession(): void {
    const saved = localStorage.getItem('crm_user_session');
    if (saved) {
      try {
        const session: UserSession = JSON.parse(saved);
        this.currentUserSubject.next(session);
        return;
      } catch (e) {
        localStorage.removeItem('crm_user_session');
      }
    }

    // Default to Recruiter (Rohit Sharma) on Day 1
    this.loginWithDemo(AuthService.DEMO_ACCOUNTS[2]).subscribe();
  }

  public get currentUser(): UserSession | null {
    return this.currentUserSubject.value;
  }

  public get token(): string | null {
    return this.currentUserSubject.value?.token ?? null;
  }

  public get currentOrganizationId(): string | null {
    return this.currentUserSubject.value?.organizationId ?? null;
  }

  public get currentRole(): UserRoleName {
    return this.currentUserSubject.value?.role ?? 'Recruiter';
  }

  public login(email: string, password: string): Observable<UserSession> {
    return this.http.post<UserSession>(`${this.apiUrl}/login`, { email, password }).pipe(
      tap(session => {
        // Map numeric role to string name if needed
        if (typeof session.role === 'number') {
          const roleMap: Record<number, UserRoleName> = {
            1: 'SuperAdmin',
            2: 'AgencyAdmin',
            3: 'Recruiter',
            4: 'CorporateHr',
            5: 'Client',
            6: 'Candidate'
          };
          session.role = roleMap[session.role as number] || 'Recruiter';
        }
        localStorage.setItem('crm_user_session', JSON.stringify(session));
        this.currentUserSubject.next(session);
      })
    );
  }

  public loginWithDemo(account: DemoAccount): Observable<UserSession> {
    return this.login(account.email, account.password);
  }

  public logout(): void {
    localStorage.removeItem('crm_user_session');
    this.currentUserSubject.next(null);
  }
}

