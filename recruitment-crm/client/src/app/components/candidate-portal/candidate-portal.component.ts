import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { AuthService } from '../../services/auth.service';

interface CandidateProfile {
  id: string;
  fullName: string;
  email: string;
  phoneE164: string;
  totalExperienceYears: number;
  currentLocationCity: string;
  currentLocationCountry: string;
  noticePeriodDays: number;
  expectedSalary: number;
  expectedCurrencyCode: string;
  skills: string[];
}

interface CandidateApplication {
  id: string;
  jobTitle: string;
  clientName: string;
  currentStage: number;
  status: number;
  matchScore: number;
  createdAtUtc: string;
}

@Component({
  selector: 'app-candidate-portal',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="candidate-portal-container">
      <div class="panel-header">
        <div class="title-group">
          <h2>🎓 Candidate Portal - My Application Status & Documents</h2>
          <p class="subtitle">Track your live recruitment progress, interview schedule, and access your verified ATS resume.</p>
        </div>
        <div class="badge-group">
          <span class="badge badge-candidate">Candidate: Rahul Verma</span>
          <span class="badge badge-scope">Access: Own Application Status & Documents</span>
        </div>
      </div>

      <!-- Application Progress Tracker Card -->
      <div class="content-card">
        <div class="card-head">
          <h3>📌 Active Job Application</h3>
          <span class="company-badge">Role: Senior .NET Core Engineer — TCS (Pune)</span>
        </div>

        <!-- 12-Stage Visual Progress Bar -->
        <div class="stage-tracker">
          <div class="tracker-step step-done">
            <span class="step-num">✓</span>
            <span class="step-lbl">1. Applied</span>
          </div>
          <div class="tracker-step step-done">
            <span class="step-num">✓</span>
            <span class="step-lbl">5. Parsed & Verified</span>
          </div>
          <div class="tracker-step step-done">
            <span class="step-num">✓</span>
            <span class="step-lbl">6. Shortlisted (95% Fit)</span>
          </div>
          <div class="tracker-step step-active">
            <span class="step-num">7</span>
            <span class="step-lbl">7. Submitted to Client</span>
          </div>
          <div class="tracker-step">
            <span class="step-num">8</span>
            <span class="step-lbl">8. Client Interview</span>
          </div>
          <div class="tracker-step">
            <span class="step-num">9</span>
            <span class="step-lbl">9. Offer</span>
          </div>
        </div>

        <div class="status-summary-box">
          <div class="summary-item">
            <span class="lbl">Current Status:</span>
            <span class="val text-blue">Submitted to Tata Consultancy Services (TCS)</span>
          </div>
          <div class="summary-item">
            <span class="lbl">ATS Compatibility Fit:</span>
            <span class="val text-green">95% Match (4/4 Must-Have Skills Verified)</span>
          </div>
          <div class="summary-item">
            <span class="lbl">Upcoming Round:</span>
            <span class="val">Technical Architecture & .NET Core Assessment</span>
          </div>
        </div>
      </div>

      <!-- My Profile & Verified Documents -->
      <div class="two-col-grid">
        <div class="content-card">
          <h3>👤 My Profile Information</h3>
          <div class="info-list">
            <div class="info-row">
              <span class="i-lbl">Full Name:</span>
              <span class="i-val">Rahul Verma</span>
            </div>
            <div class="info-row">
              <span class="i-lbl">Email:</span>
              <span class="i-val">rahul.verma&#64;example.com</span>
            </div>
            <div class="info-row">
              <span class="i-lbl">Phone:</span>
              <span class="i-val">+91 9811002233</span>
            </div>
            <div class="info-row">
              <span class="i-lbl">Experience:</span>
              <span class="i-val">5.0 Years</span>
            </div>
            <div class="info-row">
              <span class="i-lbl">Notice Period:</span>
              <span class="i-val">60 Days (Negotiable)</span>
            </div>
            <div class="info-row">
              <span class="i-lbl">Skills:</span>
              <span class="i-val">.NET Core, SQL Server, Angular, TypeScript</span>
            </div>
          </div>
        </div>

        <div class="content-card">
          <h3>📄 My Verified Documents</h3>
          <p class="doc-desc">Download your ATS-friendly optimized resume tailored for enterprise technical screening.</p>

          <div class="doc-item">
            <div class="doc-icon">📑</div>
            <div class="doc-info">
              <strong>Rahul_Verma_ATS_Resume.pdf</strong>
              <span class="doc-meta">Generated via AI Resume Optimizer • 98% Compatibility</span>
            </div>
            <button class="btn btn-primary btn-sm" (click)="downloadAtsResume()">
              ⬇️ Download ATS Resume
            </button>
          </div>

          <div class="privacy-note">
            🔒 <strong>Data Privacy Guarantee:</strong> Under GDPR & India DPDP regulations, your profile is strictly isolated. Other candidates cannot view your data.
          </div>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .candidate-portal-container { display: flex; flex-direction: column; gap: 1.5rem; }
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
    .badge-candidate { background: #06b6d420; color: #22d3ee; border: 1px solid #06b6d440; }
    .badge-scope { background: #10b98120; color: #34d399; border: 1px solid #10b98140; }

    .content-card {
      background: var(--bg-card);
      border: 1px solid var(--border-color);
      border-radius: 12px;
      padding: 1.25rem;
    }
    .card-head {
      display: flex;
      justify-content: space-between;
      align-items: center;
      margin-bottom: 1.5rem;
    }
    .card-head h3 { margin: 0; font-size: 1.15rem; color: var(--text-main); }
    .company-badge {
      background: #3b82f620;
      color: #60a5fa;
      padding: 0.3rem 0.75rem;
      border-radius: 6px;
      font-weight: 600;
      font-size: 0.85rem;
    }

    .stage-tracker {
      display: flex;
      justify-content: space-between;
      position: relative;
      margin-bottom: 1.5rem;
      padding: 0 1rem;
    }
    .stage-tracker::before {
      content: '';
      position: absolute;
      top: 15px; left: 2rem; right: 2rem;
      height: 3px;
      background: var(--border-color);
      z-index: 1;
    }
    .tracker-step {
      position: relative;
      z-index: 2;
      display: flex;
      flex-direction: column;
      align-items: center;
      gap: 0.5rem;
    }
    .step-num {
      width: 32px; height: 32px;
      border-radius: 50%;
      background: var(--bg-dark);
      border: 2px solid var(--border-color);
      display: flex; justify-content: center; align-items: center;
      font-weight: 700;
      font-size: 0.85rem;
      color: var(--text-muted);
    }
    .step-lbl { font-size: 0.75rem; color: var(--text-muted); font-weight: 500; }
    
    .step-done .step-num { background: #10b981; border-color: #10b981; color: white; }
    .step-done .step-lbl { color: #34d399; font-weight: 600; }
    
    .step-active .step-num {
      background: #3b82f6;
      border-color: #60a5fa;
      color: white;
      box-shadow: 0 0 10px rgba(59, 130, 246, 0.5);
    }
    .step-active .step-lbl { color: #60a5fa; font-weight: 700; }

    .status-summary-box {
      background: var(--bg-dark);
      border: 1px solid var(--border-color);
      border-radius: 8px;
      padding: 1rem 1.25rem;
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(220px, 1fr));
      gap: 1rem;
    }
    .summary-item { display: flex; flex-direction: column; gap: 0.25rem; }
    .summary-item .lbl { font-size: 0.75rem; color: var(--text-muted); }
    .summary-item .val { font-size: 0.95rem; font-weight: 600; color: var(--text-main); }
    .text-blue { color: #60a5fa; }
    .text-green { color: #34d399; }

    .two-col-grid { display: grid; grid-template-columns: 1fr 1fr; gap: 1.5rem; }
    @media (max-width: 800px) { .two-col-grid { grid-template-columns: 1fr; } }

    .info-list { display: flex; flex-direction: column; gap: 0.6rem; margin-top: 1rem; }
    .info-row { display: flex; justify-content: space-between; font-size: 0.85rem; border-bottom: 1px solid var(--border-color); padding-bottom: 0.4rem; }
    .i-lbl { color: var(--text-muted); }
    .i-val { font-weight: 600; color: var(--text-main); }

    .doc-desc { font-size: 0.85rem; color: var(--text-muted); margin: 0.5rem 0 1rem; }
    .doc-item {
      display: flex;
      align-items: center;
      gap: 1rem;
      background: var(--bg-dark);
      border: 1px solid var(--border-color);
      padding: 1rem;
      border-radius: 8px;
    }
    .doc-icon { font-size: 2rem; }
    .doc-info { display: flex; flex-direction: column; gap: 0.2rem; flex: 1; }
    .doc-info strong { font-size: 0.9rem; color: var(--text-main); }
    .doc-meta { font-size: 0.75rem; color: #34d399; }

    .privacy-note {
      margin-top: 1rem;
      padding: 0.75rem 1rem;
      background: #10b98110;
      border: 1px solid #10b98130;
      border-radius: 8px;
      font-size: 0.8rem;
      color: #34d399;
    }
  `]
})
export class CandidatePortalComponent implements OnInit {
  constructor(private http: HttpClient, private authService: AuthService) {}

  ngOnInit(): void {}

  downloadAtsResume(): void {
    const candidateName = 'Rahul_Verma';
    const content = `RAHUL VERMA
Pune, India | +91 9811002233 | rahul.verma@example.com
LinkedIn: linkedin.com/in/rahulverma-dotnet | GitHub: github.com/rahulverma

PROFESSIONAL SUMMARY
Results-driven Senior .NET Core Engineer with 5+ years of experience architecting enterprise cloud-native applications. Proficient in ASP.NET Core, SQL Server, Angular, and TypeScript.

TECHNICAL SKILLS
- Backend: C#, ASP.NET Core 9.0, Entity Framework Core, RESTful Web APIs, Microservices
- Frontend: Angular 17/18, TypeScript, RxJS, SCSS
- Database: Microsoft SQL Server, PostgreSQL, Redis, Performance Tuning
- DevOps & Cloud: Azure, Docker, CI/CD, Git

WORK EXPERIENCE
Tata Consultancy Services (TCS) Partner Deployment - Senior .NET Developer (2021 - Present)
- Designed and built high-throughput microservices using .NET Core and SQL Server handling 2M+ daily requests.
- Integrated modular Angular standalone components with real-time reactive streams.

EDUCATION
Bachelor of Engineering in Computer Science (2019)`;

    const blob = new Blob([content], { type: 'text/plain' });
    const url = window.URL.createObjectURL(blob);
    const a = document.createElement('a');
    a.href = url;
    a.download = `${candidateName}_ATS_Optimized_Resume.txt`;
    a.click();
    window.URL.revokeObjectURL(url);
  }
}

