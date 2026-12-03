import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { AuthService } from '../../services/auth.service';

interface AgencyUser {
  id: string;
  fullName: string;
  email: string;
  role: string;
  phoneNumberE164: string;
  timeZoneId: string;
  isActive: boolean;
  organizationName: string;
}

@Component({
  selector: 'app-agency-team',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="team-container">
      <div class="panel-header">
        <div class="title-group">
          <h2>👔 Agency Admin - Recruiters & Team Management</h2>
          <p class="subtitle">Manage agency recruiters, assignment allocations, performance metrics, and client accounts.</p>
        </div>
        <div class="badge-group">
          <span class="badge badge-primary">Tenant: {{ currentOrgName }}</span>
          <span class="badge badge-info">Role: Agency Admin</span>
        </div>
      </div>

      <!-- Quick Agency Stats -->
      <div class="metrics-grid">
        <div class="stat-card">
          <span class="stat-num">{{ teamMembers.length }}</span>
          <span class="stat-lbl">Active Agency Staff</span>
        </div>
        <div class="stat-card">
          <span class="stat-num text-blue">{{ recruiterCount }}</span>
          <span class="stat-lbl">Assigned Recruiters</span>
        </div>
        <div class="stat-card">
          <span class="stat-num text-green">15% - 20%</span>
          <span class="stat-lbl">Agency Placement Fee</span>
        </div>
        <div class="stat-card">
          <span class="stat-num text-purple">90 Days</span>
          <span class="stat-lbl">Replacement Guarantee</span>
        </div>
      </div>

      <!-- Team Members Roster -->
      <div class="content-card">
        <div class="card-head">
          <h3>👥 Agency Recruiter Roster</h3>
          <span class="sub-label">Only staff belonging to your agency ({{ currentOrgName }}) are listed here.</span>
        </div>

        <div class="table-container">
          <table class="roster-table">
            <thead>
              <tr>
                <th>Recruiter Name</th>
                <th>Work Email</th>
                <th>Role</th>
                <th>Phone</th>
                <th>Timezone</th>
                <th>Status</th>
                <th>Actions</th>
              </tr>
            </thead>
            <tbody>
              <tr *ngFor="let m of teamMembers">
                <td>
                  <strong>{{ m.fullName }}</strong>
                </td>
                <td>{{ m.email }}</td>
                <td><span class="role-pill">{{ m.role }}</span></td>
                <td>{{ m.phoneNumberE164 || 'N/A' }}</td>
                <td>{{ m.timeZoneId }}</td>
                <td><span class="status-pill status-active">Active</span></td>
                <td>
                  <button class="btn btn-sm btn-outline">Assigned Jobs</button>
                </td>
              </tr>
            </tbody>
          </table>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .team-container { display: flex; flex-direction: column; gap: 1.5rem; }
    .panel-header {
      display: flex;
      justify-content: space-between;
      align-items: center;
      background: var(--bg-card);
      padding: 1.25rem 1.5rem;
      border-radius: 12px;
      border: 1px solid var(--border-color);
    }
    .panel-header h2 { margin: 0 0 0.25rem; font-size: 1.35rem; color: var(--text-main); }
    .subtitle { margin: 0; font-size: 0.85rem; color: var(--text-muted); }
    .badge-group { display: flex; gap: 0.5rem; }
    .badge { font-size: 0.75rem; padding: 0.35rem 0.75rem; border-radius: 20px; font-weight: 600; }
    .badge-primary { background: #3b82f620; color: #60a5fa; border: 1px solid #3b82f640; }
    .badge-info { background: #06b6d420; color: #22d3ee; border: 1px solid #06b6d440; }

    .metrics-grid {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
      gap: 1rem;
    }
    .stat-card {
      background: var(--bg-card);
      border: 1px solid var(--border-color);
      border-radius: 10px;
      padding: 1.25rem;
      display: flex;
      flex-direction: column;
      gap: 0.25rem;
    }
    .stat-num { font-size: 1.7rem; font-weight: 700; color: var(--text-main); }
    .stat-lbl { font-size: 0.8rem; color: var(--text-muted); }
    .text-blue { color: #60a5fa; }
    .text-green { color: #34d399; }
    .text-purple { color: #a78bfa; }

    .content-card {
      background: var(--bg-card);
      border: 1px solid var(--border-color);
      border-radius: 12px;
      padding: 1.25rem;
    }
    .card-head { margin-bottom: 1rem; }
    .card-head h3 { margin: 0 0 0.25rem; font-size: 1.1rem; color: var(--text-main); }
    .sub-label { font-size: 0.8rem; color: var(--text-muted); }

    .table-container { overflow-x: auto; }
    .roster-table { width: 100%; border-collapse: collapse; font-size: 0.85rem; }
    .roster-table th, .roster-table td {
      padding: 0.75rem 1rem;
      text-align: left;
      border-bottom: 1px solid var(--border-color);
    }
    .roster-table th {
      background: var(--bg-dark);
      color: var(--text-muted);
      font-weight: 600;
      text-transform: uppercase;
      font-size: 0.75rem;
    }
    .role-pill {
      background: #3b82f620;
      color: #60a5fa;
      padding: 0.2rem 0.5rem;
      border-radius: 4px;
      font-weight: 600;
      font-size: 0.75rem;
    }
    .status-pill {
      font-size: 0.75rem;
      padding: 0.2rem 0.5rem;
      border-radius: 12px;
      font-weight: 600;
    }
    .status-active { background: #10b98120; color: #34d399; }
  `]
})
export class AgencyTeamComponent implements OnInit {
  public teamMembers: AgencyUser[] = [];
  public currentOrgName = 'Apex Global Recruitment';
  public recruiterCount = 0;

  constructor(private http: HttpClient, private authService: AuthService) {}

  ngOnInit(): void {
    this.currentOrgName = this.authService.currentUser?.organizationName || 'Apex Global';
    this.loadTeamMembers();
  }

  loadTeamMembers(): void {
    this.http.get<AgencyUser[]>('http://localhost:5150/api/v1/users').subscribe({
      next: users => {
        this.teamMembers = users;
        this.recruiterCount = users.filter(u => u.role === 'Recruiter').length;
      },
      error: err => console.error(err)
    });
  }
}

