using FinDavos.Shared.Contracts.Models;

namespace FinDavos.Reporting.Domain.Models;

public class HospitalRecord : BaseEntity
{
    public string HospitalCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public int TotalBeds { get; set; }
    public int OccupiedBeds { get; set; }
    public decimal MonthlyOperatingCost { get; set; }

    public ICollection<DoctorRecord> Doctors { get; set; } = [];
    public ICollection<MedicalRecord> MedicalRecords { get; set; } = [];
}

public class DoctorRecord : BaseEntity
{
    public Guid HospitalRecordId { get; set; }
    public HospitalRecord Hospital { get; set; } = null!;
    public string LicenseNumber { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Specialization { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public int ConsultationsCount { get; set; }
    public bool IsOnDuty { get; set; } = true;

    public ICollection<MedicalRecord> MedicalRecords { get; set; } = [];
}

public class MedicalRecord : BaseEntity
{
    public Guid HospitalRecordId { get; set; }
    public HospitalRecord Hospital { get; set; } = null!;
    public Guid? DoctorRecordId { get; set; }
    public DoctorRecord? Doctor { get; set; }
    public string PatientMrn { get; set; } = string.Empty;
    public string PatientName { get; set; } = string.Empty;
    public string Diagnosis { get; set; } = string.Empty;
    public string TreatmentPlan { get; set; } = string.Empty;
    public string VisitType { get; set; } = "Inpatient"; // Inpatient | Outpatient | Emergency
    public decimal BillingAmount { get; set; }
    public string Status { get; set; } = "Active"; // Active | Discharged | UnderObservation
    public DateTime AdmittedAt { get; set; } = DateTime.UtcNow;
}
