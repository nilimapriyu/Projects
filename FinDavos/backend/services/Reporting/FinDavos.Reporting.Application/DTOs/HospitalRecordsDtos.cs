namespace FinDavos.Reporting.Application.DTOs;

public record HospitalRecordDto(
    Guid Id,
    string HospitalCode,
    string Name,
    string City,
    string Department,
    int TotalBeds,
    int OccupiedBeds,
    decimal MonthlyOperatingCost);

public record CreateHospitalRecordDto(
    string HospitalCode,
    string Name,
    string City,
    string Department,
    int TotalBeds,
    int OccupiedBeds,
    decimal MonthlyOperatingCost);

public record DoctorRecordDto(
    Guid Id,
    Guid HospitalRecordId,
    string HospitalName,
    string LicenseNumber,
    string FullName,
    string Specialization,
    string Department,
    int ConsultationsCount,
    bool IsOnDuty);

public record CreateDoctorRecordDto(
    Guid HospitalRecordId,
    string LicenseNumber,
    string FullName,
    string Specialization,
    string Department,
    int ConsultationsCount,
    bool IsOnDuty = true);

public record MedicalRecordDto(
    Guid Id,
    Guid HospitalRecordId,
    string HospitalName,
    Guid? DoctorRecordId,
    string? DoctorName,
    string PatientMrn,
    string PatientName,
    string Diagnosis,
    string TreatmentPlan,
    string VisitType,
    decimal BillingAmount,
    string Status,
    DateTime AdmittedAt);

public record CreateMedicalRecordDto(
    Guid HospitalRecordId,
    Guid? DoctorRecordId,
    string PatientMrn,
    string PatientName,
    string Diagnosis,
    string TreatmentPlan,
    string VisitType,
    decimal BillingAmount,
    string Status);

public record HospitalSummaryDto(
    int TotalHospitals,
    int TotalDoctors,
    int TotalMedicalRecords,
    int TotalBeds,
    int OccupiedBeds,
    decimal TotalBillingRevenue);
