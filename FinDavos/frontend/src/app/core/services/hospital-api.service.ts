import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiResponse } from '../models/auth.model';

export interface HospitalRecordDto {
  id: string;
  hospitalCode: string;
  name: string;
  city: string;
  department: string;
  totalBeds: number;
  occupiedBeds: number;
  monthlyOperatingCost: number;
}

export interface DoctorRecordDto {
  id: string;
  hospitalRecordId: string;
  hospitalName: string;
  licenseNumber: string;
  fullName: string;
  specialization: string;
  department: string;
  consultationsCount: number;
  isOnDuty: boolean;
}

export interface MedicalRecordDto {
  id: string;
  hospitalRecordId: string;
  hospitalName: string;
  doctorRecordId?: string;
  doctorName?: string;
  patientMrn: string;
  patientName: string;
  diagnosis: string;
  treatmentPlan: string;
  visitType: string;
  billingAmount: number;
  status: string;
  admittedAt: string;
}

export interface HospitalSummaryDto {
  totalHospitals: number;
  totalDoctors: number;
  totalMedicalRecords: number;
  totalBeds: number;
  occupiedBeds: number;
  totalBillingRevenue: number;
}

@Injectable({ providedIn: 'root' })
export class HospitalApiService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = 'http://localhost:5100/api/hospital';

  getSummary(): Observable<ApiResponse<HospitalSummaryDto>> {
    return this.http.get<ApiResponse<HospitalSummaryDto>>(`${this.baseUrl}/summary`);
  }

  getHospitals(): Observable<ApiResponse<HospitalRecordDto[]>> {
    return this.http.get<ApiResponse<HospitalRecordDto[]>>(`${this.baseUrl}/hospitals`);
  }

  createHospital(payload: Omit<HospitalRecordDto, 'id'>): Observable<ApiResponse<HospitalRecordDto>> {
    return this.http.post<ApiResponse<HospitalRecordDto>>(`${this.baseUrl}/hospitals`, payload);
  }

  getDoctors(hospitalId?: string): Observable<ApiResponse<DoctorRecordDto[]>> {
    const params = hospitalId ? new HttpParams().set('hospitalId', hospitalId) : undefined;
    return this.http.get<ApiResponse<DoctorRecordDto[]>>(`${this.baseUrl}/doctors`, { params });
  }

  createDoctor(payload: {
    hospitalRecordId: string;
    licenseNumber: string;
    fullName: string;
    specialization: string;
    department: string;
    consultationsCount: number;
    isOnDuty: boolean;
  }): Observable<ApiResponse<DoctorRecordDto>> {
    return this.http.post<ApiResponse<DoctorRecordDto>>(`${this.baseUrl}/doctors`, payload);
  }

  getMedicalRecords(search?: string): Observable<ApiResponse<MedicalRecordDto[]>> {
    const params = search ? new HttpParams().set('search', search) : undefined;
    return this.http.get<ApiResponse<MedicalRecordDto[]>>(`${this.baseUrl}/medical-records`, { params });
  }

  createMedicalRecord(payload: {
    hospitalRecordId: string;
    doctorRecordId?: string;
    patientMrn: string;
    patientName: string;
    diagnosis: string;
    treatmentPlan: string;
    visitType: string;
    billingAmount: number;
    status: string;
  }): Observable<ApiResponse<MedicalRecordDto>> {
    return this.http.post<ApiResponse<MedicalRecordDto>>(`${this.baseUrl}/medical-records`, payload);
  }

  seedSampleData(): Observable<ApiResponse<HospitalSummaryDto>> {
    return this.http.post<ApiResponse<HospitalSummaryDto>>(`${this.baseUrl}/seed-sample`, {});
  }
}
