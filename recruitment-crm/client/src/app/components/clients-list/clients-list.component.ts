import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { CrmService } from '../../services/crm.service';
import { ClientDto, JobDto } from '../../models/crm.models';

@Component({
  selector: 'app-clients-list',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="clients-container">
      <div class="section-header">
        <div>
          <h2>Global Clients & Account Management</h2>
          <p class="subtitle">Multi-country client accounts, commercial contract terms (Fee %, Guarantee, Terms), and client-wise requirements</p>
        </div>
        <button class="btn btn-primary" (click)="toggleAddClientModal()">
          + Onboard New Global Client
        </button>
      </div>

      <!-- Country Filter Strip -->
      <div class="filter-strip">
        <span class="filter-label">Filter by Region / Country:</span>
        <button
          class="country-pill"
          [class.active]="selectedCountryFilter === 'ALL'"
          (click)="setCountryFilter('ALL')">
          🌍 All Regions ({{ clients.length }})
        </button>
        <button
          class="country-pill"
          [class.active]="selectedCountryFilter === 'IN'"
          (click)="setCountryFilter('IN')">
          🇮🇳 India ({{ getCountryCount('IN') }})
        </button>
        <button
          class="country-pill"
          [class.active]="selectedCountryFilter === 'US'"
          (click)="setCountryFilter('US')">
          🇺🇸 United States ({{ getCountryCount('US') }})
        </button>
        <button
          class="country-pill"
          [class.active]="selectedCountryFilter === 'GB'"
          (click)="setCountryFilter('GB')">
          🇬🇧 United Kingdom ({{ getCountryCount('GB') }})
        </button>
        <button
          class="country-pill"
          [class.active]="selectedCountryFilter === 'AE'"
          (click)="setCountryFilter('AE')">
          🇦🇪 UAE / Middle East ({{ getCountryCount('AE') }})
        </button>
      </div>

      <div class="clients-layout">
        <!-- Clients List Grid -->
        <div class="clients-grid">
          <div
            class="client-card card"
            *ngFor="let client of filteredClients"
            [class.selected-client]="selectedClient?.id === client.id"
            (click)="selectClient(client)">
            
            <div class="client-top">
              <div class="client-brand">
                <span class="flag-icon">{{ getCountryFlag(client.countryCode) }}</span>
                <div>
                  <h3 class="client-name">{{ client.name }}</h3>
                  <span class="industry-tag">{{ client.industry }} • {{ client.city }}, {{ client.countryCode }}</span>
                </div>
              </div>
              <span class="badge badge-primary">{{ client.activeJobsCount }} Roles Active</span>
            </div>

            <!-- Commercial Contract Terms from PDF Specification -->
            <div class="terms-grid">
              <div class="term-item">
                <span class="t-label">Agency Fee:</span>
                <span class="t-val">{{ client.defaultFeePercentage }}% of CTC</span>
              </div>
              <div class="term-item">
                <span class="t-label">Payment Terms:</span>
                <span class="t-val">Net {{ client.defaultPaymentTermsDays }} Days</span>
              </div>
              <div class="term-item">
                <span class="t-label">Replacement Guarantee:</span>
                <span class="t-val text-green">{{ client.replacementGuaranteeDays }} Days</span>
              </div>
            </div>

            <div class="client-actions">
              <button class="btn btn-outline btn-xs" (click)="selectClient(client); $event.stopPropagation()">
                View {{ client.name }} Requirements →
              </button>
            </div>
          </div>
        </div>

        <!-- Selected Client's Requirements Panel -->
        <div class="client-jobs-panel card" *ngIf="selectedClient">
          <div class="panel-header">
            <div>
              <h3>{{ selectedClient.name }} Requirements</h3>
              <p class="panel-sub">Showing all active job openings for this client account</p>
            </div>
            <span class="badge badge-success">{{ clientJobs.length }} Active Jobs</span>
          </div>

          <div class="jobs-list" *ngIf="clientJobs.length > 0">
            <div class="job-mini-row" *ngFor="let job of clientJobs">
              <div class="row-main">
                <span class="job-title">{{ job.title }}</span>
                <span class="job-meta">
                  {{ job.department }} • {{ job.locationCity }} ({{ job.locationCountry }}) • Exp: {{ job.minExperienceYears }}–{{ job.maxExperienceYears }} yrs
                </span>
                <div class="skills-chips">
                  <span class="skill-pill" *ngFor="let s of job.skills">
                    {{ s.skillName }} ({{ s.minYearsRequired }}y+)
                  </span>
                </div>
              </div>
              <div class="row-right">
                <span class="budget-badge">{{ job.currencyCode }} {{ job.minBudget | number }} - {{ job.maxBudget | number }}</span>
                <span class="openings-text">{{ job.filledCount }} of {{ job.openingsCount }} Filled</span>
              </div>
            </div>
          </div>

          <div class="empty-jobs" *ngIf="clientJobs.length === 0">
            <p>No active job requirements posted yet for {{ selectedClient.name }}.</p>
          </div>
        </div>
      </div>

      <!-- Add New Global Client Modal -->
      <div class="modal-backdrop" *ngIf="showAddClientModal" (click)="toggleAddClientModal()">
        <div class="modal-card card" (click)="$event.stopPropagation()">
          <div class="modal-header">
            <h3>Onboard New Global Client</h3>
            <button class="close-btn" (click)="toggleAddClientModal()">✕</button>
          </div>

          <form (ngSubmit)="submitNewClient()" class="modal-form">
            <div class="form-group">
              <label>Client / Enterprise Name *</label>
              <input type="text" [(ngModel)]="newClient.name" name="name" placeholder="e.g. Siemens Healthcare, Standard Chartered" required />
            </div>

            <div class="form-row">
              <div class="form-group">
                <label>Client Code *</label>
                <input type="text" [(ngModel)]="newClient.code" name="code" placeholder="e.g. SIEMENS" required />
              </div>
              <div class="form-group">
                <label>Industry</label>
                <input type="text" [(ngModel)]="newClient.industry" name="industry" placeholder="e.g. Healthcare Tech, Fintech" />
              </div>
            </div>

            <div class="form-row">
              <div class="form-group">
                <label>Country *</label>
                <select [(ngModel)]="newClient.countryCode" name="countryCode" required>
                  <option value="IN">🇮🇳 India (INR)</option>
                  <option value="US">🇺🇸 United States (USD)</option>
                  <option value="GB">🇬🇧 United Kingdom (GBP)</option>
                  <option value="AE">🇦🇪 United Arab Emirates (AED)</option>
                  <option value="DE">🇩🇪 Germany / EU (EUR)</option>
                  <option value="SG">🇸🇬 Singapore (SGD)</option>
                </select>
              </div>
              <div class="form-group">
                <label>City</label>
                <input type="text" [(ngModel)]="newClient.city" name="city" placeholder="e.g. Munich, Singapore, Austin" />
              </div>
            </div>

            <div class="form-row">
              <div class="form-group">
                <label>Agency Fee % (Commercials)</label>
                <input type="number" [(ngModel)]="newClient.defaultFeePercentage" name="fee" min="5" max="35" />
              </div>
              <div class="form-group">
                <label>Replacement Guarantee (Days)</label>
                <input type="number" [(ngModel)]="newClient.replacementGuaranteeDays" name="guarantee" value="90" />
              </div>
            </div>

            <div class="modal-actions">
              <button type="button" class="btn btn-secondary" (click)="toggleAddClientModal()">Cancel</button>
              <button type="submit" class="btn btn-primary">Onboard Client & Register Contract →</button>
            </div>
          </form>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .clients-container {
      display: flex;
      flex-direction: column;
      gap: 1.5rem;
    }

    .section-header {
      display: flex;
      justify-content: space-between;
      align-items: center;
      flex-wrap: wrap;
      gap: 1rem;

      h2 { font-size: 1.5rem; font-weight: 700; color: var(--text-primary); }
      .subtitle { color: var(--text-secondary); font-size: 0.875rem; }
    }

    .filter-strip {
      display: flex;
      align-items: center;
      gap: 0.5rem;
      flex-wrap: wrap;
      padding: 0.5rem 0;

      .filter-label {
        font-size: 0.8rem;
        font-weight: 600;
        color: var(--text-muted);
        margin-right: 0.25rem;
      }

      .country-pill {
        background: var(--bg-surface);
        border: 1px solid var(--border-color);
        padding: 0.35rem 0.85rem;
        border-radius: var(--radius-full);
        font-size: 0.775rem;
        font-weight: 600;
        color: var(--text-secondary);
        transition: var(--transition);

        &:hover {
          border-color: var(--primary);
          color: var(--primary);
        }

        &.active {
          background: var(--primary-light);
          color: var(--primary);
          border-color: var(--primary);
        }
      }
    }

    .clients-layout {
      display: grid;
      grid-template-columns: 1.2fr 1fr;
      gap: 1.5rem;
      align-items: start;

      @media (max-width: 1024px) {
        grid-template-columns: 1fr;
      }
    }

    .clients-grid {
      display: flex;
      flex-direction: column;
      gap: 1rem;
    }

    .client-card {
      display: flex;
      flex-direction: column;
      gap: 0.85rem;
      cursor: pointer;
      transition: var(--transition);

      &:hover {
        transform: translateY(-2px);
        border-color: var(--primary);
      }

      &.selected-client {
        border-color: var(--primary);
        box-shadow: 0 0 0 2px rgba(59, 130, 246, 0.3);
      }
    }

    .client-top {
      display: flex;
      justify-content: space-between;
      align-items: flex-start;

      .client-brand {
        display: flex;
        gap: 0.75rem;
        align-items: center;

        .flag-icon { font-size: 1.75rem; }
        .client-name { font-size: 1.05rem; font-weight: 700; color: var(--text-primary); }
        .industry-tag { font-size: 0.75rem; color: var(--text-muted); }
      }
    }

    .terms-grid {
      display: grid;
      grid-template-columns: repeat(3, 1fr);
      gap: 0.5rem;
      background: var(--bg-surface);
      padding: 0.65rem 0.85rem;
      border-radius: var(--radius-sm);
      border: 1px solid var(--border-color);

      .term-item {
        display: flex;
        flex-direction: column;
        .t-label { color: var(--text-muted); font-size: 0.675rem; text-transform: uppercase; font-weight: 600; }
        .t-val { font-size: 0.825rem; font-weight: 600; color: var(--text-primary); margin-top: 0.15rem; }
      }
    }

    .client-actions {
      display: flex;
      justify-content: flex-end;
    }

    .client-jobs-panel {
      display: flex;
      flex-direction: column;
      gap: 1rem;
      position: sticky;
      top: 1rem;

      .panel-header {
        display: flex;
        justify-content: space-between;
        align-items: flex-start;
        padding-bottom: 0.75rem;
        border-bottom: 1px solid var(--border-color);

        h3 { font-size: 1.1rem; font-weight: 700; color: var(--text-primary); }
        .panel-sub { font-size: 0.75rem; color: var(--text-muted); }
      }
    }

    .jobs-list {
      display: flex;
      flex-direction: column;
      gap: 0.75rem;
    }

    .job-mini-row {
      display: flex;
      justify-content: space-between;
      align-items: center;
      background: var(--bg-surface);
      border: 1px solid var(--border-color);
      border-radius: var(--radius-sm);
      padding: 0.75rem 1rem;
      gap: 0.75rem;

      .row-main {
        display: flex;
        flex-direction: column;
        gap: 0.25rem;

        .job-title { font-weight: 700; font-size: 0.9rem; color: var(--text-primary); }
        .job-meta { font-size: 0.75rem; color: var(--text-muted); }

        .skills-chips {
          display: flex;
          gap: 0.35rem;
          flex-wrap: wrap;
          margin-top: 0.25rem;

          .skill-pill {
            background: var(--primary-light);
            color: var(--primary);
            padding: 0.15rem 0.45rem;
            border-radius: var(--radius-sm);
            font-size: 0.7rem;
            font-weight: 600;
          }
        }
      }

      .row-right {
        display: flex;
        flex-direction: column;
        align-items: flex-end;
        gap: 0.25rem;

        .budget-badge {
          background: rgba(16, 185, 129, 0.1);
          color: var(--success);
          font-size: 0.75rem;
          font-weight: 700;
          padding: 0.2rem 0.5rem;
          border-radius: var(--radius-sm);
        }
        .openings-text { font-size: 0.7rem; color: var(--text-muted); font-weight: 500; }
      }
    }

    .empty-jobs {
      padding: 2.5rem 1rem;
      text-align: center;
      color: var(--text-muted);
      font-size: 0.85rem;
      border: 1px dashed var(--border-color);
      border-radius: var(--radius-sm);
    }

    /* Modal Backdrop */
    .modal-backdrop {
      position: fixed;
      top: 0;
      left: 0;
      right: 0;
      bottom: 0;
      background: rgba(0, 0, 0, 0.6);
      backdrop-filter: blur(4px);
      display: flex;
      align-items: center;
      justify-content: center;
      z-index: 1000;
    }

    .modal-card {
      width: 100%;
      max-width: 520px;
      display: flex;
      flex-direction: column;
      gap: 1.25rem;

      .modal-header {
        display: flex;
        justify-content: space-between;
        align-items: center;
        border-bottom: 1px solid var(--border-color);
        padding-bottom: 0.75rem;

        h3 { font-size: 1.15rem; font-weight: 700; color: var(--text-primary); }
        .close-btn { background: transparent; font-size: 1.2rem; color: var(--text-muted); }
      }
    }

    .modal-form {
      display: flex;
      flex-direction: column;
      gap: 1rem;

      .form-row {
        display: grid;
        grid-template-columns: 1fr 1fr;
        gap: 0.75rem;
      }

      .form-group {
        display: flex;
        flex-direction: column;
        gap: 0.35rem;

        label { font-size: 0.775rem; font-weight: 600; color: var(--text-secondary); }
      }

      .modal-actions {
        display: flex;
        justify-content: flex-end;
        gap: 0.75rem;
        margin-top: 0.5rem;
      }
    }
  `]
})
export class ClientsListComponent implements OnInit {
  public clients: ClientDto[] = [];
  public allJobs: JobDto[] = [];
  public selectedClient: ClientDto | null = null;
  public selectedCountryFilter: string = 'ALL';
  public showAddClientModal: boolean = false;

  public newClient = {
    name: '',
    code: '',
    industry: 'Information Technology',
    countryCode: 'US',
    city: 'New York',
    billingAddress: 'Enterprise Tower',
    defaultFeePercentage: 15.0,
    defaultPaymentTermsDays: 30,
    replacementGuaranteeDays: 90
  };

  constructor(private crmService: CrmService) {}

  ngOnInit(): void {
    this.loadClients();
    this.crmService.getJobs().subscribe(jobs => {
      this.allJobs = jobs;
    });
  }

  public loadClients(): void {
    this.crmService.getClients().subscribe(clients => {
      this.clients = clients;
      if (clients.length > 0 && !this.selectedClient) {
        this.selectedClient = clients[0];
      }
    });
  }

  public get filteredClients(): ClientDto[] {
    if (this.selectedCountryFilter === 'ALL') {
      return this.clients;
    }
    return this.clients.filter(c => c.countryCode === this.selectedCountryFilter);
  }

  public get clientJobs(): JobDto[] {
    if (!this.selectedClient) return [];
    return this.allJobs.filter(j => j.clientId === this.selectedClient?.id);
  }

  public selectClient(client: ClientDto): void {
    this.selectedClient = client;
  }

  public setCountryFilter(country: string): void {
    this.selectedCountryFilter = country;
  }

  public getCountryCount(country: string): number {
    return this.clients.filter(c => c.countryCode === country).length;
  }

  public getCountryFlag(countryCode: string): string {
    const flags: { [key: string]: string } = {
      'IN': '🇮🇳',
      'US': '🇺🇸',
      'GB': '🇬🇧',
      'AE': '🇦🇪',
      'DE': '🇩🇪',
      'SG': '🇸🇬'
    };
    return flags[countryCode] || '🌐';
  }

  public toggleAddClientModal(): void {
    this.showAddClientModal = !this.showAddClientModal;
  }

  public submitNewClient(): void {
    if (!this.newClient.name || !this.newClient.code) return;

    // Direct HTTP POST to backend /api/v1/clients
    fetch('http://localhost:5150/api/v1/clients', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(this.newClient)
    })
      .then(res => res.json())
      .then((created: ClientDto) => {
        this.clients.unshift(created);
        this.selectedClient = created;
        this.showAddClientModal = false;
        alert(`Global Client "${created.name}" successfully onboarded with ${this.newClient.countryCode} country entity!`);
      })
      .catch(err => alert('Failed to onboard client: ' + err.message));
  }
}

