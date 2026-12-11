using FinDavos.Reporting.Application.DTOs;
using FinDavos.Reporting.Application.Interfaces;
using FinDavos.Reporting.Domain.Interfaces;
using FinDavos.Reporting.Domain.Models;

namespace FinDavos.Reporting.Application.Services;

public sealed class HospitalRecordsService(IHospitalRecordsRepository repo) : IHospitalRecordsService
{
    private sealed record HospitalSeed(
        string Code,
        string Name,
        string City,
        string Department,
        int TotalBeds,
        int OccupiedBeds,
        decimal MonthlyOperatingCost);

    private sealed record DoctorSeed(
        string HospitalCode,
        string LicenseNumber,
        string FullName,
        string Specialization,
        string Department,
        int ConsultationsCount,
        bool IsOnDuty);

    private sealed record MedicalRecordSeed(
        string HospitalCode,
        string DoctorLicenseNumber,
        string PatientMrn,
        string PatientName,
        string Diagnosis,
        string TreatmentPlan,
        string VisitType,
        decimal BillingAmount,
        string Status,
        int DaysAgo);

    private static readonly HospitalSeed[] HospitalSeeds =
    [
        new("HSP-METRO-01", "CityCare Multispecialty Hospital", "Mumbai", "General Medicine & Emergency", 420, 315, 7800000m),
        new("HSP-NORTH-02", "Northstar Oncology & Neurosciences Centre", "Delhi", "Oncology & Neurosciences", 280, 226, 6200000m),
        new("HSP-WEST-03", "Green Valley Women & Children Hospital", "Ahmedabad", "Pediatrics & Women's Health", 240, 184, 4100000m),
        new("HSP-SOUTH-04", "Lotus Heart & Vascular Institute", "Bengaluru", "Cardiology & Cardiac Surgery", 360, 291, 7400000m),
        new("HSP-CENTRAL-05", "Riverbend General Hospital", "Pune", "Orthopedics & General Surgery", 300, 217, 5300000m),
        new("HSP-EAST-06", "Lakeside Emergency & Trauma Centre", "Hyderabad", "Emergency & Trauma", 220, 145, 3900000m)
    ];

    private static readonly DoctorSeed[] DoctorSeeds =
    [
        new("HSP-METRO-01", "MD-CARD-1042", "Dr. Aarav Mehta", "Interventional Cardiology", "Cardiology", 342, true),
        new("HSP-CENTRAL-05", "MD-ORTH-2088", "Dr. Priya Nair", "Orthopedic Surgery", "Orthopedics", 215, true),
        new("HSP-NORTH-02", "MD-NEUR-3091", "Dr. Rohan Kapoor", "Neurosurgery", "Neurology & Neurosurgery", 189, true),
        new("HSP-NORTH-02", "MD-ONCO-4015", "Dr. Kavita Deshmukh", "Medical Oncology", "Oncology", 274, true),
        new("HSP-WEST-03", "MD-PEDI-5022", "Dr. Siddharth Patel", "Pediatric Critical Care", "Pediatrics", 310, true),
        new("HSP-SOUTH-04", "MD-SURG-6039", "Dr. Meera Iyer", "Cardiothoracic Surgery", "Cardiac Surgery", 164, false),
        new("HSP-METRO-01", "MD-MED-1107", "Dr. Naina Shah", "Internal Medicine", "General Medicine", 288, true),
        new("HSP-METRO-01", "MD-EM-1154", "Dr. Riya Desai", "Emergency Medicine", "Emergency & Trauma", 231, true),
        new("HSP-WEST-03", "MD-OBG-5203", "Dr. Anika Rao", "Obstetrics & Gynecology", "Women's Health", 203, true),
        new("HSP-SOUTH-04", "MD-CARD-6112", "Dr. Arjun Menon", "Cardiology", "Cardiology", 256, true),
        new("HSP-CENTRAL-05", "MD-GEN-7061", "Dr. Kunal Joshi", "General Surgery", "General Surgery", 177, true),
        new("HSP-EAST-06", "MD-TRM-8082", "Dr. Farhan Siddiqui", "Trauma Surgery", "Emergency & Trauma", 198, true)
    ];

    private static readonly MedicalRecordSeed[] MedicalRecordSeeds =
    [
        new("HSP-METRO-01", "MD-CARD-1042", "MRN-2026-001", "Demo Patient 001", "Acute coronary syndrome (I24.9)", "Cardiac assessment and monitored inpatient care", "Inpatient", 185000m, "Active", 0),
        new("HSP-CENTRAL-05", "MD-ORTH-2088", "MRN-2026-002", "Demo Patient 002", "Femoral shaft fracture (S72.3)", "Orthopedic fixation and rehabilitation plan", "Emergency", 94000m, "Discharged", 4),
        new("HSP-NORTH-02", "MD-NEUR-3091", "MRN-2026-003", "Demo Patient 003", "Cervical disc herniation (M50.2)", "Neurosurgical review and post-operative monitoring", "Inpatient", 142000m, "UnderObservation", 1),
        new("HSP-NORTH-02", "MD-ONCO-4015", "MRN-2026-004", "Demo Patient 004", "Breast carcinoma follow-up (C50.9)", "Oncology review and scheduled treatment cycle", "Outpatient", 68500m, "Active", 2),
        new("HSP-WEST-03", "MD-PEDI-5022", "MRN-2026-005", "Demo Patient 005", "Acute bronchiolitis (J21.9)", "Pediatric respiratory support and observation", "Emergency", 42000m, "UnderObservation", 0),
        new("HSP-SOUTH-04", "MD-SURG-6039", "MRN-2026-006", "Demo Patient 006", "Mitral valve stenosis (I05.0)", "Cardiac surgery follow-up and recovery plan", "Inpatient", 310000m, "Discharged", 6),
        new("HSP-METRO-01", "MD-MED-1107", "MRN-2026-007", "Demo Patient 007", "Essential hypertension (I10)", "Blood pressure review and medication reconciliation", "Outpatient", 3200m, "Discharged", 3),
        new("HSP-METRO-01", "MD-EM-1154", "MRN-2026-008", "Demo Patient 008", "Community-acquired pneumonia (J18.9)", "Emergency assessment and inpatient respiratory care", "Emergency", 28600m, "Active", 0),
        new("HSP-NORTH-02", "MD-ONCO-4015", "MRN-2026-009", "Demo Patient 009", "Lymphoma treatment review (C85.9)", "Oncology consultation and laboratory monitoring", "Outpatient", 18200m, "Active", 2),
        new("HSP-NORTH-02", "MD-NEUR-3091", "MRN-2026-010", "Demo Patient 010", "Seizure disorder (G40.9)", "Neurological assessment and observation", "Emergency", 35400m, "UnderObservation", 0),
        new("HSP-WEST-03", "MD-PEDI-5022", "MRN-2026-011", "Demo Patient 011", "Neonatal jaundice (P59.9)", "Neonatal phototherapy and routine monitoring", "Inpatient", 24100m, "Active", 1),
        new("HSP-WEST-03", "MD-OBG-5203", "MRN-2026-012", "Demo Patient 012", "Antenatal care visit (Z34.9)", "Routine antenatal assessment", "Outpatient", 2800m, "Discharged", 5),
        new("HSP-SOUTH-04", "MD-CARD-6112", "MRN-2026-013", "Demo Patient 013", "Heart failure (I50.9)", "Cardiology assessment and fluid-balance monitoring", "Inpatient", 76800m, "Active", 1),
        new("HSP-SOUTH-04", "MD-CARD-1042", "MRN-2026-014", "Demo Patient 014", "Atrial fibrillation (I48.91)", "ECG assessment and cardiology follow-up", "Emergency", 19400m, "UnderObservation", 0),
        new("HSP-CENTRAL-05", "MD-ORTH-2088", "MRN-2026-015", "Demo Patient 015", "Knee osteoarthritis (M17.9)", "Orthopedic consultation and physiotherapy plan", "Outpatient", 6500m, "Discharged", 2),
        new("HSP-CENTRAL-05", "MD-GEN-7061", "MRN-2026-016", "Demo Patient 016", "Acute cholecystitis (K81.0)", "Surgical assessment and post-operative care", "Inpatient", 58200m, "Active", 1),
        new("HSP-EAST-06", "MD-TRM-8082", "MRN-2026-017", "Demo Patient 017", "Road traffic injury (T14.90)", "Trauma stabilization and imaging assessment", "Emergency", 42700m, "Active", 0),
        new("HSP-EAST-06", "MD-TRM-8082", "MRN-2026-018", "Demo Patient 018", "Chest wall injury (S29.9)", "Trauma observation and pain management", "Inpatient", 31800m, "UnderObservation", 1)
    ];

    public async Task<HospitalSummaryDto> GetSummaryAsync(CancellationToken cancellationToken = default)
    {
        var hospitals = await repo.GetHospitalsAsync(cancellationToken);
        var doctors = await repo.GetDoctorsAsync(null, cancellationToken);
        var records = await repo.GetMedicalRecordsAsync(null, null, cancellationToken);

        return new HospitalSummaryDto(
            hospitals.Count,
            doctors.Count,
            records.Count,
            hospitals.Sum(h => h.TotalBeds),
            hospitals.Sum(h => h.OccupiedBeds),
            records.Sum(r => r.BillingAmount));
    }

    public async Task<IReadOnlyList<HospitalRecordDto>> GetHospitalsAsync(CancellationToken cancellationToken = default)
    {
        var list = await repo.GetHospitalsAsync(cancellationToken);
        return list.Select(h => new HospitalRecordDto(
            h.Id, h.HospitalCode, h.Name, h.City, h.Department,
            h.TotalBeds, h.OccupiedBeds, h.MonthlyOperatingCost)).ToList();
    }

    public async Task<HospitalRecordDto> CreateHospitalAsync(CreateHospitalRecordDto dto, CancellationToken cancellationToken = default)
    {
        var code = string.IsNullOrWhiteSpace(dto.HospitalCode)
            ? $"HSP-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}"
            : dto.HospitalCode.Trim().ToUpperInvariant();

        var entity = new HospitalRecord
        {
            HospitalCode = code,
            Name = dto.Name.Trim(),
            City = dto.City.Trim(),
            Department = dto.Department.Trim(),
            TotalBeds = dto.TotalBeds,
            OccupiedBeds = dto.OccupiedBeds,
            MonthlyOperatingCost = dto.MonthlyOperatingCost
        };

        await repo.AddHospitalAsync(entity, cancellationToken);
        await repo.SaveChangesAsync(cancellationToken);

        return new HospitalRecordDto(
            entity.Id, entity.HospitalCode, entity.Name, entity.City, entity.Department,
            entity.TotalBeds, entity.OccupiedBeds, entity.MonthlyOperatingCost);
    }

    public async Task<IReadOnlyList<DoctorRecordDto>> GetDoctorsAsync(Guid? hospitalId = null, CancellationToken cancellationToken = default)
    {
        var list = await repo.GetDoctorsAsync(hospitalId, cancellationToken);
        return list.Select(d => new DoctorRecordDto(
            d.Id, d.HospitalRecordId, d.Hospital?.Name ?? string.Empty,
            d.LicenseNumber, d.FullName, d.Specialization, d.Department,
            d.ConsultationsCount, d.IsOnDuty)).ToList();
    }

    public async Task<DoctorRecordDto> CreateDoctorAsync(CreateDoctorRecordDto dto, CancellationToken cancellationToken = default)
    {
        var entity = new DoctorRecord
        {
            HospitalRecordId = dto.HospitalRecordId,
            LicenseNumber = dto.LicenseNumber.Trim().ToUpperInvariant(),
            FullName = dto.FullName.Trim(),
            Specialization = dto.Specialization.Trim(),
            Department = dto.Department.Trim(),
            ConsultationsCount = dto.ConsultationsCount,
            IsOnDuty = dto.IsOnDuty
        };

        await repo.AddDoctorAsync(entity, cancellationToken);
        await repo.SaveChangesAsync(cancellationToken);

        var saved = (await repo.GetDoctorsAsync(dto.HospitalRecordId, cancellationToken))
            .First(d => d.Id == entity.Id);

        return new DoctorRecordDto(
            saved.Id, saved.HospitalRecordId, saved.Hospital?.Name ?? string.Empty,
            saved.LicenseNumber, saved.FullName, saved.Specialization, saved.Department,
            saved.ConsultationsCount, saved.IsOnDuty);
    }

    public async Task<IReadOnlyList<MedicalRecordDto>> GetMedicalRecordsAsync(
        Guid? hospitalId = null,
        string? search = null,
        CancellationToken cancellationToken = default)
    {
        var list = await repo.GetMedicalRecordsAsync(hospitalId, search, cancellationToken);
        return list.Select(m => new MedicalRecordDto(
            m.Id, m.HospitalRecordId, m.Hospital?.Name ?? string.Empty,
            m.DoctorRecordId, m.Doctor?.FullName, m.PatientMrn, m.PatientName,
            m.Diagnosis, m.TreatmentPlan, m.VisitType, m.BillingAmount, m.Status, m.AdmittedAt)).ToList();
    }

    public async Task<MedicalRecordDto> CreateMedicalRecordAsync(CreateMedicalRecordDto dto, CancellationToken cancellationToken = default)
    {
        var entity = new MedicalRecord
        {
            HospitalRecordId = dto.HospitalRecordId,
            DoctorRecordId = dto.DoctorRecordId,
            PatientMrn = dto.PatientMrn.Trim().ToUpperInvariant(),
            PatientName = dto.PatientName.Trim(),
            Diagnosis = dto.Diagnosis.Trim(),
            TreatmentPlan = dto.TreatmentPlan.Trim(),
            VisitType = dto.VisitType.Trim(),
            BillingAmount = dto.BillingAmount,
            Status = dto.Status.Trim()
        };

        await repo.AddMedicalRecordAsync(entity, cancellationToken);
        await repo.SaveChangesAsync(cancellationToken);

        var saved = (await repo.GetMedicalRecordsAsync(dto.HospitalRecordId, null, cancellationToken))
            .First(m => m.Id == entity.Id);

        return new MedicalRecordDto(
            saved.Id, saved.HospitalRecordId, saved.Hospital?.Name ?? string.Empty,
            saved.DoctorRecordId, saved.Doctor?.FullName, saved.PatientMrn, saved.PatientName,
            saved.Diagnosis, saved.TreatmentPlan, saved.VisitType, saved.BillingAmount, saved.Status, saved.AdmittedAt);
    }

    public async Task<HospitalSummaryDto> SeedSampleHospitalDataAsync(CancellationToken cancellationToken = default)
    {
        var hospitals = (await repo.GetHospitalsAsync(cancellationToken))
            .ToDictionary(h => h.HospitalCode, StringComparer.OrdinalIgnoreCase);

        foreach (var seed in HospitalSeeds)
        {
            var isNew = !hospitals.TryGetValue(seed.Code, out var hospital);
            hospital ??= new HospitalRecord { HospitalCode = seed.Code };
            hospital.Name = seed.Name;
            hospital.City = seed.City;
            hospital.Department = seed.Department;
            hospital.TotalBeds = seed.TotalBeds;
            hospital.OccupiedBeds = seed.OccupiedBeds;
            hospital.MonthlyOperatingCost = seed.MonthlyOperatingCost;

            if (isNew)
            {
                await repo.AddHospitalAsync(hospital, cancellationToken);
            }
            else
            {
                hospital.UpdatedAt = DateTime.UtcNow;
                await repo.UpdateHospitalAsync(hospital, cancellationToken);
            }

            hospitals[seed.Code] = hospital;
        }

        var doctors = (await repo.GetDoctorsAsync(null, cancellationToken))
            .ToDictionary(d => d.LicenseNumber, StringComparer.OrdinalIgnoreCase);

        foreach (var seed in DoctorSeeds)
        {
            var isNew = !doctors.TryGetValue(seed.LicenseNumber, out var doctor);
            doctor ??= new DoctorRecord { LicenseNumber = seed.LicenseNumber };
            doctor.HospitalRecordId = hospitals[seed.HospitalCode].Id;
            doctor.FullName = seed.FullName;
            doctor.Specialization = seed.Specialization;
            doctor.Department = seed.Department;
            doctor.ConsultationsCount = seed.ConsultationsCount;
            doctor.IsOnDuty = seed.IsOnDuty;

            if (isNew)
            {
                await repo.AddDoctorAsync(doctor, cancellationToken);
            }
            else
            {
                doctor.UpdatedAt = DateTime.UtcNow;
                await repo.UpdateDoctorAsync(doctor, cancellationToken);
            }

            doctors[seed.LicenseNumber] = doctor;
        }

        var records = (await repo.GetMedicalRecordsAsync(null, null, cancellationToken))
            .ToDictionary(r => r.PatientMrn, StringComparer.OrdinalIgnoreCase);

        foreach (var seed in MedicalRecordSeeds)
        {
            var isNew = !records.TryGetValue(seed.PatientMrn, out var record);
            record ??= new MedicalRecord { PatientMrn = seed.PatientMrn };
            record.HospitalRecordId = hospitals[seed.HospitalCode].Id;
            record.DoctorRecordId = doctors[seed.DoctorLicenseNumber].Id;
            record.PatientName = seed.PatientName;
            record.Diagnosis = seed.Diagnosis;
            record.TreatmentPlan = seed.TreatmentPlan;
            record.VisitType = seed.VisitType;
            record.BillingAmount = seed.BillingAmount;
            record.Status = seed.Status;
            record.AdmittedAt = DateTime.UtcNow.AddDays(-seed.DaysAgo);

            if (isNew)
            {
                await repo.AddMedicalRecordAsync(record, cancellationToken);
            }
            else
            {
                record.UpdatedAt = DateTime.UtcNow;
                await repo.UpdateMedicalRecordAsync(record, cancellationToken);
            }

            records[seed.PatientMrn] = record;
        }

        await repo.SaveChangesAsync(cancellationToken);
        return await GetSummaryAsync(cancellationToken);
    }
}
