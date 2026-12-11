import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { CdkDragDrop, DragDropModule, moveItemInArray } from '@angular/cdk/drag-drop';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { ReportingApiService } from '../../core/services/reporting-api.service';
import { DataApiService } from '../../core/services/data-api.service';
import { FolderDto, ReportDto, ReportWidgetConfig } from '../../core/models/reporting.model';
import { DatasetDto } from '../../core/models/data.model';

@Component({
  selector: 'app-report-builder',
  standalone: true,
  imports: [
    FormsModule,
    DragDropModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule
  ],
  template: `
    <div class="header">
      <h1>Report Builder</h1>
      <div class="actions">
        <button mat-stroked-button (click)="saveConfig()" [disabled]="!selectedReportId">
          <mat-icon>save</mat-icon>
          Save Configuration
        </button>
        <button mat-flat-button color="primary" (click)="openPreview()" [disabled]="!selectedReportId">
          <mat-icon>visibility</mat-icon>
          Preview Report
        </button>
      </div>
    </div>

    <div class="builder-grid">
      <mat-card appearance="outlined">
        <mat-card-header><mat-card-title>Settings &amp; Components</mat-card-title></mat-card-header>
        <mat-card-content class="col-stack">
          <mat-form-field appearance="outline">
            <mat-label>Folder</mat-label>
            <mat-select [(ngModel)]="selectedFolderId" (selectionChange)="onFolderChange()">
              @for (f of folders(); track f.id) {
                <mat-option [value]="f.id">{{ f.name }}</mat-option>
              }
            </mat-select>
          </mat-form-field>

          <mat-form-field appearance="outline">
            <mat-label>Report</mat-label>
            <mat-select [(ngModel)]="selectedReportId">
              @for (r of reports(); track r.id) {
                <mat-option [value]="r.id">{{ r.title }}</mat-option>
              }
            </mat-select>
          </mat-form-field>

          <mat-form-field appearance="outline">
            <mat-label>Bind Dataset</mat-label>
            <mat-select [(ngModel)]="selectedDatasetId">
              @for (ds of datasets(); track ds.id) {
                <mat-option [value]="ds.id">{{ ds.name }}</mat-option>
              }
            </mat-select>
          </mat-form-field>

          <div class="palette">
            <h3>Add Visualization</h3>
            <button mat-stroked-button (click)="addWidget('table', 'Data Table')">+ Data Table</button>
            <button mat-stroked-button (click)="addWidget('bar', 'Bar Chart')">+ Bar Chart</button>
            <button mat-stroked-button (click)="addWidget('line', 'Line Chart')">+ Line Chart</button>
            <button mat-stroked-button (click)="addWidget('pie', 'Pie Chart')">+ Pie Chart</button>
            <button mat-stroked-button (click)="addWidget('kpi', 'KPI Summary')">+ KPI Card</button>
          </div>
        </mat-card-content>
      </mat-card>

      <mat-card appearance="outlined">
        <mat-card-header><mat-card-title>Report Canvas (Drag to Reorder)</mat-card-title></mat-card-header>
        <mat-card-content>
          <div cdkDropList (cdkDropListDropped)="onDrop($event)" class="canvas-list">
            @for (w of widgets(); track w.id) {
              <div cdkDrag class="widget-box">
                <div class="widget-head">
                  <mat-icon cdkDragHandle class="drag-handle">drag_indicator</mat-icon>
                  <input class="widget-title" [(ngModel)]="w.title" />
                  <span class="badge">{{ w.type.toUpperCase() }}</span>
                  <button mat-icon-button (click)="removeWidget(w.id)"><mat-icon>delete</mat-icon></button>
                </div>
                @if (w.type !== 'table') {
                  <div class="widget-fields">
                    <mat-form-field appearance="outline" subscriptSizing="dynamic">
                      <mat-label>Category Column</mat-label>
                      <input matInput [(ngModel)]="w.labelColumn" placeholder="e.g. Department" />
                    </mat-form-field>
                    <mat-form-field appearance="outline" subscriptSizing="dynamic">
                      <mat-label>Value Column</mat-label>
                      <input matInput [(ngModel)]="w.valueColumn" placeholder="e.g. PatientCount" />
                    </mat-form-field>
                  </div>
                }
              </div>
            }
            @if (widgets().length === 0) {
              <p class="empty">Add tables or charts from the left panel to design your report.</p>
            }
          </div>
        </mat-card-content>
      </mat-card>
    </div>
  `,
  styles: [`
    .header { display: flex; justify-content: space-between; align-items: center; margin-bottom: 1.5rem; }
    .actions { display: flex; gap: 0.75rem; }
    .builder-grid { display: grid; grid-template-columns: 320px 1fr; gap: 1rem; }
    .col-stack { display: flex; flex-direction: column; gap: 0.75rem; padding-top: 0.75rem; }
    .palette { display: flex; flex-direction: column; gap: 0.5rem; margin-top: 0.5rem; }
    .canvas-list { display: flex; flex-direction: column; gap: 0.75rem; min-height: 240px; padding-top: 0.75rem; }
    .widget-box { border: 1px solid #cbd5e1; border-radius: 6px; padding: 0.75rem; background: #fff; }
    .widget-head { display: flex; align-items: center; gap: 0.5rem; }
    .drag-handle { cursor: move; color: #64748b; }
    .widget-title { flex: 1; border: none; font-weight: 600; font-size: 1rem; outline: none; }
    .badge { font-size: 0.75rem; padding: 0.15rem 0.5rem; background: #e2e8f0; border-radius: 4px; }
    .widget-fields { display: flex; gap: 0.75rem; margin-top: 0.75rem; }
    .empty { color: #64748b; }
    @media (max-width: 900px) { .builder-grid { grid-template-columns: 1fr; } }
  `]
})
export class ReportBuilderComponent implements OnInit {
  private readonly reportingApi = inject(ReportingApiService);
  private readonly dataApi = inject(DataApiService);
  private readonly router = inject(Router);

  readonly folders = signal<FolderDto[]>([]);
  readonly reports = signal<ReportDto[]>([]);
  readonly datasets = signal<DatasetDto[]>([]);
  readonly widgets = signal<ReportWidgetConfig[]>([]);

  selectedFolderId = '';
  selectedReportId = '';
  selectedDatasetId = '';

  ngOnInit(): void {
    this.reportingApi.getFolders().subscribe(res => {
      if (res.success && res.data) this.folders.set(res.data);
    });
    this.dataApi.getDatasets().subscribe(res => {
      if (res.success && res.data) this.datasets.set(res.data);
    });
  }

  onFolderChange(): void {
    this.reportingApi.getReports(this.selectedFolderId).subscribe(res => {
      if (res.success && res.data) this.reports.set(res.data);
    });
  }

  addWidget(type: ReportWidgetConfig['type'], title: string): void {
    this.widgets.update(list => [
      ...list,
      { id: crypto.randomUUID(), type, title, labelColumn: 'Department', valueColumn: 'PatientCount' }
    ]);
  }

  removeWidget(id: string): void {
    this.widgets.update(list => list.filter(w => w.id !== id));
  }

  onDrop(event: CdkDragDrop<ReportWidgetConfig[]>): void {
    this.widgets.update(list => {
      const copy = [...list];
      moveItemInArray(copy, event.previousIndex, event.currentIndex);
      return copy;
    });
  }

  saveConfig(): void {
    if (!this.selectedReportId) return;
    const layoutJson = JSON.stringify({ widgets: this.widgets() });
    this.reportingApi.saveReportConfiguration(this.selectedReportId, layoutJson, this.selectedDatasetId || undefined).subscribe();
  }

  openPreview(): void {
    if (this.selectedReportId) {
      this.router.navigate(['/report-preview', this.selectedReportId]);
    }
  }
}
