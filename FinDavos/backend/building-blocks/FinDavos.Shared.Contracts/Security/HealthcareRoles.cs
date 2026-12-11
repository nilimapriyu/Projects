namespace FinDavos.Shared.Contracts.Security;

public static class HealthcareRoles
{
    public const string PlatformAdmin = "PlatformAdmin";
    public const string HospitalAdmin = "HospitalAdmin";
    public const string Physician = "Physician";
    public const string Nurse = "Nurse";
    public const string LabTechnician = "LabTechnician";
    public const string Radiologist = "Radiologist";
    public const string Pharmacist = "Pharmacist";
    public const string BillingSpecialist = "BillingSpecialist";
    public const string Patient = "Patient";
    public const string LegacyAdmin = "Admin";
    public const string LegacyAnalyst = "Analyst";
    public const string LegacyViewer = "Viewer";

    public static readonly IReadOnlyList<string> All =
    [
        PlatformAdmin,
        HospitalAdmin,
        Physician,
        Nurse,
        LabTechnician,
        Radiologist,
        Pharmacist,
        BillingSpecialist,
        Patient
    ];

    public static readonly IReadOnlyList<string> Scoped = All
        .Where(role => role != PlatformAdmin)
        .ToArray();

    public static readonly IReadOnlyList<string> GlobalIdentityRoles =
    [
        PlatformAdmin,
        LegacyAdmin,
        LegacyAnalyst,
        LegacyViewer
    ];
}
