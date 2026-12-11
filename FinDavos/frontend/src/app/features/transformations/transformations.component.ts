import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { DataApiService } from '../../core/services/data-api.service';
import { DatasetDto } from '../../core/models/data.model';

interface PipelineStep {
  type: number;
  label: string;
  configJson: string;
}

@Component({
  selector: 'app-transformations',
  standalone: true,
  imports: [
    FormsModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule
  ],
  template: `
    <div class="header">
      <h1>Data Transformation Designer</h1>
      <div class="actions">
        <button mat-stroked-button (click)="preview()" [disabled]="!selectedDatasetId || steps().length === 0">
          <mat-icon>play_arrow</mat-icon>
          Preview Pipeline
        </button>
        <button mat-flat-button color="primary" (click)="save()" [disabled]="!selectedDatasetId || !pipelineName.trim() || steps().length === 0">
          <mat-icon>save</mat-icon>
          Save Pipeline
        </button>
      </div>
    </div>

    <div class="designer-grid">
      <mat-card appearance="outlined">
        <mat-card-header><mat-card-title>Pipeline Builder</mat-card-title></mat-card-header>
        <mat-card-content class="form-col">
          <mat-form-field appearance="outline">
            <mat-label>Source Dataset</mat-label>
            <mat-select [(ngModel)]="selectedDatasetId">
              @for (ds of datasets(); track ds.id) {
                <mat-option [value]="ds.id">{{ ds.name }}</mat-option>
              }
            </mat-select>
          </mat-form-field>

          <mat-form-field appearance="outline">
            <mat-label>Pipeline Name</mat-label>
            <input matInput [(ngModel)]="pipelineName" placeholder="e.g. Monthly Department Visits" />
          </mat-form-field>

          <mat-form-field appearance="outline">
            <mat-label>Add Operation</mat-label>
            <mat-select [(ngModel)]="newStepType">
              @for (op of operators; track op.type) {
                <mat-option [value]="op.type">{{ op.label }}</mat-option>
              }
            </mat-select>
          </mat-form-field>

          <mat-form-field appearance="outline">
            <mat-label>Step Config (JSON)</mat-label>
            <textarea matInput rows="3" [(ngModel)]="newStepConfig"></textarea>
          </mat-form-field>

          <button mat-stroked-button color="primary" (click)="addStep()">
            <mat-icon>add</mat-icon>
            Add Step
          </button>

          @for (step of steps(); track $index) {
            <div class="step-item">
              <span>{{ $index + 1 }}. {{ step.label }}</span>
              <button mat-icon-button (click)="removeStep($index)"><mat-icon>delete</mat-icon></button>
            </div>
          }
        </mat-card-content>
      </mat-card>

      <mat-card appearance="outlined">
        <mat-card-header><mat-card-title>Transformed Preview</mat-card-title></mat-card-header>
        <mat-card-content>
          @if (previewResult()) {
            <div class="table-wrap">
              <table class="preview-table">
                <thead>
                  <tr>
                    @for (col of previewResult()!.columns; track col) {
                      <th>{{ col }}</th>
                    }
                  </tr>
                </thead>
                <tbody>
                  @for (row of previewResult()!.rows; track $index) {
                    <tr>
                      @for (col of previewResult()!.columns; track col) {
                        <td>{{ row[col] }}</td>
                      }
                    </tr>
                  }
                </tbody>
              </table>
            </div>
          } @else {
            <p class="empty">Add transformation steps and click Preview Pipeline.</p>
          }
        </mat-card-content>
      </mat-card>
    </div>
  `,
  styles: [`
    .header { display: flex; justify-content: space-between; align-items: center; margin-bottom: 1.5rem; }
    .actions { display: flex; gap: 0.75rem; }
    .designer-grid { display: grid; grid-template-columns: 1fr 1.6fr; gap: 1rem; }
    .form-col { display: flex; flex-direction: column; gap: 0.75rem; padding-top: 0.75rem; }
    .step-item { display: flex; justify-content: space-between; align-items: center; padding: 0.25rem 0.5rem; background: #f8fafc; border-radius: 4px; }
    .table-wrap { overflow-x: auto; }
    .preview-table { width: 100%; border-collapse: collapse; font-size: 0.875rem; }
    .preview-table th, .preview-table td { border: 1px solid #e2e8f0; padding: 0.5rem; text-align: left; }
    .preview-table th { background: #f8fafc; font-weight: 600; }
    .empty { color: #64748b; padding: 1rem 0; }
    @media (max-width: 900px) { .designer-grid { grid-template-columns: 1fr; } }
  `]
})
export class TransformationsComponent implements OnInit {
  private readonly dataApi = inject(DataApiService);

  readonly datasets = signal<DatasetDto[]>([]);
  readonly steps = signal<PipelineStep[]>([]);
  readonly previewResult = signal<{ columns: string[]; rows: Record<string, unknown>[]; totalRows: number } | null>(null);

  readonly operators = [
    { type: 1, label: 'Pivot' },
    { type: 2, label: 'Unpivot' },
    { type: 3, label: 'Grouping' },
    { type: 4, label: 'Ranking' },
    { type: 5, label: 'Filtering' },
    { type: 6, label: 'Sorting' },
    { type: 7, label: 'Aggregation' },
    { type: 8, label: 'Multi-Join' },
    { type: 9, label: 'Calculated Column' },
    { type: 10, label: 'Data Mapping' }
  ];

  selectedDatasetId = '';
  pipelineName = '';
  newStepType = 5;
  newStepConfig = '{"column":"visitType","operator":"eq","value":"Inpatient"}';

  ngOnInit(): void {
    this.dataApi.getDatasets().subscribe({
      next: (res) => {
        if (res.success && res.data) this.datasets.set(res.data);
      }
    });
  }

  addStep(): void {
    const op = this.operators.find(o => o.type === this.newStepType);
    if (!op) return;
    this.steps.update(list => [...list, { type: op.type, label: op.label, configJson: this.newStepConfig }]);
  }

  removeStep(index: number): void {
    this.steps.update(list => list.filter((_, i) => i !== index));
  }

  preview(): void {
    const payload = this.steps().map(s => ({ type: s.type, config: JSON.parse(s.configJson) }));
    this.dataApi.previewTransformationPipeline(this.selectedDatasetId, payload).subscribe({
      next: (res) => {
        if (res.success && res.data) this.previewResult.set(res.data);
      }
    });
  }

  save(): void {
    const payload = this.steps().map(s => ({ type: s.type, config: JSON.parse(s.configJson) }));
    this.dataApi.saveTransformationPipeline(this.selectedDatasetId, this.pipelineName, payload).subscribe();
  }
}
