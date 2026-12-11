using FinDavos.Reporting.Application.DTOs;
using FinDavos.Reporting.Domain.Interfaces;
using FinDavos.Reporting.Domain.Models;

namespace FinDavos.Reporting.Application.Interfaces;

public interface IHospitalRecordsService
{
    Task<HospitalSummaryDto> GetSummaryAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<HospitalRecordDto>> GetHospitalsAsync(CancellationToken cancellationToken = default);
    Task<HospitalRecordDto> CreateHospitalAsync(CreateHospitalRecordDto dto, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<DoctorRecordDto>> GetDoctorsAsync(Guid? hospitalId = null, CancellationToken cancellationToken = default);
    Task<DoctorRecordDto> CreateDoctorAsync(CreateDoctorRecordDto dto, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<MedicalRecordDto>> GetMedicalRecordsAsync(Guid? hospitalId = null, string? search = null, CancellationToken cancellationToken = default);
    Task<MedicalRecordDto> CreateMedicalRecordAsync(CreateMedicalRecordDto dto, CancellationToken cancellationToken = default);
    Task<HospitalSummaryDto> SeedSampleHospitalDataAsync(CancellationToken cancellationToken = default);
}
