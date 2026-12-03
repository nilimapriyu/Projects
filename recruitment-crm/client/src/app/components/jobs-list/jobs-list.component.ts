import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { CrmService } from '../../services/crm.service';
import { JobDto } from '../../models/crm.models';

@Component({
  selector: 'app-jobs-list',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="jobs-container">
      <div class="section-header">
        <div>
          <h2>Active Job Requirements & Openings</h2>
          <p class="subtitle">Multi-country openings tracking, Min/Max experience range, and normalized compensation</p>
        </div>
      </div>

      <div class="jobs-grid">
        <div class="job-card card" *ngFor="let job of jobs">
          <div class="job-card-header">
            <div>
              <span class="client-tag">{{ job.clientName }}</span>
              <h3 class="job-title">{{ job.title }}</h3>
            </div>
            <div style="display: flex; flex-direction: column; align-items: flex-end; gap: 4px;">
              <span class="badge" [ngClass]="job.filledCount >= job.openingsCount ? 'badge-danger' : 'badge-success'">
                {{ job.openingsCount }} Total • {{ job.filledCount }} Filled • {{ job.remainingOpenings }} Left
              </span>
              <span *ngIf="job.filledCount >= job.openingsCount" class="badge badge-danger">
                Auto-Closed
              </span>
            </div>
          </div>

          <div *ngIf="job.requiresRequirementReview" class="review-alert-banner">
            ⚠️ <strong>Job Requirement Review Triggered</strong>: 3+ candidate rejections reached ({{ job.rejectionCount }} total). Review criteria with Hiring Manager.
          </div>

          <p class="job-desc">{{ job.description }}</p>

          <div class="meta-grid">
            <div class="meta-item">
              <span class="label">Experience Range:</span>
              <span class="val">{{ job.minExperienceYears }} – {{ job.maxExperienceYears }} Years</span>
            </div>
            <div class="meta-item">
              <span class="label">Location:</span>
              <span class="val">{{ job.locationCity }}, {{ job.locationCountry }}</span>
            </div>
            <div class="meta-item">
              <span class="label">Target Notice:</span>
              <span class="val">≤ {{ job.targetNoticePeriodDays }} Days</span>
            </div>
            <div class="meta-item">
              <span class="label">Original Budget:</span>
              <span class="val">{{ job.currencyCode }} {{ job.minBudget | number }} - {{ job.maxBudget | number }}</span>
            </div>
            <div class="meta-item">
              <span class="label">Base Normalized:</span>
              <span class="val">USD {{ job.minBudgetNormalized | number }} - {{ job.maxBudgetNormalized | number }}</span>
            </div>
            <div class="meta-item">
              <span class="label">Active Candidates:</span>
              <span class="val">{{ job.totalApplicationsCount }} in Pipeline</span>
            </div>
          </div>

          <div class="skills-block">
            <span class="label">Normalized Required Skills:</span>
            <div class="skill-tags">
              <span
                class="tag"
                *ngFor="let s of job.skills"
                [class.tag-must]="s.isMustHave"
                [class.tag-nice]="!s.isMustHave">
                {{ s.skillName }} ({{ s.minYearsRequired }}y+)
                <small *ngIf="s.isMustHave">[Must-Have]</small>
                <small *ngIf="!s.isMustHave">[Bonus]</small>
              </span>
            </div>
          </div>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .jobs-container {
      display: flex;
      flex-direction: column;
      gap: 1.5rem;
    }

    .section-header h2 {
      font-size: 1.5rem;
      font-weight: 700;
      color: var(--text-primary);
    }
    .subtitle { color: var(--text-secondary); font-size: 0.875rem; }

    .jobs-grid {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(380px, 1fr));
      gap: 1.5rem;
    }

    .job-card {
      display: flex;
      flex-direction: column;
      gap: 1rem;
      border: 1px solid var(--border-color);
      border-radius: 8px;
      padding: 1.25rem;
      background: var(--bg-card);
    }

    .review-alert-banner {
      background: rgba(239, 68, 68, 0.15);
      border: 1px solid #ef4444;
      color: #f87171;
      padding: 8px 12px;
      border-radius: 6px;
      font-size: 0.8rem;
      line-height: 1.4;
    }

    .job-card-header {
      display: flex;
      justify-content: space-between;
      align-items: flex-start;

      .client-tag {
        font-size: 0.75rem;
        font-weight: 700;
        color: var(--primary);
        text-transform: uppercase;
        letter-spacing: 0.05em;
      }
      .job-title {
        font-size: 1.15rem;
        font-weight: 700;
        color: var(--text-primary);
        margin-top: 0.15rem;
      }
    }

    .job-desc {
      font-size: 0.825rem;
      color: var(--text-secondary);
      line-height: 1.45;
    }

    .meta-grid {
      display: grid;
      grid-template-columns: 1fr 1fr;
      gap: 0.65rem;
      font-size: 0.8rem;
      background: var(--bg-surface);
      padding: 0.75rem;
      border-radius: var(--radius-sm);

      .meta-item {
        display: flex;
        flex-direction: column;
        .label { color: var(--text-muted); font-size: 0.7rem; }
        .val { font-weight: 600; color: var(--text-primary); }
      }
    }

    .skills-block {
      display: flex;
      flex-direction: column;
      gap: 0.4rem;
      .label { color: var(--text-muted); font-size: 0.75rem; }

      .skill-tags {
        display: flex;
        gap: 0.4rem;
        flex-wrap: wrap;

        .tag {
          padding: 0.2rem 0.6rem;
          border-radius: var(--radius-sm);
          font-size: 0.75rem;
          font-weight: 600;

          &.tag-must {
            background: var(--primary-light);
            color: var(--primary);
            border: 1px solid rgba(59, 130, 246, 0.3);
          }
          &.tag-nice {
            background: var(--bg-surface);
            color: var(--text-secondary);
            border: 1px dashed var(--border-color);
          }

          small { opacity: 0.8; margin-left: 0.2rem; font-weight: normal; }
        }
      }
    }
  `]
})
export class JobsListComponent implements OnInit {
  public jobs: JobDto[] = [];

  constructor(private crmService: CrmService) {}

  ngOnInit(): void {
    this.crmService.getJobs().subscribe(jobs => {
      this.jobs = jobs;
    });
  }
}

