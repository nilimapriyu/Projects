using FinDavos.Reporting.Domain.Models;

namespace FinDavos.Reporting.Domain.Interfaces;

public interface IFolderRepository
{
    Task<Folder?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Folder>> GetAccessibleAsync(string userSubjectId, bool isAdmin, string? search, CancellationToken cancellationToken = default);
    Task AddAsync(Folder folder, CancellationToken cancellationToken = default);
    Task AddPermissionAsync(FolderPermission permission, CancellationToken cancellationToken = default);
    Task UpdateAsync(Folder folder, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}

public interface IReportRepository
{
    Task<Report?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Report>> GetAccessibleAsync(string userSubjectId, bool isAdmin, Guid? folderId, string? search, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ReportExecutionHistory>> GetRecentExecutionsAsync(string userSubjectId, bool isAdmin, int take = 10, CancellationToken cancellationToken = default);
    Task<int> CountAccessibleReportsAsync(string userSubjectId, bool isAdmin, CancellationToken cancellationToken = default);
    Task<int> CountAccessibleFoldersAsync(string userSubjectId, bool isAdmin, CancellationToken cancellationToken = default);
    Task AddAsync(Report report, CancellationToken cancellationToken = default);
    Task AddConfigurationAsync(ReportConfiguration configuration, CancellationToken cancellationToken = default);
    Task AddExecutionHistoryAsync(ReportExecutionHistory history, CancellationToken cancellationToken = default);
    Task UpdateAsync(Report report, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}

public interface IHospitalRecordsRepository
{
    Task<IReadOnlyList<HospitalRecord>> GetHospitalsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<DoctorRecord>> GetDoctorsAsync(Guid? hospitalId = null, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<MedicalRecord>> GetMedicalRecordsAsync(Guid? hospitalId = null, string? search = null, CancellationToken cancellationToken = default);
    Task AddHospitalAsync(HospitalRecord hospital, CancellationToken cancellationToken = default);
    Task AddDoctorAsync(DoctorRecord doctor, CancellationToken cancellationToken = default);
    Task AddMedicalRecordAsync(MedicalRecord record, CancellationToken cancellationToken = default);
    Task UpdateHospitalAsync(HospitalRecord hospital, CancellationToken cancellationToken = default);
    Task UpdateDoctorAsync(DoctorRecord doctor, CancellationToken cancellationToken = default);
    Task UpdateMedicalRecordAsync(MedicalRecord record, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
