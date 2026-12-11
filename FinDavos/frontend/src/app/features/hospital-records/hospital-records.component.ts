import { Component, OnInit, inject, signal } from '@angular/core';
import { CurrencyPipe, DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatTabsModule } from '@angular/material/tabs';
import {
  DoctorRecordDto,
  HospitalApiService,
  HospitalRecordDto,
  HospitalSummaryDto,
  MedicalRecordDto
} from '../../core/services/hospital-api.service';

@Component({
  selector: 'app-hospital-records',
  standalone: true,
  imports: [
    CurrencyPipe,
    DatePipe,
    FormsModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatTabsModule
  ],
  template: `
    <div class="header">
      <div>
        <h1>Hospitals &amp; Patient Care</h1>
        <p class="subtitle">Manage hospital facilities, clinical teams, and patient encounters</p>
      </div>
      <button mat-flat-button color="primary" (click)="loadSampleData()">
        <mat-icon>medical_services</mat-icon>
        Refresh Demo Hospital Data
      </button>
    </div>

    <div class="demo-notice">
      <mat-icon>info</mat-icon>
      <span>Demo environment: patient names and encounter details are synthetic, not real patient records.</span>
    </div>

    @if (errorMessage()) {
      <div class="error-banner">
        <mat-icon>error_outline</mat-icon>
        <span>{{ errorMessage() }}</span>
      </div>
    }

    @if (summary()) {
      <div class="kpi-grid">
        <mat-card appearance="outlined">
          <mat-card-content class="kpi">
            <mat-icon color="primary">local_hospital</mat-icon>
            <div>
              <div class="kpi-val">{{ summary()!.totalHospitals }}</div>
              <div class="kpi-lbl">Hospitals</div>
            </div>
          </mat-card-content>
        </mat-card>
        <mat-card appearance="outlined">
          <mat-card-content class="kpi">
            <mat-icon color="primary">stethoscope</mat-icon>
            <div>
              <div class="kpi-val">{{ summary()!.totalDoctors }}</div>
              <div class="kpi-lbl">Doctors</div>
            </div>
          </mat-card-content>
        </mat-card>
        <mat-card appearance="outlined">
          <mat-card-content class="kpi">
            <mat-icon color="primary">assignment</mat-icon>
            <div>
              <div class="kpi-val">{{ summary()!.totalMedicalRecords }}</div>
              <div class="kpi-lbl">Medical Records</div>
            </div>
          </mat-card-content>
        </mat-card>
        <mat-card appearance="outlined">
          <mat-card-content class="kpi">
            <mat-icon color="primary">hotel</mat-icon>
            <div>
              <div class="kpi-val">{{ summary()!.occupiedBeds }} / {{ summary()!.totalBeds }}</div>
              <div class="kpi-lbl">Bed Occupancy</div>
            </div>
          </mat-card-content>
        </mat-card>
        <mat-card appearance="outlined">
          <mat-card-content class="kpi">
            <mat-icon color="primary">payments</mat-icon>
            <div>
              <div class="kpi-val">{{ summary()!.totalBillingRevenue | currency:'INR':'symbol':'1.0-0' }}</div>
              <div class="kpi-lbl">Patient Charges</div>
            </div>
          </mat-card-content>
        </mat-card>
      </div>
    }

    <mat-tab-group>
      <mat-tab label="Hospital Records">
        <mat-card appearance="outlined" class="tab-card">
          <div class="form-row">
            <mat-form-field appearance="outline" subscriptSizing="dynamic">
              <mat-label>Select Hospital</mat-label>
              <mat-select [(ngModel)]="filterHospitalId">
                <mat-option value="">All Hospitals</mat-option>
                @for (h of hospitals(); track h.id) {
                  <mat-option [value]="h.id">{{ h.name }}</mat-option>
                }
              </mat-select>
            </mat-form-field>
            <mat-form-field appearance="outline" subscriptSizing="dynamic">
              <mat-label>Hospital Name</mat-label>
              <input matInput [(ngModel)]="newHospital.name" placeholder="e.g. CityCare Multispecialty Hospital" />
            </mat-form-field>
            <mat-form-field appearance="outline" subscriptSizing="dynamic">
              <mat-label>City</mat-label>
              <mat-select [(ngModel)]="newHospital.city">
                @for (c of cities; track c) {
                  <mat-option [value]="c">{{ c }}</mat-option>
                }
              </mat-select>
            </mat-form-field>
            <mat-form-field appearance="outline" subscriptSizing="dynamic">
              <mat-label>Department</mat-label>
              <mat-select [(ngModel)]="newHospital.department">
                @for (dep of departments; track dep) {
                  <mat-option [value]="dep">{{ dep }}</mat-option>
                }
              </mat-select>
            </mat-form-field>
            <mat-form-field appearance="outline" subscriptSizing="dynamic">
              <mat-label>Total Beds</mat-label>
              <input matInput type="number" [(ngModel)]="newHospital.totalBeds" />
            </mat-form-field>
            <button mat-flat-button color="primary" (click)="addHospital()" [disabled]="!newHospital.name.trim()">
              Add Hospital
            </button>
          </div>

          <div class="table-wrap">
            <table class="preview-table">
              <thead>
                <tr>
                  <th>Hospital</th>
                  <th>City</th>
                  <th>Department</th>
                  <th>Occupancy</th>
                  <th>Monthly Operating Cost</th>
                </tr>
              </thead>
              <tbody>
                @for (h of filteredHospitals(); track h.id) {
                  <tr>
                    <td>{{ h.name }}</td>
                    <td>{{ h.city }}</td>
                    <td>{{ h.department }}</td>
                    <td>{{ h.occupiedBeds }} / {{ h.totalBeds }}</td>
                    <td>{{ h.monthlyOperatingCost | currency:'INR':'symbol':'1.0-0' }}</td>
                  </tr>
                }
              </tbody>
            </table>
          </div>
        </mat-card>
      </mat-tab>

      <mat-tab label="Doctors Records">
        <mat-card appearance="outlined" class="tab-card">
          <div class="form-row">
            <mat-form-field appearance="outline" subscriptSizing="dynamic">
              <mat-label>Hospital</mat-label>
              <mat-select [(ngModel)]="newDoctor.hospitalRecordId">
                @for (h of hospitals(); track h.id) {
                  <mat-option [value]="h.id">{{ h.name }}</mat-option>
                }
              </mat-select>
            </mat-form-field>
            <mat-form-field appearance="outline" subscriptSizing="dynamic">
              <mat-label>License No</mat-label>
              <input matInput [(ngModel)]="newDoctor.licenseNumber" placeholder="REG-DEMO-1001" />
            </mat-form-field>
            <mat-form-field appearance="outline" subscriptSizing="dynamic">
              <mat-label>Doctor Name</mat-label>
              <input matInput [(ngModel)]="newDoctor.fullName" />
            </mat-form-field>
            <mat-form-field appearance="outline" subscriptSizing="dynamic">
              <mat-label>Specialization</mat-label>
              <mat-select [(ngModel)]="newDoctor.specialization">
                @for (specialty of specializations; track specialty) {
                  <mat-option [value]="specialty">{{ specialty }}</mat-option>
                }
              </mat-select>
            </mat-form-field>
            <mat-form-field appearance="outline" subscriptSizing="dynamic">
              <mat-label>Department</mat-label>
              <mat-select [(ngModel)]="newDoctor.department">
                @for (department of departments; track department) {
                  <mat-option [value]="department">{{ department }}</mat-option>
                }
              </mat-select>
            </mat-form-field>
            <button mat-flat-button color="primary" (click)="addDoctor()" [disabled]="!newDoctor.hospitalRecordId || !newDoctor.fullName.trim()">
              Add Doctor
            </button>
          </div>

          <div class="table-wrap">
            <table class="preview-table">
              <thead>
                <tr>
                  <th>License</th>
                  <th>Doctor</th>
                  <th>Hospital</th>
                  <th>Specialization</th>
                  <th>Department</th>
                  <th>Consultations</th>
                  <th>Duty</th>
                </tr>
              </thead>
              <tbody>
                @for (d of doctors(); track d.id) {
                  <tr>
                    <td>{{ d.licenseNumber }}</td>
                    <td>{{ d.fullName }}</td>
                    <td>{{ d.hospitalName }}</td>
                    <td>{{ d.specialization }}</td>
                    <td>{{ d.department }}</td>
                    <td>{{ d.consultationsCount }}</td>
                    <td>{{ d.isOnDuty ? 'On Duty' : 'Off Duty' }}</td>
                  </tr>
                }
              </tbody>
            </table>
          </div>
        </mat-card>
      </mat-tab>

      <mat-tab label="Medical & Patient Records">
        <mat-card appearance="outlined" class="tab-card">
          <div class="form-row">
            <mat-form-field appearance="outline" subscriptSizing="dynamic">
              <mat-label>Filter by Hospital</mat-label>
              <mat-select [(ngModel)]="filterHospitalId" (selectionChange)="filterDoctorId = ''; filterPatientId = ''">
                <mat-option value="">All Hospitals</mat-option>
                @for (h of hospitals(); track h.id) {
                  <mat-option [value]="h.id">{{ h.name }}</mat-option>
                }
              </mat-select>
            </mat-form-field>
            <mat-form-field appearance="outline" subscriptSizing="dynamic">
              <mat-label>Filter by Doctor</mat-label>
              <mat-select [(ngModel)]="filterDoctorId" (selectionChange)="filterPatientId = ''">
                <mat-option value="">All Doctors</mat-option>
                @for (d of doctors(); track d.id) {
                  @if (!filterHospitalId || d.hospitalRecordId === filterHospitalId) {
                    <mat-option [value]="d.id">{{ d.fullName }}</mat-option>
                  }
                }
              </mat-select>
            </mat-form-field>
            <mat-form-field appearance="outline" subscriptSizing="dynamic">
              <mat-label>Filter by Patient</mat-label>
              <mat-select [(ngModel)]="filterPatientId">
                <mat-option value="">All Patients</mat-option>
                @for (r of filterableMedicalRecords(); track r.id) {
                  <mat-option [value]="r.id">{{ r.patientMrn }} – {{ r.patientName }}</mat-option>
                }
              </mat-select>
            </mat-form-field>
          </div>

          <div class="form-row">
            <mat-form-field appearance="outline" subscriptSizing="dynamic">
              <mat-label>Hospital</mat-label>
              <mat-select [(ngModel)]="newRecord.hospitalRecordId" (selectionChange)="newRecord.doctorRecordId = ''">
                @for (h of hospitals(); track h.id) {
                  <mat-option [value]="h.id">{{ h.name }}</mat-option>
                }
              </mat-select>
            </mat-form-field>
            <mat-form-field appearance="outline" subscriptSizing="dynamic">
              <mat-label>Doctor</mat-label>
              <mat-select [(ngModel)]="newRecord.doctorRecordId">
                @for (d of doctorsForHospital(newRecord.hospitalRecordId); track d.id) {
                  <mat-option [value]="d.id">{{ d.fullName }} — {{ d.specialization }}</mat-option>
                }
              </mat-select>
            </mat-form-field>
            <mat-form-field appearance="outline" subscriptSizing="dynamic">
              <mat-label>MRN</mat-label>
              <input matInput [(ngModel)]="newRecord.patientMrn" placeholder="MRN-DEMO-019" />
            </mat-form-field>
            <mat-form-field appearance="outline" subscriptSizing="dynamic">
              <mat-label>Patient Name</mat-label>
              <input matInput [(ngModel)]="newRecord.patientName" />
            </mat-form-field>
            <mat-form-field appearance="outline" subscriptSizing="dynamic">
              <mat-label>Diagnosis</mat-label>
              <input matInput [(ngModel)]="newRecord.diagnosis" />
            </mat-form-field>
            <mat-form-field appearance="outline" subscriptSizing="dynamic">
              <mat-label>Visit Type</mat-label>
              <mat-select [(ngModel)]="newRecord.visitType">
                <mat-option value="Inpatient">IPD (Inpatient)</mat-option>
                <mat-option value="Outpatient">OPD (Outpatient)</mat-option>
                <mat-option value="Emergency">Emergency</mat-option>
              </mat-select>
            </mat-form-field>
            <mat-form-field appearance="outline" subscriptSizing="dynamic">
              <mat-label>Status</mat-label>
              <mat-select [(ngModel)]="newRecord.status">
                <mat-option value="Active">Active (Admitted)</mat-option>
                <mat-option value="UnderObservation">Under Observation</mat-option>
                <mat-option value="Discharged">Discharged</mat-option>
              </mat-select>
            </mat-form-field>
            <mat-form-field appearance="outline" subscriptSizing="dynamic">
              <mat-label>Patient Charges (INR)</mat-label>
              <input matInput type="number" [(ngModel)]="newRecord.billingAmount" />
            </mat-form-field>
            <button mat-flat-button color="primary" (click)="addMedicalRecord()" [disabled]="!newRecord.hospitalRecordId || !newRecord.patientName.trim()">
              Add Patient Encounter
            </button>
          </div>

          <div class="table-wrap">
            <table class="preview-table">
              <thead>
                <tr>
                  <th>MRN</th>
                  <th>Patient</th>
                  <th>Hospital</th>
                  <th>Doctor</th>
                  <th>Diagnosis</th>
                  <th>Treatment</th>
                  <th>Visit</th>
                  <th>Patient Charges</th>
                  <th>Status</th>
                  <th>Admitted</th>
                </tr>
              </thead>
              <tbody>
                @for (r of filteredMedicalRecords(); track r.id) {
                  <tr>
                    <td>{{ r.patientMrn }}</td>
                    <td>{{ r.patientName }}</td>
                    <td>{{ r.hospitalName }}</td>
                    <td>{{ r.doctorName || '-' }}</td>
                    <td>{{ r.diagnosis }}</td>
                    <td>{{ r.treatmentPlan }}</td>
                    <td>{{ r.visitType }}</td>
                    <td>{{ r.billingAmount | currency:'INR':'symbol':'1.0-0' }}</td>
                    <td>{{ r.status }}</td>
                    <td>{{ r.admittedAt | date:'short' }}</td>
                  </tr>
                }
              </tbody>
            </table>
          </div>
        </mat-card>
      </mat-tab>
    </mat-tab-group>
  `,
  styles: [`
    .header { display: flex; flex-wrap: wrap; justify-content: space-between; align-items: center; gap: 1rem; margin-bottom: 1.5rem; }
    .subtitle { color: var(--fd-muted); margin-top: 0.25rem; }
    .demo-notice {
      display: flex;
      align-items: center;
      gap: 0.6rem;
      margin-bottom: 1rem;
      padding: 0.75rem 1rem;
      border: 1px solid #bae6fd;
      border-radius: 8px;
      background: #f0f9ff;
      color: #075985;
    }
    .kpi-grid { display: grid; grid-template-columns: repeat(auto-fit, minmax(190px, 1fr)); gap: 1rem; margin-bottom: 1.5rem; }
    .kpi { display: flex; align-items: center; gap: 0.85rem; padding: 1rem !important; }
    .kpi-val { font-size: 1.4rem; font-weight: 700; }
    .kpi-lbl { font-size: 0.8rem; color: var(--fd-muted); }
    .tab-card { margin-top: 1rem; padding: 1rem; }
    .form-row { display: flex; flex-wrap: wrap; gap: 0.75rem; align-items: center; margin-bottom: 1rem; }
    .table-wrap { overflow-x: auto; }
    .preview-table { width: 100%; border-collapse: collapse; font-size: 0.875rem; }
    .preview-table th, .preview-table td { border: 1px solid var(--fd-border); padding: 0.5rem 0.65rem; text-align: left; }
    .error-banner {
      display: flex;
      align-items: center;
      gap: 0.5rem;
      padding: 0.75rem 1rem;
      margin-bottom: 1rem;
      border-radius: 8px;
      background: #fef2f2;
      color: #b91c1c;
      border: 1px solid #fecaca;
    }
  `]
})
export class HospitalRecordsComponent implements OnInit {
  private readonly api = inject(HospitalApiService);

  readonly summary = signal<HospitalSummaryDto | null>(null);
  readonly hospitals = signal<HospitalRecordDto[]>([]);
  readonly doctors = signal<DoctorRecordDto[]>([]);
  readonly medicalRecords = signal<MedicalRecordDto[]>([]);
  readonly errorMessage = signal<string | null>(null);

  readonly cities = [
    'Ahmedabad', 'Bengaluru', 'Chennai', 'Delhi', 'Hyderabad', 'Jaipur', 'Kochi',
    'Kolkata', 'Lucknow', 'Mumbai', 'Pune'
  ];
  readonly departments = [
    'Cardiology',
    'Emergency & Trauma',
    'General Medicine',
    'General Medicine & Emergency',
    'General Surgery',
    'Neurology & Neurosurgery',
    'Oncology',
    'Oncology & Neurosciences',
    'Orthopedics',
    'Orthopedics & General Surgery',
    'Pediatrics',
    'Pediatrics & Neonatal Care',
    "Pediatrics & Women's Health",
    'Radiology & Imaging',
    'Obstetrics & Gynecology',
    "Women's Health",
    'Cardiology & Cardiac Surgery',
    'Intensive Care',
    'Laboratory Medicine',
    'Pharmacy',
    'Pulmonology',
    'Nephrology'
  ];
  readonly specializations = [
    'Cardiology',
    'Emergency Medicine',
    'Internal Medicine',
    'General Surgery',
    'Neurosurgery',
    'Medical Oncology',
    'Pediatric Critical Care',
    'Obstetrics & Gynecology',
    'Cardiothoracic Surgery',
    'Orthopedic Surgery',
    'Trauma Surgery',
    'Radiology',
    'Pulmonology',
    'Nephrology'
  ];

  filterHospitalId = '';
  filterDoctorId = '';
  filterPatientId = '';

  filteredHospitals(): HospitalRecordDto[] {
    return this.filterHospitalId
      ? this.hospitals().filter(h => h.id === this.filterHospitalId)
      : this.hospitals();
  }

  filteredMedicalRecords(): MedicalRecordDto[] {
    return this.medicalRecords().filter(r =>
      (!this.filterHospitalId || r.hospitalRecordId === this.filterHospitalId) &&
      (!this.filterDoctorId || r.doctorRecordId === this.filterDoctorId) &&
      (!this.filterPatientId || r.id === this.filterPatientId)
    );
  }

  filterableMedicalRecords(): MedicalRecordDto[] {
    return this.medicalRecords().filter(r =>
      (!this.filterHospitalId || r.hospitalRecordId === this.filterHospitalId) &&
      (!this.filterDoctorId || r.doctorRecordId === this.filterDoctorId)
    );
  }

  doctorsForHospital(hospitalId: string): DoctorRecordDto[] {
    return hospitalId
      ? this.doctors().filter(doctor => doctor.hospitalRecordId === hospitalId)
      : this.doctors();
  }

  newHospital = {
    hospitalCode: '',
    name: '',
    city: 'Mumbai',
    department: 'General Medicine',
    totalBeds: 300,
    occupiedBeds: 0,
    monthlyOperatingCost: 1500000
  };

  newDoctor = {
    hospitalRecordId: '',
    licenseNumber: '',
    fullName: '',
    specialization: 'Internal Medicine',
    department: 'Cardiology',
    consultationsCount: 0,
    isOnDuty: true
  };

  newRecord = {
    hospitalRecordId: '',
    doctorRecordId: '',
    patientMrn: '',
    patientName: '',
    diagnosis: '',
    treatmentPlan: 'Clinical assessment and care plan',
    visitType: 'Inpatient',
    billingAmount: 25000,
    status: 'Active'
  };

  ngOnInit(): void {
    this.loadAll();
  }

  loadAll(): void {
    this.errorMessage.set(null);
    const onError = (err: { status?: number }) => {
      if (err.status === 404) {
        this.errorMessage.set('Hospital records API was not found. Check that the Reporting API and Gateway are running.');
      } else if (err.status === 401) {
        this.errorMessage.set('Unauthorized (401). Please sign in again on /login.');
      }
    };

    this.api.getSummary().subscribe({ next: r => r.success && r.data && this.summary.set(r.data), error: onError });
    this.api.getHospitals().subscribe({ next: r => r.success && r.data && this.hospitals.set(r.data), error: onError });
    this.api.getDoctors().subscribe({ next: r => r.success && r.data && this.doctors.set(r.data), error: onError });
    this.api.getMedicalRecords().subscribe({ next: r => r.success && r.data && this.medicalRecords.set(r.data), error: onError });
  }

  loadSampleData(): void {
    this.api.seedSampleData().subscribe(() => this.loadAll());
  }

  addHospital(): void {
    this.api.createHospital(this.newHospital).subscribe(() => {
      this.newHospital.hospitalCode = '';
      this.newHospital.name = '';
      this.loadAll();
    });
  }

  addDoctor(): void {
    this.api.createDoctor(this.newDoctor).subscribe(() => {
      this.newDoctor.licenseNumber = '';
      this.newDoctor.fullName = '';
      this.loadAll();
    });
  }

  addMedicalRecord(): void {
    this.api.createMedicalRecord({
      ...this.newRecord,
      doctorRecordId: this.newRecord.doctorRecordId || undefined
    }).subscribe(() => {
      this.newRecord.patientMrn = '';
      this.newRecord.patientName = '';
      this.newRecord.diagnosis = '';
      this.loadAll();
    });
  }
}
