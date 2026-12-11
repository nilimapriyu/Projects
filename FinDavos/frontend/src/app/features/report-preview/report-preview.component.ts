import { AfterViewInit, Component, ElementRef, OnDestroy, OnInit, ViewChildren, QueryList, inject, signal } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { Chart, registerables } from 'chart.js';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { ReportingApiService } from '../../core/services/reporting-api.service';
import { ReportPreviewDto, ReportWidgetConfig } from '../../core/models/reporting.model';

Chart.register(...registerables);

@Component({
  selector: 'app-report-preview',
  standalone: true,
  imports: [MatCardModule, MatButtonModule, MatIconModule],
  template: `
    <div class="header">
      <h1>{{ preview()?.title ?? 'Report Preview' }}</h1>
      <div class="actions">
        <button mat-stroked-button (click)="exportFile(1)" [disabled]="!preview()">
          <mat-icon>picture_as_pdf</mat-icon>
          Export PDF
        </button>
        <button mat-flat-button color="primary" (click)="exportFile(2)" [disabled]="!preview()">
          <mat-icon>table_view</mat-icon>
          Export Excel
        </button>
      </div>
    </div>

    <div class="widgets-grid">
      @for (w of widgets(); track w.id) {
        <mat-card appearance="outlined">
          <mat-card-header><mat-card-title>{{ w.title }}</mat-card-title></mat-card-header>
          <mat-card-content>
            @if (w.type === 'table' && preview()) {
              <div class="table-wrap">
                <table class="preview-table">
                  <thead>
                    <tr>
                      @for (col of preview()!.columns; track col) {
                        <th>{{ col }}</th>
                      }
                    </tr>
                  </thead>
                  <tbody>
                    @for (row of preview()!.rows; track $index) {
                      <tr>
                        @for (col of preview()!.columns; track col) {
                          <td>{{ row[col] }}</td>
                        }
                      </tr>
                    }
                  </tbody>
                </table>
              </div>
            } @else if (w.type === 'kpi') {
              <div class="kpi-total">{{ computeKpi(w) }}</div>
            } @else {
              <canvas #chartCanvas [attr.data-widget-id]="w.id" height="140"></canvas>
            }
          </mat-card-content>
        </mat-card>
      }
    </div>
  `,
  styles: [`
    .header { display: flex; justify-content: space-between; align-items: center; margin-bottom: 1.5rem; }
    .actions { display: flex; gap: 0.75rem; }
    .widgets-grid { display: grid; grid-template-columns: repeat(auto-fit, minmax(380px, 1fr)); gap: 1rem; }
    .table-wrap { overflow-x: auto; }
    .preview-table { width: 100%; border-collapse: collapse; font-size: 0.875rem; }
    .preview-table th, .preview-table td { border: 1px solid #e2e8f0; padding: 0.5rem; text-align: left; }
    .kpi-total { font-size: 2rem; font-weight: 700; color: #0f172a; padding: 1rem 0; }
  `]
})
export class ReportPreviewComponent implements OnInit, AfterViewInit, OnDestroy {
  private readonly route = inject(ActivatedRoute);
  private readonly reportingApi = inject(ReportingApiService);

  @ViewChildren('chartCanvas') canvases!: QueryList<ElementRef<HTMLCanvasElement>>;

  readonly preview = signal<ReportPreviewDto | null>(null);
  readonly widgets = signal<ReportWidgetConfig[]>([]);
  private charts: Chart[] = [];

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (!id) return;

    this.reportingApi.previewReport(id).subscribe(res => {
      if (res.success && res.data) {
        this.preview.set(res.data);
        const parsed = JSON.parse(res.data.layoutJson || '{}');
        this.widgets.set(parsed.widgets ?? []);
        setTimeout(() => this.renderCharts(), 0);
      }
    });
  }

  ngAfterViewInit(): void {
    this.canvases.changes.subscribe(() => this.renderCharts());
  }

  computeKpi(w: ReportWidgetConfig): number {
    const rows = this.preview()?.rows ?? [];
    const col = w.valueColumn ?? 'PatientCount';
    return rows.reduce((sum, r) => sum + (Number(r[col]) || 0), 0);
  }

  exportFile(format: 1 | 2): void {
    const reportId = this.preview()?.reportId;
    if (!reportId) return;

    this.reportingApi.exportReport(reportId, format).subscribe(blob => {
      const url = URL.createObjectURL(blob);
      const a = document.createElement('a');
      a.href = url;
      a.download = format === 1 ? 'hospital-report.pdf' : 'hospital-report.xlsx';
      a.click();
      URL.revokeObjectURL(url);
    });
  }

  private renderCharts(): void {
    this.charts.forEach(c => c.destroy());
    this.charts = [];

    const data = this.preview();
    if (!data || !this.canvases) return;

    this.canvases.forEach(canvasRef => {
      const widgetId = canvasRef.nativeElement.getAttribute('data-widget-id');
      const widget = this.widgets().find(w => w.id === widgetId);
      if (!widget || widget.type === 'table' || widget.type === 'kpi') return;

      const labelCol = widget.labelColumn ?? data.columns[0];
      const valueCol = widget.valueColumn ?? data.columns[1];

      const labels = data.rows.map(r => String(r[labelCol] ?? ''));
      const values = data.rows.map(r => Number(r[valueCol]) || 0);

      const chart = new Chart(canvasRef.nativeElement, {
        type: widget.type,
        data: {
          labels,
          datasets: [{ label: widget.title, data: values }]
        }
      });
      this.charts.push(chart);
    });
  }

  ngOnDestroy(): void {
    this.charts.forEach(c => c.destroy());
  }
}
