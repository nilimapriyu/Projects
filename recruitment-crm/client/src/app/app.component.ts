import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { CrmService } from './services/crm.service';
import { AuthService, DemoAccount, UserSession } from './services/auth.service';
import { DashboardSummaryDto } from './models/crm.models';
import { KanbanPipelineComponent } from './components/kanban-pipeline/kanban-pipeline.component';
import { CandidateMatchingComponent } from './components/candidate-matching/candidate-matching.component';
import { ResumeParserComponent } from './components/resume-parser/resume-parser.component';
import { CopilotChatComponent } from './components/copilot-chat/copilot-chat.component';
import { JobsListComponent } from './components/jobs-list/jobs-list.component';
import { ClientsListComponent } from './components/clients-list/clients-list.component';
import { SuperadminOverviewComponent } from './components/superadmin-overview/superadmin-overview.component';
import { AgencyTeamComponent } from './components/agency-team/agency-team.component';
import { ClientPortalComponent } from './components/client-portal/client-portal.component';
import { CandidatePortalComponent } from './components/candidate-portal/candidate-portal.component';
import { InteractiveDashboardComponent } from './components/interactive-dashboard/interactive-dashboard.component';
import { FloatingCopilotComponent } from './components/floating-copilot/floating-copilot.component';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [
    CommonModule,
    InteractiveDashboardComponent,
    KanbanPipelineComponent,
    CandidateMatchingComponent,
    ResumeParserComponent,
    CopilotChatComponent,
    JobsListComponent,
    ClientsListComponent,
    SuperadminOverviewComponent,
    AgencyTeamComponent,
    ClientPortalComponent,
    CandidatePortalComponent,
    FloatingCopilotComponent
  ],
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.scss']
})
export class AppComponent implements OnInit {
  public activeTab: string = 'dashboard';
  public isDarkMode: boolean = true;
  public summary: DashboardSummaryDto | null = null;
  public currentUser: UserSession | null = null;
  public showRoleModal: boolean = false;
  public demoAccounts = AuthService.DEMO_ACCOUNTS;

  constructor(
    public crmService: CrmService,
    public authService: AuthService
  ) {}

  ngOnInit(): void {
    this.crmService.isDarkMode$.subscribe(isDark => {
      this.isDarkMode = isDark;
      if (isDark) {
        document.body.classList.add('dark-theme');
      } else {
        document.body.classList.remove('dark-theme');
      }
    });

    this.authService.currentUser$.subscribe(user => {
      this.currentUser = user;
      if (user) {
        this.setDefaultTabForRole(user.role);
        this.refreshSummary();
      }
    });
  }

  public refreshSummary(): void {
    this.crmService.getDashboardSummary().subscribe(s => {
      this.summary = s;
    });
  }

  public setDefaultTabForRole(role: string): void {
    switch (role) {
      case 'SuperAdmin':
        this.activeTab = 'superadmin';
        break;
      case 'AgencyAdmin':
        this.activeTab = 'agency-team';
        break;
      case 'CorporateHr':
        this.activeTab = 'jobs';
        break;
      case 'Client':
        this.activeTab = 'client-portal';
        break;
      case 'Candidate':
        this.activeTab = 'candidate-portal';
        break;
      case 'Recruiter':
      default:
        this.activeTab = 'kanban';
        break;
    }
  }

  public setTab(tab: string): void {
    this.activeTab = tab;
  }

  public toggleTheme(): void {
    this.crmService.toggleTheme();
  }

  public switchRole(account: DemoAccount): void {
    this.authService.loginWithDemo(account).subscribe({
      next: () => {
        this.showRoleModal = false;
        this.refreshSummary();
      },
      error: err => {
        alert('Login failed: ' + (err.error?.message || err.message));
      }
    });
  }

  public getRoleBadgeClass(role?: string): string {
    switch (role) {
      case 'SuperAdmin': return 'badge-superadmin';
      case 'AgencyAdmin': return 'badge-agencyadmin';
      case 'Recruiter': return 'badge-recruiter';
      case 'CorporateHr': return 'badge-corporatehr';
      case 'Client': return 'badge-client';
      case 'Candidate': return 'badge-candidate';
      default: return 'badge-default';
    }
  }

  public getRoleAccessScope(role?: string): string {
    switch (role) {
      case 'SuperAdmin': return 'Entire platform';
      case 'AgencyAdmin': return "Agency's recruiters and clients";
      case 'Recruiter': return 'Candidates and assigned jobs';
      case 'CorporateHr': return "Own company's job requirements";
      case 'Client': return 'Submitted candidates and feedback';
      case 'Candidate': return 'Own application status and documents';
      default: return '';
    }
  }
}
