import { Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Subscription, interval } from 'rxjs';
import { CrmService } from '../../services/crm.service';
import { AuthService, UserSession } from '../../services/auth.service';
import { ActivityDto, JobDto } from '../../models/crm.models';

interface ActivitySlice {
  label: string;
  count: number;
  percentage: number;
  color: string;
  icon: string;
  strokeDash: string;
  strokeOffset: number;
}

interface PieSlice {
  label: string;
  count: number;
  percentage: number;
  color: string;
  pathD: string;
}

interface ColumnBar {
  label: string;
  actor: string;
  count: number;
  heightPercent: number;
  color: string;
}

@Component({
  selector: 'app-interactive-dashboard',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="dash-wrapper">
      <!-- Top Control Bar -->
      <div class="dash-top-bar">
        <div class="title-block">
          <h2>📊 Enterprise Live Intelligence & Multi-Tenant Analytics</h2>
          <p class="subtitle">
            Real-time telemetry • Multi-Tenant RBAC calculation • Instant live charts whatever process you make
          </p>
        </div>

        <div class="controls-row">
          <!-- Multi-Tenant Roles Dropdown -->
          <div class="filter-group">
            <label class="control-label">👥 Multi-Tenant Role Scope:</label>
            <select
              class="select-role"
              [(ngModel)]="selectedRole"
              (ngModelChange)="onRoleChange($event)">
              <option value="All">👑 Super Admin (All Tenants • Platform Scope)</option>
              <option value="AgencyAdmin">👔 Agency Admin (Apex Global Recruitment Ltd)</option>
              <option value="Recruiter">🎯 Lead Recruiter (Rohit Sharma - Talent Ops)</option>
              <option value="CorporateHr">💼 Corporate HR (Anjali Deshpande - TCS)</option>
              <option value="Client">🏢 Client / Hiring Director (Sandeep Kulkarni - TCS)</option>
              <option value="Candidate">🎓 Candidate (Rahul Verma - Applicant)</option>
              <option value="VertexAdmin">🔒 Vertex Admin (Tenant 2 - Proof of Isolation)</option>
            </select>
          </div>

          <!-- Job Requirement Filter -->
          <div class="filter-group">
            <label class="control-label">💼 Filter Job:</label>
            <select
              class="select-job"
              [(ngModel)]="selectedJobId"
              (ngModelChange)="onJobChange($event)">
              <option value="">All Requirements</option>
              <option *ngFor="let j of jobs" [value]="j.id">{{ j.title }}</option>
            </select>
          </div>

          <!-- Live Telemetry Toggle -->
          <button
            class="btn btn-outline btn-live-pill"
            [class.live-on]="isLiveTelemetryOn"
            (click)="toggleLiveTelemetry()">
            <span class="live-pulse" *ngIf="isLiveTelemetryOn"></span>
            {{ isLiveTelemetryOn ? '⚡ Live Sync: Active (3s)' : '⏸️ Sync: Paused' }}
          </button>

          <!-- ⚡ Instant Process Simulation Action -->
          <button
            class="btn btn-primary btn-process-sim"
            [disabled]="isSimulating"
            (click)="triggerProcessAction()"
            title="Execute a live pipeline progression action to see charts recalculate instantly">
            <span>{{ isSimulating ? '⏳ Recalculating...' : '⚡ Simulate Process Action' }}</span>
          </button>

          <!-- Sync Global Role -->
          <button
            class="btn btn-outline btn-sync-role"
            (click)="applyRoleToSession()"
            title="Switch your active platform login session to match this role">
            🔄 Switch Session
          </button>
        </div>
      </div>

      <!-- Scope Explanation Banner -->
      <div class="role-scope-banner" [ngClass]="getScopeBannerClass()">
        <span class="scope-icon">{{ getScopeIcon() }}</span>
        <div class="scope-text">
          <strong>Active Access Scope:</strong> {{ getScopeDescription() }}
        </div>
        <div class="recalc-badge">
          ⏱️ Calculated at: {{ lastCalculatedTime }}
        </div>
      </div>

      <!-- Live KPI Stat Cards (Dynamically Calculated) -->
      <div class="kpi-grid">
        <div class="kpi-card card-blue">
          <div class="kpi-head">
            <span class="kpi-title">In-Pipeline Candidates</span>
            <span class="kpi-badge">Active</span>
          </div>
          <div class="kpi-body">
            <span class="kpi-num">{{ inPipelineCount }}</span>
            <span class="kpi-meta">Across 12 recruitment stages</span>
          </div>
        </div>

        <div class="kpi-card card-emerald">
          <div class="kpi-head">
            <span class="kpi-title">Placements (90d Active)</span>
            <span class="kpi-badge badge-green">Day 1+</span>
          </div>
          <div class="kpi-body">
            <span class="kpi-num">{{ placedCount }}</span>
            <span class="kpi-meta">Guarantee clock tracking</span>
          </div>
        </div>

        <div class="kpi-card card-purple">
          <div class="kpi-head">
            <span class="kpi-title">Agency Commission Revenue</span>
            <span class="kpi-badge badge-purple">15-20% Fee</span>
          </div>
          <div class="kpi-body">
            <span class="kpi-num">\${{ totalRevenue | number }}</span>
            <span class="kpi-meta">Placement invoicing value</span>
          </div>
        </div>

        <div class="kpi-card card-amber">
          <div class="kpi-head">
            <span class="kpi-title">Avg Candidate Fit Score</span>
            <span class="kpi-badge badge-amber">5-Factor AI</span>
          </div>
          <div class="kpi-body">
            <span class="kpi-num">{{ avgFitScore }}%</span>
            <span class="kpi-meta">Skills + Exp + Notice + Loc</span>
          </div>
        </div>

        <div class="kpi-card card-rose">
          <div class="kpi-head">
            <span class="kpi-title">Exceptions & Dropped</span>
            <span class="kpi-badge badge-rose">Loop Limits</span>
          </div>
          <div class="kpi-body">
            <span class="kpi-num">{{ rejectionsCount }}</span>
            <span class="kpi-meta">Rejections • No-Shows • Drops</span>
          </div>
        </div>
      </div>

      <!-- Charts Row (Circle Chart, Pie Chart, Column Chart) -->
      <div class="charts-row">
        <!-- 1. Circle / Donut Chart (User Activities by Type) -->
        <div class="chart-box">
          <div class="chart-header">
            <div class="chart-title">
              <h3>🍩 User Activities Distribution</h3>
              <p>Circle / Donut Chart of logged process activities by type</p>
            </div>
            <span class="chart-total-pill">{{ totalActivities }} Total Events</span>
          </div>

          <div class="chart-canvas-container">
            <div class="donut-chart-wrapper">
              <svg viewBox="0 0 200 200" class="donut-svg">
                <!-- Background ring -->
                <circle
                  cx="100" cy="100" r="75"
                  fill="transparent"
                  stroke="rgba(148, 163, 184, 0.15)"
                  stroke-width="26" />
                
                <!-- Slices -->
                <circle
                  *ngFor="let slice of activitySlices"
                  cx="100" cy="100" r="75"
                  fill="transparent"
                  [attr.stroke]="slice.color"
                  stroke-width="26"
                  [attr.stroke-dasharray]="slice.strokeDash"
                  [attr.stroke-dashoffset]="slice.strokeOffset"
                  class="donut-segment"
                  (mouseenter)="hoveredActivity = slice"
                  (mouseleave)="hoveredActivity = null" />
              </svg>

              <!-- Center KPI inside Donut -->
              <div class="donut-center">
                <span class="donut-num">{{ hoveredActivity ? hoveredActivity.count : totalActivities }}</span>
                <span class="donut-lbl">{{ hoveredActivity ? hoveredActivity.label : 'Activities' }}</span>
                <span class="donut-pct" *ngIf="hoveredActivity">{{ hoveredActivity.percentage }}%</span>
              </div>
            </div>

            <!-- Legend for Circle Chart -->
            <div class="chart-legend">
              <div
                class="legend-item"
                *ngFor="let slice of activitySlices"
                [class.item-hovered]="hoveredActivity === slice"
                (mouseenter)="hoveredActivity = slice"
                (mouseleave)="hoveredActivity = null">
                <span class="color-dot" [style.background-color]="slice.color"></span>
                <span class="legend-name">{{ slice.icon }} {{ slice.label }}</span>
                <span class="legend-val">{{ slice.count }} ({{ slice.percentage }}%)</span>
              </div>
            </div>
          </div>
        </div>

        <!-- 2. Pie Chart (Pipeline Stages Distribution) -->
        <div class="chart-box">
          <div class="chart-header">
            <div class="chart-title">
              <h3>🥧 Pipeline Stage Distribution</h3>
              <p>Pie Chart of candidates across 12-Stage lifecycle</p>
            </div>
            <span class="chart-total-pill">{{ totalApplications }} Candidates</span>
          </div>

          <div class="chart-canvas-container">
            <div class="pie-chart-wrapper">
              <svg viewBox="-105 -105 210 210" class="pie-svg">
                <path
                  *ngFor="let slice of pipelineSlices"
                  [attr.d]="slice.pathD"
                  [attr.fill]="slice.color"
                  class="pie-slice"
                  (mouseenter)="hoveredPipeline = slice"
                  (mouseleave)="hoveredPipeline = null" />
                <circle cx="0" cy="0" r="2" fill="#fff" />
              </svg>

              <div class="pie-info-overlay" *ngIf="hoveredPipeline">
                <strong>{{ hoveredPipeline.label }}</strong>
                <span>{{ hoveredPipeline.count }} candidate(s) ({{ hoveredPipeline.percentage }}%)</span>
              </div>
            </div>

            <!-- Legend for Pie Chart -->
            <div class="chart-legend">
              <div
                class="legend-item"
                *ngFor="let slice of pipelineSlices"
                [class.item-hovered]="hoveredPipeline === slice"
                (mouseenter)="hoveredPipeline = slice"
                (mouseleave)="hoveredPipeline = null">
                <span class="color-dot" [style.background-color]="slice.color"></span>
                <span class="legend-name">{{ slice.label }}</span>
                <span class="legend-val">{{ slice.count }} ({{ slice.percentage }}%)</span>
              </div>
            </div>
          </div>
        </div>
      </div>

      <!-- Column / Bar Chart (Activity Throughput by Actor / Role) -->
      <div class="chart-box column-chart-box">
        <div class="chart-header">
          <div class="chart-title">
            <h3>📊 User Activity Throughput by Actor Role</h3>
            <p>Column / Vertical Bar Chart comparing system automation and user actions</p>
          </div>
          <span class="chart-total-pill">Comparative Telemetry</span>
        </div>

        <div class="column-chart-container">
          <div class="bars-flex">
            <div class="bar-col" *ngFor="let col of columnBars">
              <span class="col-count-top">{{ col.count }}</span>
              <div class="bar-track">
                <div
                  class="bar-fill"
                  [style.height.%]="col.heightPercent"
                  [style.background]="col.color">
                </div>
              </div>
              <div class="col-meta">
                <strong class="col-actor">{{ col.label }}</strong>
                <span class="col-sub">{{ col.actor }}</span>
              </div>
            </div>
          </div>
        </div>
      </div>

      <!-- Live Activities Telemetry Stream Table -->
      <div class="chart-box stream-box">
        <div class="chart-header">
          <div class="chart-title">
            <h3>⚡ Live User Activities & Process Stream</h3>
            <p>Real-time audit log of transitions, notifications, screening calls, and SLA alerts</p>
          </div>
          <button class="btn btn-outline btn-xs" (click)="loadAnalytics()">🔄 Refresh Log</button>
        </div>

        <div class="activity-table-wrapper">
          <table class="activity-table">
            <thead>
              <tr>
                <th>Event Type</th>
                <th>Title</th>
                <th>Description</th>
                <th>Actor / Role</th>
                <th>Timestamp</th>
              </tr>
            </thead>
            <tbody>
              <tr *ngFor="let act of recentActivities">
                <td>
                  <span class="act-type-tag" [ngClass]="getActivityBadgeClass(act.activityType)">
                    {{ getActivityIcon(act.activityType) }} {{ getActivityTypeName(act.activityType) }}
                  </span>
                </td>
                <td class="cell-title"><strong>{{ act.title }}</strong></td>
                <td class="cell-desc">{{ act.description }}</td>
                <td>
                  <span class="actor-badge">{{ act.createdByName || 'System' }}</span>
                </td>
                <td class="cell-time">{{ formatTime(act.createdAtUtc) }}</td>
              </tr>
              <tr *ngIf="recentActivities.length === 0">
                <td colspan="5" class="empty-cell">No activities recorded for this scope.</td>
              </tr>
            </tbody>
          </table>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .dash-wrapper {
      display: flex;
      flex-direction: column;
      gap: 1.5rem;
      width: 100%;
      padding-bottom: 2rem;
    }

    .dash-top-bar {
      display: flex;
      justify-content: space-between;
      align-items: center;
      flex-wrap: wrap;
      gap: 1rem;
      background: var(--bg-surface);
      border: 1px solid var(--border-color);
      padding: 1.25rem 1.5rem;
      border-radius: var(--radius-md);
      box-shadow: var(--shadow-sm);
    }

    .title-block h2 {
      margin: 0;
      font-size: 1.4rem;
      font-weight: 700;
      color: var(--text-primary);
    }
    .subtitle {
      margin: 0.25rem 0 0;
      font-size: 0.85rem;
      color: var(--text-secondary);
    }

    .controls-row {
      display: flex;
      align-items: center;
      gap: 0.75rem;
      flex-wrap: wrap;
    }

    .filter-group {
      display: flex;
      flex-direction: column;
      gap: 0.25rem;

      .control-label {
        font-size: 0.75rem;
        font-weight: 600;
        color: var(--text-secondary);
        text-transform: uppercase;
        letter-spacing: 0.5px;
      }

      select {
        padding: 0.45rem 0.75rem;
        font-size: 0.85rem;
        border-radius: var(--radius-sm);
        border: 1px solid var(--border-color);
        background: var(--bg-card);
        color: var(--text-primary);
        font-weight: 500;
      }
      .select-role { min-width: 280px; }
      .select-job { min-width: 180px; }
    }

    .btn-live-pill {
      font-size: 0.8rem;
      font-weight: 600;
      padding: 0.45rem 0.85rem;
      border-radius: var(--radius-full);
      display: inline-flex;
      align-items: center;
      gap: 0.5rem;
      margin-top: 1rem;
      transition: all 0.2s;

      &.live-on {
        color: #10b981;
        border-color: rgba(16, 185, 129, 0.4);
        background: rgba(16, 185, 129, 0.08);
      }
    }

    .live-pulse {
      width: 8px;
      height: 8px;
      border-radius: 50%;
      background: #10b981;
      display: inline-block;
      box-shadow: 0 0 8px #10b981;
      animation: pulse 1.5s infinite;
    }
    @keyframes pulse {
      0% { transform: scale(0.9); opacity: 0.7; }
      50% { transform: scale(1.3); opacity: 1; }
      100% { transform: scale(0.9); opacity: 0.7; }
    }

    .btn-process-sim {
      font-size: 0.825rem;
      font-weight: 700;
      padding: 0.5rem 1rem;
      margin-top: 1rem;
      background: linear-gradient(135deg, #2563eb, #7c3aed);
      border: none;
      color: #fff;
      border-radius: var(--radius-sm);
      cursor: pointer;
      box-shadow: 0 4px 12px rgba(124, 58, 237, 0.35);
      transition: all 0.2s;
      &:hover:not(:disabled) {
        transform: translateY(-1px);
        box-shadow: 0 6px 16px rgba(124, 58, 237, 0.5);
      }
    }

    .btn-sync-role {
      font-size: 0.8rem;
      padding: 0.45rem 0.85rem;
      margin-top: 1rem;
    }

    /* Role Scope Banner */
    .role-scope-banner {
      display: flex;
      align-items: center;
      gap: 0.75rem;
      padding: 0.75rem 1.25rem;
      border-radius: var(--radius-md);
      font-size: 0.85rem;
      background: var(--bg-surface);
      border: 1px solid var(--border-color);

      &.scope-admin { border-left: 4px solid #f59e0b; }
      &.scope-recruiter { border-left: 4px solid #8b5cf6; }
      &.scope-client { border-left: 4px solid #f43f5e; }
      &.scope-candidate { border-left: 4px solid #10b981; }
      &.scope-vertex { border-left: 4px solid #06b6d4; }
    }
    .scope-icon { font-size: 1.25rem; }
    .scope-text { flex: 1; color: var(--text-primary); }
    .recalc-badge { font-size: 0.75rem; color: var(--text-muted); font-weight: 600; }

    /* KPI Grid */
    .kpi-grid {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(210px, 1fr));
      gap: 1rem;
    }

    .kpi-card {
      background: var(--bg-surface);
      border: 1px solid var(--border-color);
      border-radius: var(--radius-md);
      padding: 1.15rem 1.25rem;
      display: flex;
      flex-direction: column;
      gap: 0.75rem;
      box-shadow: var(--shadow-sm);
      transition: transform 0.2s;
      &:hover { transform: translateY(-2px); }
    }
    .kpi-head {
      display: flex;
      justify-content: space-between;
      align-items: center;
    }
    .kpi-title {
      font-size: 0.8rem;
      font-weight: 600;
      color: var(--text-secondary);
      text-transform: uppercase;
      letter-spacing: 0.5px;
    }
    .kpi-badge {
      font-size: 0.7rem;
      font-weight: 700;
      padding: 0.15rem 0.5rem;
      border-radius: var(--radius-full);
      background: rgba(59, 130, 246, 0.15);
      color: #3b82f6;
      &.badge-green { background: rgba(16, 185, 129, 0.15); color: #10b981; }
      &.badge-purple { background: rgba(168, 85, 247, 0.15); color: #a855f7; }
      &.badge-amber { background: rgba(245, 158, 11, 0.15); color: #f59e0b; }
      &.badge-rose { background: rgba(239, 68, 68, 0.15); color: #ef4444; }
    }
    .kpi-body {
      display: flex;
      flex-direction: column;
      gap: 0.2rem;
    }
    .kpi-num {
      font-size: 1.75rem;
      font-weight: 800;
      color: var(--text-primary);
      line-height: 1;
    }
    .kpi-meta {
      font-size: 0.75rem;
      color: var(--text-muted);
    }

    /* Charts Row */
    .charts-row {
      display: grid;
      grid-template-columns: 1fr 1fr;
      gap: 1.5rem;
      @media (max-width: 1024px) { grid-template-columns: 1fr; }
    }

    .chart-box {
      background: var(--bg-surface);
      border: 1px solid var(--border-color);
      border-radius: var(--radius-md);
      padding: 1.25rem 1.5rem;
      box-shadow: var(--shadow-sm);
    }
    .chart-header {
      display: flex;
      justify-content: space-between;
      align-items: flex-start;
      margin-bottom: 1rem;
      border-bottom: 1px solid var(--border-color);
      padding-bottom: 0.75rem;
    }
    .chart-title h3 {
      margin: 0;
      font-size: 1.1rem;
      font-weight: 700;
      color: var(--text-primary);
    }
    .chart-title p {
      margin: 0.2rem 0 0;
      font-size: 0.8rem;
      color: var(--text-secondary);
    }
    .chart-total-pill {
      font-size: 0.75rem;
      font-weight: 700;
      padding: 0.25rem 0.75rem;
      border-radius: var(--radius-full);
      background: rgba(59, 130, 246, 0.12);
      color: #3b82f6;
      border: 1px solid rgba(59, 130, 246, 0.3);
    }

    .chart-canvas-container {
      display: flex;
      align-items: center;
      gap: 1.5rem;
      min-height: 240px;
      @media (max-width: 640px) { flex-direction: column; }
    }

    /* Circle / Donut Chart SVG */
    .donut-chart-wrapper {
      position: relative;
      width: 180px;
      height: 180px;
      flex-shrink: 0;
    }
    .donut-svg {
      width: 100%;
      height: 100%;
      transform: rotate(-90deg);
    }
    .donut-segment {
      transition: stroke-width 0.2s ease, opacity 0.2s ease;
      cursor: pointer;
      &:hover {
        stroke-width: 32;
        opacity: 0.95;
      }
    }
    .donut-center {
      position: absolute;
      top: 50%;
      left: 50%;
      transform: translate(-50%, -50%);
      display: flex;
      flex-direction: column;
      align-items: center;
      justify-content: center;
      pointer-events: none;
    }
    .donut-num {
      font-size: 1.5rem;
      font-weight: 800;
      color: var(--text-primary);
      line-height: 1;
    }
    .donut-lbl {
      font-size: 0.7rem;
      color: var(--text-muted);
      text-transform: uppercase;
      font-weight: 600;
      margin-top: 0.2rem;
    }
    .donut-pct {
      font-size: 0.75rem;
      font-weight: 700;
      color: #3b82f6;
    }

    /* Pie Chart SVG */
    .pie-chart-wrapper {
      position: relative;
      width: 180px;
      height: 180px;
      flex-shrink: 0;
      display: flex;
      justify-content: center;
      align-items: center;
    }
    .pie-svg {
      width: 100%;
      height: 100%;
    }
    .pie-slice {
      cursor: pointer;
      transition: transform 0.2s ease, opacity 0.2s ease;
      transform-origin: 0 0;
      &:hover {
        opacity: 0.85;
        transform: scale(1.05);
      }
    }
    .pie-info-overlay {
      position: absolute;
      bottom: -15px;
      left: 50%;
      transform: translateX(-50%);
      background: var(--bg-card);
      border: 1px solid var(--border-color);
      padding: 0.25rem 0.5rem;
      border-radius: 4px;
      font-size: 0.7rem;
      white-space: nowrap;
      display: flex;
      flex-direction: column;
      align-items: center;
      box-shadow: var(--shadow-sm);
    }

    /* Chart Legend List */
    .chart-legend {
      flex: 1;
      display: flex;
      flex-direction: column;
      gap: 0.45rem;
      max-height: 230px;
      overflow-y: auto;
    }
    .legend-item {
      display: flex;
      align-items: center;
      justify-content: space-between;
      gap: 0.5rem;
      padding: 0.3rem 0.5rem;
      border-radius: 6px;
      font-size: 0.8rem;
      cursor: pointer;
      transition: background 0.15s;

      &:hover, &.item-hovered {
        background: rgba(148, 163, 184, 0.1);
      }
    }
    .color-dot {
      width: 10px;
      height: 10px;
      border-radius: 3px;
      flex-shrink: 0;
    }
    .legend-name {
      flex: 1;
      color: var(--text-primary);
      font-weight: 500;
    }
    .legend-val {
      font-weight: 700;
      color: var(--text-secondary);
    }

    /* Column / Vertical Bar Chart */
    .column-chart-box {
      margin-top: 0.5rem;
    }
    .column-chart-container {
      padding: 1rem 0.5rem 0.5rem;
    }
    .bars-flex {
      display: flex;
      justify-content: space-around;
      align-items: flex-end;
      height: 190px;
      border-bottom: 2px solid var(--border-color);
      padding-bottom: 0.25rem;
    }
    .bar-col {
      display: flex;
      flex-direction: column;
      align-items: center;
      width: 90px;
      height: 100%;
      justify-content: flex-end;
    }
    .col-count-top {
      font-size: 0.8rem;
      font-weight: 800;
      color: var(--text-primary);
      margin-bottom: 0.4rem;
    }
    .bar-track {
      width: 38px;
      height: 130px;
      background: rgba(148, 163, 184, 0.08);
      border-radius: 6px 6px 0 0;
      display: flex;
      align-items: flex-end;
      overflow: hidden;
    }
    .bar-fill {
      width: 100%;
      border-radius: 6px 6px 0 0;
      transition: height 0.4s cubic-bezier(0.16, 1, 0.3, 1);
    }
    .col-meta {
      display: flex;
      flex-direction: column;
      align-items: center;
      margin-top: 0.6rem;
      text-align: center;
    }
    .col-actor {
      font-size: 0.775rem;
      color: var(--text-primary);
    }
    .col-sub {
      font-size: 0.7rem;
      color: var(--text-muted);
    }

    /* Live Activity Stream Table */
    .stream-box {
      margin-top: 0.5rem;
    }
    .activity-table-wrapper {
      max-height: 380px;
      overflow-y: auto;
    }
    .activity-table {
      width: 100%;
      border-collapse: collapse;
      font-size: 0.825rem;
      text-align: left;

      th {
        padding: 0.75rem 1rem;
        background: rgba(59, 130, 246, 0.03);
        color: var(--text-secondary);
        font-weight: 600;
        border-bottom: 1px solid var(--border-color);
        position: sticky;
        top: 0;
        z-index: 5;
      }

      td {
        padding: 0.75rem 1rem;
        border-bottom: 1px solid var(--border-color);
        color: var(--text-primary);
      }

      tr:hover td {
        background: rgba(148, 163, 184, 0.05);
      }
    }
    .act-type-tag {
      font-size: 0.725rem;
      font-weight: 700;
      padding: 0.2rem 0.55rem;
      border-radius: 4px;
      display: inline-block;

      &.tag-stage { background: rgba(59, 130, 246, 0.12); color: #3b82f6; }
      &.tag-alert { background: rgba(245, 158, 11, 0.12); color: #f59e0b; }
      &.tag-call { background: rgba(16, 185, 129, 0.12); color: #10b981; }
      &.tag-offer { background: rgba(6, 182, 212, 0.12); color: #06b6d4; }
      &.tag-default { background: rgba(168, 85, 247, 0.12); color: #a855f7; }
    }
    .cell-title { max-width: 220px; }
    .cell-desc { max-width: 320px; color: var(--text-secondary); font-size: 0.8rem; }
    .actor-badge {
      font-size: 0.725rem;
      font-weight: 600;
      color: var(--text-muted);
      background: var(--bg-card);
      border: 1px solid var(--border-color);
      padding: 0.15rem 0.45rem;
      border-radius: 4px;
    }
    .cell-time { color: var(--text-muted); font-size: 0.75rem; white-space: nowrap; }
    .empty-cell { text-align: center; color: var(--text-muted); padding: 2rem; }
  `]
})
export class InteractiveDashboardComponent implements OnInit, OnDestroy {
  public selectedRole: string = 'All';
  public selectedJobId: string = '';
  public jobs: JobDto[] = [];
  public isLiveTelemetryOn: boolean = true;
  public isSimulating: boolean = false;
  public lastCalculatedTime: string = 'Just now';

  // Live Metrics
  public totalApplications: number = 0;
  public inPipelineCount: number = 0;
  public placedCount: number = 0;
  public rejectionsCount: number = 0;
  public totalRevenue: number = 350000;
  public avgFitScore: number = 85.0;
  public alertCount: number = 0;
  public totalActivities: number = 0;

  // Chart Data
  public activitySlices: ActivitySlice[] = [];
  public pipelineSlices: PieSlice[] = [];
  public columnBars: ColumnBar[] = [];
  public recentActivities: ActivityDto[] = [];

  public hoveredActivity: ActivitySlice | null = null;
  public hoveredPipeline: PieSlice | null = null;

  private pollSub?: Subscription;

  constructor(
    private crmService: CrmService,
    private authService: AuthService
  ) {}

  ngOnInit(): void {
    this.crmService.getJobs().subscribe(jobs => {
      this.jobs = jobs;
    });

    this.loadAnalytics();
    this.startLiveTelemetry();
  }

  ngOnDestroy(): void {
    this.stopLiveTelemetry();
  }

  public toggleLiveTelemetry(): void {
    this.isLiveTelemetryOn = !this.isLiveTelemetryOn;
    if (this.isLiveTelemetryOn) {
      this.startLiveTelemetry();
    } else {
      this.stopLiveTelemetry();
    }
  }

  public startLiveTelemetry(): void {
    this.stopLiveTelemetry();
    this.pollSub = interval(3000).subscribe(() => {
      if (this.isLiveTelemetryOn && !this.isSimulating) {
        this.loadAnalytics();
      }
    });
  }

  public stopLiveTelemetry(): void {
    if (this.pollSub) {
      this.pollSub.unsubscribe();
      this.pollSub = undefined;
    }
  }

  public onRoleChange(role: string): void {
    this.selectedRole = role;
    this.loadAnalytics();
  }

  public onJobChange(jobId: string): void {
    this.selectedJobId = jobId;
    this.loadAnalytics();
  }

  public loadAnalytics(): void {
    const roleParam = this.selectedRole === 'All' ? undefined : this.selectedRole;
    this.crmService.getAnalytics(roleParam, this.selectedJobId || undefined).subscribe(data => {
      if (!data) return;

      this.totalApplications = data.totalApplications || 0;
      this.inPipelineCount = data.inPipelineCount || 0;
      this.placedCount = data.placedCount || 0;
      this.rejectionsCount = data.rejectionsCount || 0;
      this.totalRevenue = data.totalRevenue || 0;
      this.avgFitScore = data.avgFitScore || 85.0;
      this.alertCount = data.alertCount || 0;
      this.recentActivities = data.recentActivities || [];
      this.lastCalculatedTime = new Date().toLocaleTimeString();

      // Calculate Circle / Donut Chart Slices
      this.calculateActivityDonut(data.activityCounts || {});

      // Calculate Pie Chart Slices
      this.calculatePipelinePie(data.stageCounts || {});

      // Calculate Column Bars
      this.calculateColumnBars(data.actorCounts || {});
    });
  }

  // 1. Circle / Donut Chart Calculation
  private calculateActivityDonut(counts: { [key: string]: number }): void {
    const total = Object.values(counts).reduce((a, b) => a + b, 0) || 1;
    this.totalActivities = total;

    const colors: { [key: string]: { color: string; icon: string; label: string } } = {
      'StageChange': { color: '#3b82f6', icon: '⚡', label: 'Stage Changes' },
      'SystemAlert': { color: '#f59e0b', icon: '🚨', label: 'System SLA Alerts' },
      'Call': { color: '#10b981', icon: '📞', label: 'Screening Calls' },
      'InterviewScheduled': { color: '#a855f7', icon: '📅', label: 'Interviews' },
      'OfferCreated': { color: '#06b6d4', icon: '📄', label: 'Offers Released' },
      'Note': { color: '#64748b', icon: '📝', label: 'Recruiter Notes' },
      'WhatsApp': { color: '#22c55e', icon: '💬', label: 'Candidate WhatsApp' }
    };

    const circumference = 2 * Math.PI * 75; // r=75 -> ~471.24
    let accumulatedOffset = 0;

    this.activitySlices = Object.keys(counts).map(key => {
      const count = counts[key];
      const pct = Math.round((count / total) * 100);
      const strokeLen = (count / total) * circumference;
      const strokeDash = `${strokeLen} ${circumference - strokeLen}`;
      const strokeOffset = -accumulatedOffset;
      accumulatedOffset += strokeLen;

      const meta = colors[key] || { color: '#94a3b8', icon: '📌', label: key };
      return {
        label: meta.label,
        count,
        percentage: pct,
        color: meta.color,
        icon: meta.icon,
        strokeDash,
        strokeOffset
      };
    });
  }

  // 2. Pie Chart Calculation (Path Arcs)
  private calculatePipelinePie(stageCounts: { [key: string]: number }): void {
    const total = Object.values(stageCounts).reduce((a, b) => a + b, 0) || 1;

    const stageMeta: { [key: number]: { label: string; color: string } } = {
      4: { label: 'Sourcing', color: '#64748b' },
      5: { label: 'Parsing & Dedupe', color: '#0ea5e9' },
      6: { label: 'Matching (75%+)', color: '#3b82f6' },
      7: { label: 'Masked Submission', color: '#8b5cf6' },
      8: { label: 'Screening & Interview', color: '#f59e0b' },
      9: { label: 'Offer Negotiation', color: '#ec4899' },
      10: { label: 'Joining & BGV', color: '#14b8a6' },
      11: { label: 'Placed / Invoicing', color: '#10b981' },
      12: { label: 'Completed Activity', color: '#059669' }
    };

    const slices: PieSlice[] = [];
    let startAngle = 0;
    const r = 90;

    const entries = Object.keys(stageCounts);
    if (entries.length === 0) {
      // Fallback display slice
      slices.push({
        label: 'Active Pipeline',
        count: this.inPipelineCount || 1,
        percentage: 100,
        color: '#3b82f6',
        pathD: `M 0 0 L 0 -${r} A ${r} ${r} 0 1 1 0 ${r} A ${r} ${r} 0 1 1 0 -${r} Z`
      });
      this.pipelineSlices = slices;
      return;
    }

    entries.forEach(k => {
      const stageId = Number(k);
      const count = stageCounts[k];
      const fraction = count / total;
      const angle = fraction * 2 * Math.PI;

      const x1 = r * Math.sin(startAngle);
      const y1 = -r * Math.cos(startAngle);

      const endAngle = startAngle + angle;
      const x2 = r * Math.sin(endAngle);
      const y2 = -r * Math.cos(endAngle);

      const largeArc = angle > Math.PI ? 1 : 0;
      const pathD = `M 0 0 L ${x1.toFixed(2)} ${y1.toFixed(2)} A ${r} ${r} 0 ${largeArc} 1 ${x2.toFixed(2)} ${y2.toFixed(2)} Z`;

      const meta = stageMeta[stageId] || { label: `Stage ${stageId}`, color: '#94a3b8' };
      slices.push({
        label: meta.label,
        count,
        percentage: Math.round(fraction * 100),
        color: meta.color,
        pathD
      });

      startAngle = endAngle;
    });

    this.pipelineSlices = slices;
  }

  // 3. Column Bar Chart Calculation
  private calculateColumnBars(actorCounts: { [key: string]: number }): void {
    const actors: { [key: string]: { label: string; color: string } } = {
      'System': { label: 'System Engine', color: 'linear-gradient(180deg, #38bdf8, #0284c7)' },
      'Recruiter': { label: 'Recruiters', color: 'linear-gradient(180deg, #c084fc, #7c3aed)' },
      'AgencyAdmin': { label: 'Agency Admins', color: 'linear-gradient(180deg, #fbbf24, #d97706)' },
      'Client': { label: 'Client HR', color: 'linear-gradient(180deg, #fb7185, #e11d48)' },
      'Candidate': { label: 'Candidates', color: 'linear-gradient(180deg, #34d399, #059669)' }
    };

    const maxCount = Math.max(...Object.values(actorCounts), 10);

    this.columnBars = Object.keys(actors).map(k => {
      const count = actorCounts[k] || 0;
      const heightPercent = Math.max(Math.round((count / maxCount) * 100), 6);
      return {
        label: actors[k].label,
        actor: k,
        count,
        heightPercent,
        color: actors[k].color
      };
    });
  }

  // Trigger Instant Process Simulation
  public triggerProcessAction(): void {
    this.isSimulating = true;
    this.crmService.autoAdvancePipeline(this.selectedJobId || undefined).subscribe({
      next: (res) => {
        this.isSimulating = false;
        this.loadAnalytics();
      },
      error: () => {
        this.isSimulating = false;
        this.loadAnalytics();
      }
    });
  }

  // Sync Dropdown Role with Global AuthService Session
  public applyRoleToSession(): void {
    const roleMapping: { [key: string]: { email: string } } = {
      'All': { email: 'superadmin@platform.com' },
      'AgencyAdmin': { email: 'admin@apexgrm.com' },
      'Recruiter': { email: 'recruiter@apexgrm.com' },
      'CorporateHr': { email: 'corporatehr@tcs.com' },
      'Client': { email: 'client@tcs.com' },
      'Candidate': { email: 'rahul.verma@example.com' },
      'VertexAdmin': { email: 'admin@vertexsearch.com' }
    };

    const target = roleMapping[this.selectedRole];
    if (target) {
      this.authService.login(target.email, 'AnyPassword').subscribe({
        next: () => {
          this.loadAnalytics();
        }
      });
    }
  }

  // Scope Banner Helpers
  public getScopeBannerClass(): string {
    if (this.selectedRole === 'All') return 'scope-admin';
    if (this.selectedRole === 'AgencyAdmin') return 'scope-admin';
    if (this.selectedRole === 'Recruiter') return 'scope-recruiter';
    if (this.selectedRole === 'CorporateHr' || this.selectedRole === 'Client') return 'scope-client';
    if (this.selectedRole === 'Candidate') return 'scope-candidate';
    if (this.selectedRole === 'VertexAdmin') return 'scope-vertex';
    return 'scope-admin';
  }

  public getScopeIcon(): string {
    if (this.selectedRole === 'All') return '👑';
    if (this.selectedRole === 'AgencyAdmin') return '👔';
    if (this.selectedRole === 'Recruiter') return '🎯';
    if (this.selectedRole === 'CorporateHr') return '💼';
    if (this.selectedRole === 'Client') return '🏢';
    if (this.selectedRole === 'Candidate') return '🎓';
    return '🔒';
  }

  public getScopeDescription(): string {
    if (this.selectedRole === 'All') return 'Cross-company visibility across all tenants and recruiters in the platform fleet.';
    if (this.selectedRole === 'AgencyAdmin') return 'Apex Global Recruitment Ltd (Restricted to agency recruiters, candidate pool, and placements).';
    if (this.selectedRole === 'Recruiter') return 'Lead Recruiter Rohit Sharma (Assigned jobs, active candidate screenings, and submission pipeline).';
    if (this.selectedRole === 'CorporateHr') return 'TCS Enterprise (Restricted to TCS job requisitions and candidate submissions).';
    if (this.selectedRole === 'Client') return 'TCS Hiring Director Sandeep Kulkarni (Restricted to anonymized masked CVs and interview scorecards).';
    if (this.selectedRole === 'Candidate') return 'Rahul Verma (Restricted strictly to personal application status and privacy consent records).';
    return 'Vertex Search Partners (Isolated tenant: all Apex Global data is strictly invisible).';
  }

  // Table Tag Helpers
  public getActivityBadgeClass(type: number): string {
    if (type === 5) return 'tag-stage';
    if (type === 9) return 'tag-alert';
    if (type === 1) return 'tag-call';
    if (type === 7) return 'tag-offer';
    return 'tag-default';
  }

  public getActivityIcon(type: number): string {
    if (type === 5) return '⚡';
    if (type === 9) return '🚨';
    if (type === 1) return '📞';
    if (type === 7) return '📄';
    return '📌';
  }

  public getActivityTypeName(type: number): string {
    const map: { [key: number]: string } = {
      1: 'Phone Call',
      2: 'Internal Note',
      3: 'Email Dispatched',
      4: 'WhatsApp Message',
      5: 'Stage Transition',
      6: 'Interview Scheduled',
      7: 'Offer Milestone',
      8: 'Resume Parsed',
      9: 'System SLA Alert'
    };
    return map[type] || 'Activity Event';
  }

  public formatTime(utcString: string): string {
    if (!utcString) return 'Just now';
    const d = new Date(utcString);
    return d.toLocaleTimeString([], { hour: '2-digit', minute: '2-digit', second: '2-digit' });
  }
}
