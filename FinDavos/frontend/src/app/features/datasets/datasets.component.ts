import { Component, OnInit, inject, signal } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatChipsModule } from '@angular/material/chips';
import { MatIconModule } from '@angular/material/icon';
import { MatListModule } from '@angular/material/list';
import { DataApiService } from '../../core/services/data-api.service';
import { DatasetDto, DatasetPreviewDto } from '../../core/models/data.model';

@Component({
  selector: 'app-datasets',
  standalone: true,
  imports: [MatCardModule, MatButtonModule, MatIconModule, MatListModule, MatChipsModule],
  template: `
    <div class="header">
      <h1>Dataset Management</h1>
      <label class="upload-btn">
        <input type="file" accept=".csv,.xlsx" hidden (change)="onFileSelected($event)" />
        <button mat-flat-button color="primary" type="button">
          <mat-icon>upload_file</mat-icon>
          Upload CSV / Excel
        </button>
      </label>
    </div>

    <div class="grid">
      <mat-card appearance="outlined">
        <mat-card-header>
          <mat-card-title>Available Datasets</mat-card-title>
        </mat-card-header>
        <mat-card-content>
          <mat-nav-list>
            @for (ds of datasets(); track ds.id) {
              <a mat-list-item (click)="selectDataset(ds)">
                <mat-icon matListItemIcon>table_chart</mat-icon>
                <span matListItemTitle>{{ ds.name }}</span>
                <span matListItemLine>{{ ds.rowCount }} rows · {{ ds.columns.length }} columns</span>
              </a>
            }
          </mat-nav-list>
        </mat-card-content>
      </mat-card>

      <mat-card appearance="outlined">
        <mat-card-header>
          <mat-card-title>{{ preview()?.name ?? 'Dataset Preview' }}</mat-card-title>
        </mat-card-header>
        <mat-card-content>
          @if (preview()) {
            <div class="schema-chips">
              @for (col of preview()!.columns; track col.columnName) {
                <mat-chip>{{ col.columnName }} ({{ col.dataType }})</mat-chip>
              }
            </div>
            <div class="table-wrap">
              <table class="preview-table">
                <thead>
                  <tr>
                    @for (col of preview()!.columns; track col.columnName) {
                      <th>{{ col.columnName }}</th>
                    }
                  </tr>
                </thead>
                <tbody>
                  @for (row of preview()!.rows; track $index) {
                    <tr>
                      @for (col of preview()!.columns; track col.columnName) {
                        <td>{{ row[col.columnName] }}</td>
                      }
                    </tr>
                  }
                </tbody>
              </table>
            </div>
          } @else {
            <p class="empty">Select a dataset to inspect its schema and preview rows.</p>
          }
        </mat-card-content>
      </mat-card>
    </div>
  `,
  styles: [`
    .header { display: flex; justify-content: space-between; align-items: center; margin-bottom: 1.5rem; }
    .grid { display: grid; grid-template-columns: 1fr 2fr; gap: 1rem; }
    .schema-chips { display: flex; flex-wrap: wrap; gap: 0.5rem; margin-bottom: 1rem; }
    .table-wrap { overflow-x: auto; }
    .preview-table { width: 100%; border-collapse: collapse; font-size: 0.875rem; }
    .preview-table th, .preview-table td { border: 1px solid #e2e8f0; padding: 0.5rem; text-align: left; }
    .preview-table th { background: #f8fafc; font-weight: 600; }
    .empty { color: #64748b; padding: 1rem 0; }
    @media (max-width: 900px) { .grid { grid-template-columns: 1fr; } }
  `]
})
export class DatasetsComponent implements OnInit {
  private readonly dataApi = inject(DataApiService);
  readonly datasets = signal<DatasetDto[]>([]);
  readonly preview = signal<DatasetPreviewDto | null>(null);

  ngOnInit(): void {
    this.loadDatasets();
  }

  loadDatasets(): void {
    this.dataApi.getDatasets().subscribe({
      next: (res) => {
        if (res.success && res.data) {
          this.datasets.set(res.data);
        }
      }
    });
  }

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];
    if (!file) return;

    this.dataApi.uploadDataset(file).subscribe({
      next: () => this.loadDatasets()
    });
  }

  selectDataset(ds: DatasetDto): void {
    this.dataApi.previewDataset(ds.id).subscribe({
      next: (res) => {
        if (res.success && res.data) {
          this.preview.set(res.data);
        }
      }
    });
  }
}
