import {
  AfterViewInit,
  Component,
  ElementRef,
  OnDestroy,
  OnInit,
  ViewChild,
  computed,
  inject,
  signal
} from '@angular/core';
import { CurrencyPipe, DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Chart, registerables } from 'chart.js';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatSelectModule } from '@angular/material/select';
import { MatTableModule } from '@angular/material/table';
import { ReportingApiService } from '../../core/services/reporting-api.service';
import {
  DoctorRecordDto,
  HospitalApiService,
  HospitalRecordDto,
  MedicalRecordDto
} from '../../core/services/hospital-api.service';
import { DashboardMetricsDto } from '../../core/models/reporting.model';

Chart.register(...registerables);

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [
    CurrencyPipe,
    DatePipe,
    FormsModule,
    MatCardModule,
    MatFormFieldModule,
    MatIconModule,
    MatSelectModule,
    MatTableModule
  ],
  template: `
    <div class="dashboard-header">
      <div>
        <h1>Hospital Operations Dashboard</h1>
        <p class="subtitle">Hospital capacity, patient visits, clinical teams, admissions, and patient billing</p>
      </div>
      <div class="filters">
        <mat-form-field appearance="outline" subscriptSizing="dynamic">
          <mat-label>Hospital</mat-label>
          <mat-select [ngModel]="selectedHospitalId()" (ngModelChange)="onHospitalChange($event)">
            <mat-option value="">All Hospitals</mat-option>
            @for (h of hospitals(); track h.id) {
              <mat-option [value]="h.id">{{ h.name }}</mat-option>
            }
          </mat-select>
        </mat-form-field>

        <mat-form-field appearance="outline" subscriptSizing="dynamic">
          <mat-label>Doctor</mat-label>
          <mat-select [ngModel]="selectedDoctorId()" (ngModelChange)="onDoctorChange($event)">
            <mat-option value="">All Doctors</mat-option>
            @for (d of filteredDoctors(); track d.id) {
              <mat-option [value]="d.id">{{ d.fullName }} ({{ d.specialization }})</mat-option>
            }
          </mat-select>
        </mat-form-field>

        <mat-form-field appearance="outline" subscriptSizing="dynamic">
          <mat-label>Medical / Patient Record</mat-label>
          <mat-select [ngModel]="selectedPatientId()" (ngModelChange)="onPatientChange($event)">
            <mat-option value="">All Patients</mat-option>
            @for (r of recordsForDropdown(); track r.id) {
              <mat-option [value]="r.id">{{ r.patientMrn }} – {{ r.patientName }}</mat-option>
            }
          </mat-select>
        </mat-form-field>

        <mat-form-field appearance="outline" subscriptSizing="dynamic">
          <mat-label>Visit Type (IPD / OPD)</mat-label>
          <mat-select [ngModel]="selectedVisitType()" (ngModelChange)="onVisitTypeChange($event)">
            <mat-option value="">All Visits</mat-option>
            <mat-option value="Inpatient">IPD (Inpatient)</mat-option>
            <mat-option value="Outpatient">OPD (Outpatient)</mat-option>
            <mat-option value="Emergency">Emergency</mat-option>
          </mat-select>
        </mat-form-field>
      </div>
    </div>

    <div class="kpi-grid">
      <mat-card appearance="outlined">
        <mat-card-content class="kpi-card">
          <mat-icon color="primary">groups</mat-icon>
          <div>
            <div class="kpi-value">{{ filteredRecords().length }}</div>
            <div class="kpi-label">Patient Records ({{ admittedCount() }} Admitted)</div>
          </div>
        </mat-card-content>
      </mat-card>

      <mat-card appearance="outlined">
        <mat-card-content class="kpi-card">
          <mat-icon color="primary">local_hospital</mat-icon>
          <div>
            <div class="kpi-value">{{ ipdCount() }} / {{ opdCount() }}</div>
            <div class="kpi-label">IPD / OPD Patients</div>
          </div>
        </mat-card-content>
      </mat-card>

      <mat-card appearance="outlined">
        <mat-card-content class="kpi-card">
          <mat-icon color="primary">medical_services</mat-icon>
          <div>
            <div class="kpi-value">{{ surgeryCount() }}</div>
            <div class="kpi-label">Surgeries &amp; Procedures</div>
          </div>
        </mat-card-content>
      </mat-card>

      <mat-card appearance="outlined">
        <mat-card-content class="kpi-card">
          <mat-icon color="primary">stethoscope</mat-icon>
          <div>
            <div class="kpi-value">{{ filteredDoctors().length }}</div>
            <div class="kpi-label">Doctors ({{ totalConsultations() }} Consultations)</div>
          </div>
        </mat-card-content>
      </mat-card>

      <mat-card appearance="outlined">
        <mat-card-content class="kpi-card">
          <mat-icon color="primary">hotel</mat-icon>
          <div>
            <div class="kpi-value">{{ occupiedBeds() }} / {{ totalBeds() }}</div>
            <div class="kpi-label">Bed Occupancy</div>
          </div>
        </mat-card-content>
      </mat-card>

      <mat-card appearance="outlined">
        <mat-card-content class="kpi-card">
          <mat-icon color="primary">payments</mat-icon>
          <div>
            <div class="kpi-value">{{ totalBilling() | currency:'INR':'symbol':'1.0-0' }}</div>
            <div class="kpi-label">Patient Billing</div>
          </div>
        </mat-card-content>
      </mat-card>
    </div>

    <div class="charts-grid">
      <mat-card appearance="outlined" class="chart-card">
        <mat-card-header><mat-card-title>IPD / OPD / Emergency Distribution</mat-card-title></mat-card-header>
        <mat-card-content class="chart-wrap">
          <canvas #visitChart></canvas>
        </mat-card-content>
      </mat-card>

      <mat-card appearance="outlined" class="chart-card">
        <mat-card-header><mat-card-title>Patient Admission Status</mat-card-title></mat-card-header>
        <mat-card-content class="chart-wrap">
          <canvas #statusChart></canvas>
        </mat-card-content>
      </mat-card>

      <mat-card appearance="outlined" class="chart-card">
        <mat-card-header><mat-card-title>Doctor Consultations &amp; Clinical Load</mat-card-title></mat-card-header>
        <mat-card-content class="chart-wrap">
          <canvas #doctorChart></canvas>
        </mat-card-content>
      </mat-card>

      <mat-card appearance="outlined" class="chart-card">
        <mat-card-header><mat-card-title>Hospital Bed Occupancy (Occupied vs Available)</mat-card-title></mat-card-header>
        <mat-card-content class="chart-wrap">
          <canvas #bedChart></canvas>
        </mat-card-content>
      </mat-card>
    </div>

    <div class="tables-grid">
      <mat-card appearance="outlined" class="recent-card">
        <mat-card-header>
          <mat-card-title>Patient &amp; Surgery Records</mat-card-title>
        </mat-card-header>
        <mat-card-content>
          @if (filteredRecords().length === 0) {
            <p class="empty-state">No patient records match the selected filters.</p>
          } @else {
            <div class="table-scroll">
              <table class="preview-table">
                <thead>
                  <tr>
                    <th>MRN</th>
                    <th>Patient</th>
                    <th>Visit (IPD/OPD)</th>
                    <th>Diagnosis</th>
                    <th>Treatment / Surgery</th>
                    <th>Doctor</th>
                    <th>Status</th>
                    <th>Billing</th>
                  </tr>
                </thead>
                <tbody>
                  @for (r of filteredRecords(); track r.id) {
                    <tr>
                      <td>{{ r.patientMrn }}</td>
                      <td>{{ r.patientName }}</td>
                      <td>{{ r.visitType }}</td>
                      <td>{{ r.diagnosis }}</td>
                      <td>{{ r.treatmentPlan }}</td>
                      <td>{{ r.doctorName || '-' }}</td>
                      <td>{{ r.status }}</td>
                      <td>{{ r.billingAmount | currency:'INR':'symbol':'1.0-0' }}</td>
                    </tr>
                  }
                </tbody>
              </table>
            </div>
          }
        </mat-card-content>
      </mat-card>

      <mat-card appearance="outlined" class="recent-card">
        <mat-card-header>
          <mat-card-title>Recently Generated Reports</mat-card-title>
        </mat-card-header>
        <mat-card-content>
          @if ((metrics()?.recentExecutions?.length ?? 0) === 0) {
            <p class="empty-state">No report executions recorded yet.</p>
          } @else {
            <table mat-table [dataSource]="metrics()!.recentExecutions" class="full-width">
              <ng-container matColumnDef="reportTitle">
                <th mat-header-cell *matHeaderCellDef>Report</th>
                <td mat-cell *matCellDef="let row">{{ row.reportTitle }}</td>
              </ng-container>
              <ng-container matColumnDef="status">
                <th mat-header-cell *matHeaderCellDef>Status</th>
                <td mat-cell *matCellDef="let row">{{ row.status }}</td>
              </ng-container>
              <ng-container matColumnDef="exportFormat">
                <th mat-header-cell *matHeaderCellDef>Format</th>
                <td mat-cell *matCellDef="let row">{{ row.exportFormat || 'Preview' }}</td>
              </ng-container>
              <ng-container matColumnDef="executedAt">
                <th mat-header-cell *matHeaderCellDef>Executed</th>
                <td mat-cell *matCellDef="let row">{{ row.executedAt | date:'medium' }}</td>
              </ng-container>

              <tr mat-header-row *matHeaderRowDef="displayedColumns"></tr>
              <tr mat-row *matRowDef="let row; columns: displayedColumns;"></tr>
            </table>
          }
        </mat-card-content>
      </mat-card>
    </div>
  `,
  styles: [`
    .dashboard-header {
      display: flex;
      flex-wrap: wrap;
      justify-content: space-between;
      align-items: center;
      gap: 1rem;
      margin-bottom: 1.5rem;
    }
    .subtitle { color: var(--fd-muted); margin-top: 0.25rem; }
    .filters { display: flex; flex-wrap: wrap; gap: 0.75rem; }
    .kpi-grid {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(210px, 1fr));
      gap: 1rem;
      margin-bottom: 1.5rem;
    }
    .kpi-card {
      display: flex;
      align-items: center;
      gap: 1rem;
      padding: 1rem !important;
    }
    .kpi-value { font-size: 1.5rem; font-weight: 700; }
    .kpi-label { color: var(--fd-muted); font-size: 0.82rem; }
    .charts-grid {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(360px, 1fr));
      gap: 1rem;
      margin-bottom: 1.5rem;
    }
    .chart-card { padding: 0.5rem; }
    .chart-wrap { position: relative; height: 260px; padding-top: 0.5rem; }
    .tables-grid { display: flex; flex-direction: column; gap: 1.25rem; }
    .recent-card { padding: 0.5rem; }
    .table-scroll { overflow-x: auto; }
    .preview-table { width: 100%; border-collapse: collapse; font-size: 0.875rem; }
    .preview-table th, .preview-table td { border: 1px solid var(--fd-border); padding: 0.5rem 0.65rem; text-align: left; }
    .full-width { width: 100%; }
    .empty-state { color: var(--fd-muted); padding: 1rem 0; }
  `]
})
export class DashboardComponent implements OnInit, AfterViewInit, OnDestroy {
  private readonly reportingApi = inject(ReportingApiService);
  private readonly hospitalApi = inject(HospitalApiService);

  @ViewChild('visitChart') visitChartRef?: ElementRef<HTMLCanvasElement>;
  @ViewChild('statusChart') statusChartRef?: ElementRef<HTMLCanvasElement>;
  @ViewChild('doctorChart') doctorChartRef?: ElementRef<HTMLCanvasElement>;
  @ViewChild('bedChart') bedChartRef?: ElementRef<HTMLCanvasElement>;

  readonly metrics = signal<DashboardMetricsDto | null>(null);
  readonly hospitals = signal<HospitalRecordDto[]>([]);
  readonly doctors = signal<DoctorRecordDto[]>([]);
  readonly records = signal<MedicalRecordDto[]>([]);

  readonly selectedHospitalId = signal<string>('');
  readonly selectedDoctorId = signal<string>('');
  readonly selectedPatientId = signal<string>('');
  readonly selectedVisitType = signal<string>('');

  readonly displayedColumns = ['reportTitle', 'status', 'exportFormat', 'executedAt'];

  readonly filteredHospitals = computed(() => {
    const hId = this.selectedHospitalId();
    return hId ? this.hospitals().filter(h => h.id === hId) : this.hospitals();
  });

  readonly filteredDoctors = computed(() => {
    const hId = this.selectedHospitalId();
    return hId ? this.doctors().filter(d => d.hospitalRecordId === hId) : this.doctors();
  });

  readonly recordsForDropdown = computed(() => {
    const hId = this.selectedHospitalId();
    const dId = this.selectedDoctorId();
    return this.records().filter(r =>
      (!hId || r.hospitalRecordId === hId) &&
      (!dId || r.doctorRecordId === dId)
    );
  });

  readonly filteredRecords = computed(() => {
    const hId = this.selectedHospitalId();
    const dId = this.selectedDoctorId();
    const pId = this.selectedPatientId();
    const vt = this.selectedVisitType();
    return this.records().filter(r =>
      (!hId || r.hospitalRecordId === hId) &&
      (!dId || r.doctorRecordId === dId) &&
      (!pId || r.id === pId) &&
      (!vt || r.visitType.toLowerCase() === vt.toLowerCase())
    );
  });

  readonly ipdCount = computed(() => this.filteredRecords().filter(r => r.visitType === 'Inpatient').length);
  readonly opdCount = computed(() => this.filteredRecords().filter(r => r.visitType === 'Outpatient').length);
  readonly emergencyCount = computed(() => this.filteredRecords().filter(r => r.visitType === 'Emergency').length);
  readonly admittedCount = computed(() => this.filteredRecords().filter(r => r.status === 'Active' || r.status === 'UnderObservation').length);
  readonly surgeryCount = computed(() =>
    this.filteredRecords().filter(r => /surgery|replacement|discectomy|nailing|angiography|stent/i.test(r.treatmentPlan)).length
  );
  readonly totalConsultations = computed(() => this.filteredDoctors().reduce((s, d) => s + d.consultationsCount, 0));
  readonly totalBeds = computed(() => this.filteredHospitals().reduce((s, h) => s + h.totalBeds, 0));
  readonly occupiedBeds = computed(() => this.filteredHospitals().reduce((s, h) => s + h.occupiedBeds, 0));
  readonly totalBilling = computed(() => this.filteredRecords().reduce((s, r) => s + r.billingAmount, 0));

  private charts: Chart[] = [];

  ngOnInit(): void {
    this.reportingApi.getDashboardMetrics().subscribe({
      next: (res) => res.success && res.data && this.metrics.set(res.data)
    });
    this.hospitalApi.getHospitals().subscribe({
      next: (res) => {
        if (res.success && res.data) {
          this.hospitals.set(res.data);
          this.scheduleRenderCharts();
        }
      }
    });
    this.hospitalApi.getDoctors().subscribe({
      next: (res) => {
        if (res.success && res.data) {
          this.doctors.set(res.data);
          this.scheduleRenderCharts();
        }
      }
    });
    this.hospitalApi.getMedicalRecords().subscribe({
      next: (res) => {
        if (res.success && res.data) {
          this.records.set(res.data);
          this.scheduleRenderCharts();
        }
      }
    });
  }

  ngAfterViewInit(): void {
    this.scheduleRenderCharts();
  }

  onHospitalChange(id: string): void {
    this.selectedHospitalId.set(id);
    this.selectedDoctorId.set('');
    this.selectedPatientId.set('');
    this.scheduleRenderCharts();
  }

  onDoctorChange(id: string): void {
    this.selectedDoctorId.set(id);
    this.selectedPatientId.set('');
    this.scheduleRenderCharts();
  }

  onPatientChange(id: string): void {
    this.selectedPatientId.set(id);
    this.scheduleRenderCharts();
  }

  onVisitTypeChange(vt: string): void {
    this.selectedVisitType.set(vt);
    this.scheduleRenderCharts();
  }

  private scheduleRenderCharts(): void {
    setTimeout(() => this.renderCharts(), 0);
  }

  private renderCharts(): void {
    this.charts.forEach(c => c.destroy());
    this.charts = [];

    if (this.visitChartRef) {
      this.charts.push(new Chart(this.visitChartRef.nativeElement, {
        type: 'doughnut',
        data: {
          labels: ['IPD (Inpatient)', 'OPD (Outpatient)', 'Emergency'],
          datasets: [{
            data: [this.ipdCount(), this.opdCount(), this.emergencyCount()],
            backgroundColor: ['#2563eb', '#10b981', '#ef4444']
          }]
        },
        options: { responsive: true, maintainAspectRatio: false }
      }));
    }

    if (this.statusChartRef) {
      const recs = this.filteredRecords();
      const active = recs.filter(r => r.status === 'Active').length;
      const obs = recs.filter(r => r.status === 'UnderObservation').length;
      const discharged = recs.filter(r => r.status === 'Discharged').length;

      this.charts.push(new Chart(this.statusChartRef.nativeElement, {
        type: 'pie',
        data: {
          labels: ['Admitted (Active)', 'Under Observation', 'Discharged'],
          datasets: [{
            data: [active, obs, discharged],
            backgroundColor: ['#3b82f6', '#f59e0b', '#22c55e']
          }]
        },
        options: { responsive: true, maintainAspectRatio: false }
      }));
    }

    if (this.doctorChartRef) {
      const docs = this.filteredDoctors();
      this.charts.push(new Chart(this.doctorChartRef.nativeElement, {
        type: 'bar',
        data: {
          labels: docs.map(d => d.fullName),
          datasets: [{
            label: 'Consultations',
            data: docs.map(d => d.consultationsCount),
            backgroundColor: '#6366f1'
          }]
        },
        options: { responsive: true, maintainAspectRatio: false }
      }));
    }

    if (this.bedChartRef) {
      const hosps = this.filteredHospitals();
      this.charts.push(new Chart(this.bedChartRef.nativeElement, {
        type: 'bar',
        data: {
          labels: hosps.map(h => h.hospitalCode),
          datasets: [
            { label: 'Occupied Beds', data: hosps.map(h => h.occupiedBeds), backgroundColor: '#f97316' },
            { label: 'Available Beds', data: hosps.map(h => Math.max(0, h.totalBeds - h.occupiedBeds)), backgroundColor: '#14b8a6' }
          ]
        },
        options: {
          responsive: true,
          maintainAspectRatio: false,
          scales: { x: { stacked: true }, y: { stacked: true } }
        }
      }));
    }
  }

  ngOnDestroy(): void {
    this.charts.forEach(c => c.destroy());
  }
}
