using FinDavos.Reporting.Application.DTOs;
using FinDavos.Reporting.Application.Interfaces;
using FinDavos.Shared.Contracts.Models;
using FinDavos.Shared.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinDavos.Reporting.API.Controllers;

[ApiController]
[Route("api/hospital")]
[Authorize(Policy = FinDavosPolicies.RequireAuthenticated)]
public class HospitalRecordsController(IHospitalRecordsService service) : ControllerBase
{
    [HttpGet("summary")]
    public async Task<ActionResult<ApiResponse<HospitalSummaryDto>>> GetSummary(CancellationToken ct) =>
        Ok(ApiResponse<HospitalSummaryDto>.Ok(await service.GetSummaryAsync(ct)));

    [HttpGet("hospitals")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<HospitalRecordDto>>>> GetHospitals(CancellationToken ct) =>
        Ok(ApiResponse<IReadOnlyList<HospitalRecordDto>>.Ok(await service.GetHospitalsAsync(ct)));

    [HttpPost("hospitals")]
    [Authorize(Policy = FinDavosPolicies.RequireAnalystOrAdmin)]
    public async Task<ActionResult<ApiResponse<HospitalRecordDto>>> CreateHospital([FromBody] CreateHospitalRecordDto dto, CancellationToken ct) =>
        Ok(ApiResponse<HospitalRecordDto>.Ok(await service.CreateHospitalAsync(dto, ct), "Hospital record created."));

    [HttpGet("doctors")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<DoctorRecordDto>>>> GetDoctors([FromQuery] Guid? hospitalId, CancellationToken ct) =>
        Ok(ApiResponse<IReadOnlyList<DoctorRecordDto>>.Ok(await service.GetDoctorsAsync(hospitalId, ct)));

    [HttpPost("doctors")]
    [Authorize(Policy = FinDavosPolicies.RequireAnalystOrAdmin)]
    public async Task<ActionResult<ApiResponse<DoctorRecordDto>>> CreateDoctor([FromBody] CreateDoctorRecordDto dto, CancellationToken ct) =>
        Ok(ApiResponse<DoctorRecordDto>.Ok(await service.CreateDoctorAsync(dto, ct), "Doctor record created."));

    [HttpGet("medical-records")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<MedicalRecordDto>>>> GetMedicalRecords(
        [FromQuery] Guid? hospitalId,
        [FromQuery] string? search,
        CancellationToken ct) =>
        Ok(ApiResponse<IReadOnlyList<MedicalRecordDto>>.Ok(await service.GetMedicalRecordsAsync(hospitalId, search, ct)));

    [HttpPost("medical-records")]
    [Authorize(Policy = FinDavosPolicies.RequireAnalystOrAdmin)]
    public async Task<ActionResult<ApiResponse<MedicalRecordDto>>> CreateMedicalRecord([FromBody] CreateMedicalRecordDto dto, CancellationToken ct) =>
        Ok(ApiResponse<MedicalRecordDto>.Ok(await service.CreateMedicalRecordAsync(dto, ct), "Medical record created."));

    [HttpPost("seed-sample")]
    [Authorize(Policy = FinDavosPolicies.RequireAnalystOrAdmin)]
    public async Task<ActionResult<ApiResponse<HospitalSummaryDto>>> SeedSample(CancellationToken ct) =>
        Ok(ApiResponse<HospitalSummaryDto>.Ok(await service.SeedSampleHospitalDataAsync(ct), "Sample hospital & medical records loaded."));
}
