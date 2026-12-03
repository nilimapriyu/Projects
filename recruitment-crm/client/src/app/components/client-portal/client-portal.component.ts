import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { AuthService } from '../../services/auth.service';

interface SubmittedCandidate {
  id: string;
  candidateName: string;
  jobTitle: string;
  clientName: string;
  candidateExperience: number;
  matchScore: number;
  currentStage: number;
  status: number;
  createdAtUtc: string;
}

@Component({
  selector: 'app-client-portal',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="client-portal-container">
      <div class="panel-header">
        <div class="title-group">
          <h2>🏢 Client Portal - Submitted Candidates & Interview Feedback</h2>
          <p class="subtitle">Review pre-vetted candidate submissions, inspect match scores, and submit client interview scorecards.</p>
        </div>
        <div class="badge-group">
          <span class="badge badge-client">Company: Tata Consultancy Services</span>
          <span class="badge badge-scope">Access: Submitted Candidates & Feedback</span>
        </div>
      </div>

      <!-- Overview Cards -->
      <div class="stats-row">
        <div class="stat-box">
          <span class="val">{{ submissions.length }}</span>
          <span class="lbl">Candidates Submitted to TCS</span>
        </div>
        <div class="stat-box">
          <span class="val text-green">95%</span>
          <span class="lbl">Top Candidate Fit (Rahul Verma)</span>
        </div>
        <div class="stat-box">
          <span class="val text-blue">1 Round</span>
          <span class="lbl">Interview Scheduled</span>
        </div>
      </div>

      <!-- Submissions List -->
      <div class="content-box">
        <h3>📋 Pre-Screened Candidates Submitted by Agency</h3>
        <p class="hint">Candidates below have cleared the agency's 5-factor matching threshold (>75%) and have been submitted for your review.</p>

        <div class="candidates-grid">
          <div class="cand-card" *ngFor="let s of submissions">
            <div class="card-top">
              <div class="cand-info">
                <h4>{{ s.candidateName }}</h4>
                <span class="role-target">Target Role: {{ s.jobTitle }}</span>
              </div>
              <div class="score-badge" [class.high-score]="s.matchScore >= 90">
                <span class="score-num">{{ s.matchScore }}%</span>
                <span class="score-lbl">Match</span>
              </div>
            </div>

            <div class="cand-details">
              <div class="detail-item">
                <span class="d-lbl">Total Experience:</span>
                <span class="d-val">{{ s.candidateExperience }} Years</span>
              </div>
              <div class="detail-item">
                <span class="d-lbl">Current Stage:</span>
                <span class="d-val stage-highlight">Stage 7: Client Submission</span>
              </div>
              <div class="detail-item">
                <span class="d-lbl">Verified Must-Have Skills:</span>
                <span class="d-val">.NET Core, SQL Server, Angular, TypeScript</span>
              </div>
            </div>

            <div class="action-bar">
              <button class="btn btn-primary btn-sm" (click)="openFeedbackModal(s)">
                📝 Submit Interview Scorecard
              </button>
              <button class="btn btn-outline btn-sm" (click)="viewMaskedCv(s)">
                📄 View Masked CV
              </button>
            </div>
          </div>
        </div>
      </div>

      <!-- Feedback Scorecard Modal -->
      <div class="modal-overlay" *ngIf="activeFeedbackSub">
        <div class="modal-card">
          <div class="modal-head">
            <h3>📝 Interview Scorecard: {{ activeFeedbackSub.candidateName }}</h3>
            <button class="close-btn" (click)="activeFeedbackSub = null">✕</button>
          </div>
          <div class="modal-body">
            <p class="role-desc">Position: <strong>{{ activeFeedbackSub.jobTitle }}</strong> ({{ activeFeedbackSub.clientName }})</p>

            <div class="form-group">
              <label>Technical Competence (1 - 5):</label>
              <select [(ngModel)]="feedbackForm.technicalScore" class="form-select">
                <option [value]="5">5 - Exceptional Architecture & Hands-on depth</option>
                <option [value]="4">4 - Strong Technical Fit (Meets all requirements)</option>
                <option [value]="3">3 - Adequate (Minor knowledge gaps)</option>
                <option [value]="2">2 - Below Expectations</option>
                <option [value]="1">1 - Knocked Out</option>
              </select>
            </div>

            <div class="form-group">
              <label>Communication & Problem Solving (1 - 5):</label>
              <select [(ngModel)]="feedbackForm.communicationScore" class="form-select">
                <option [value]="5">5 - Excellent Articulation & Stakeholder Handling</option>
                <option [value]="4">4 - Clear and structured communication</option>
                <option [value]="3">3 - Average</option>
              </select>
            </div>

            <div class="form-group">
              <label>Hiring Manager Recommendation:</label>
              <select [(ngModel)]="feedbackForm.decision" class="form-select">
                <option value="Proceed">✅ Proceed to Next Round / Offer</option>
                <option value="Hold">⏸️ Hold for Batch Comparison</option>
                <option value="Reject">❌ Reject Candidate</option>
              </select>
            </div>

            <div class="form-group">
              <label>Interview Notes & Feedback Comments:</label>
              <textarea [(ngModel)]="feedbackForm.notes" rows="3" class="form-textarea" placeholder="Candidate demonstrated strong knowledge in .NET Core Clean Architecture and Angular standalone components..."></textarea>
            </div>
          </div>
          <div class="modal-footer">
            <button class="btn btn-outline" (click)="activeFeedbackSub = null">Cancel</button>
            <button class="btn btn-primary" (click)="saveFeedback()">Submit Feedback</button>
          </div>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .client-portal-container { display: flex; flex-direction: column; gap: 1.5rem; }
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
    .badge-client { background: #ec489920; color: #f472b6; border: 1px solid #ec489940; }
    .badge-scope { background: #3b82f620; color: #60a5fa; border: 1px solid #3b82f640; }

    .stats-row { display: grid; grid-template-columns: repeat(3, 1fr); gap: 1rem; }
    .stat-box {
      background: var(--bg-card);
      border: 1px solid var(--border-color);
      border-radius: 10px;
      padding: 1.25rem;
      display: flex;
      flex-direction: column;
    }
    .val { font-size: 1.6rem; font-weight: 700; color: var(--text-main); }
    .lbl { font-size: 0.8rem; color: var(--text-muted); }
    .text-green { color: #34d399; }
    .text-blue { color: #60a5fa; }

    .content-box {
      background: var(--bg-card);
      border: 1px solid var(--border-color);
      border-radius: 12px;
      padding: 1.25rem;
    }
    .content-box h3 { margin: 0 0 0.25rem; font-size: 1.15rem; color: var(--text-main); }
    .hint { font-size: 0.8rem; color: var(--text-muted); margin-bottom: 1rem; }

    .candidates-grid { display: grid; grid-template-columns: repeat(auto-fill, minmax(320px, 1fr)); gap: 1rem; }
    .cand-card {
      background: var(--bg-dark);
      border: 1px solid var(--border-color);
      border-radius: 10px;
      padding: 1.25rem;
      display: flex;
      flex-direction: column;
      gap: 0.75rem;
    }
    .card-top { display: flex; justify-content: space-between; align-items: flex-start; }
    .card-top h4 { margin: 0; font-size: 1.05rem; color: var(--text-main); }
    .role-target { font-size: 0.8rem; color: var(--text-muted); }
    .score-badge {
      text-align: center;
      background: #3b82f620;
      border: 1px solid #3b82f640;
      padding: 0.25rem 0.5rem;
      border-radius: 8px;
    }
    .high-score { background: #10b98120; border-color: #10b98140; }
    .score-num { display: block; font-weight: 700; color: #34d399; font-size: 1.1rem; }
    .score-lbl { font-size: 0.65rem; color: var(--text-muted); text-transform: uppercase; }

    .cand-details { font-size: 0.85rem; display: flex; flex-direction: column; gap: 0.35rem; }
    .detail-item { display: flex; justify-content: space-between; }
    .d-lbl { color: var(--text-muted); }
    .d-val { color: var(--text-main); font-weight: 500; }
    .stage-highlight { color: #60a5fa; font-weight: 600; }

    .action-bar { display: flex; gap: 0.5rem; margin-top: 0.5rem; }

    .modal-overlay {
      position: fixed;
      top: 0; left: 0; width: 100vw; height: 100vh;
      background: rgba(0, 0, 0, 0.7);
      display: flex;
      justify-content: center;
      align-items: center;
      z-index: 1000;
    }
    .modal-card {
      background: var(--bg-card);
      border: 1px solid var(--border-color);
      border-radius: 12px;
      width: 90%;
      max-width: 520px;
      overflow: hidden;
      display: flex;
      flex-direction: column;
    }
    .modal-head {
      display: flex; justify-content: space-between; align-items: center;
      padding: 1rem 1.25rem;
      border-bottom: 1px solid var(--border-color);
    }
    .modal-head h3 { margin: 0; font-size: 1.1rem; }
    .close-btn { background: none; border: none; color: var(--text-muted); font-size: 1.2rem; cursor: pointer; }
    .modal-body { padding: 1.25rem; display: flex; flex-direction: column; gap: 1rem; }
    .form-group { display: flex; flex-direction: column; gap: 0.35rem; }
    .form-group label { font-size: 0.8rem; font-weight: 600; color: var(--text-main); }
    .form-select, .form-textarea {
      background: var(--bg-dark);
      border: 1px solid var(--border-color);
      border-radius: 6px;
      color: var(--text-main);
      padding: 0.5rem;
      font-size: 0.85rem;
    }
    .modal-footer {
      display: flex; justify-content: flex-end; gap: 0.5rem;
      padding: 1rem 1.25rem;
      border-top: 1px solid var(--border-color);
    }
  `]
})
export class ClientPortalComponent implements OnInit {
  public submissions: SubmittedCandidate[] = [];
  public activeFeedbackSub: SubmittedCandidate | null = null;
  public feedbackForm = {
    technicalScore: 4,
    communicationScore: 5,
    decision: 'Proceed',
    notes: 'Candidate has strong proficiency in .NET Core & Angular with 5 years solid experience.'
  };

  constructor(private http: HttpClient, private authService: AuthService) {}

  ngOnInit(): void {
    this.loadSubmissions();
  }

  loadSubmissions(): void {
    this.http.get<SubmittedCandidate[]>('http://localhost:5150/api/v1/applications').subscribe({
      next: apps => {
        this.submissions = apps;
      },
      error: err => console.error(err)
    });
  }

  openFeedbackModal(sub: SubmittedCandidate): void {
    this.activeFeedbackSub = sub;
  }

  viewMaskedCv(sub: SubmittedCandidate): void {
    alert(`Masked CV Preview: Candidate [${sub.candidateName}] has 5 yrs exp in .NET Core & Angular. Direct email/phone contact information has been masked in accordance with Agency client submission rules.`);
  }

  saveFeedback(): void {
    alert(`Interview Scorecard for ${this.activeFeedbackSub?.candidateName} submitted successfully!\nTechnical: ${this.feedbackForm.technicalScore}/5\nRecommendation: ${this.feedbackForm.decision}`);
    this.activeFeedbackSub = null;
  }
}

