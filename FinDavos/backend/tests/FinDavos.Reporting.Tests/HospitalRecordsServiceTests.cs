using FinDavos.Reporting.Application.DTOs;
using FinDavos.Reporting.Application.Services;
using FinDavos.Reporting.Domain.Models;
using FinDavos.Reporting.Infrastructure.Persistence;
using FinDavos.Reporting.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace FinDavos.Reporting.Tests;

public class HospitalRecordsServiceTests : IDisposable
{
    private readonly ReportingDbContext _db;
    private readonly HospitalRecordsService _sut;

    public HospitalRecordsServiceTests()
    {
        var options = new DbContextOptionsBuilder<ReportingDbContext>()
            .UseInMemoryDatabase($"HospitalTestDb_{Guid.NewGuid()}")
            .Options;

        _db = new ReportingDbContext(options);
        _db.Database.EnsureCreated();
        _sut = new HospitalRecordsService(new HospitalRecordsRepository(_db));
    }

    [Fact]
    public async Task SeedSampleHospitalDataAsync_CreatesHospitalsDoctorsAndMedicalRecords()
    {
        var summary = await _sut.SeedSampleHospitalDataAsync();

        Assert.Equal(6, summary.TotalHospitals);
        Assert.Equal(12, summary.TotalDoctors);
        Assert.Equal(18, summary.TotalMedicalRecords);
        Assert.True(summary.TotalBillingRevenue > 0);
    }

    [Fact]
    public async Task SeedSampleHospitalDataAsync_UpdatesLegacyDemoDataAndIsIdempotent()
    {
        var hospital = new HospitalRecord
        {
            HospitalCode = "HSP-METRO-01",
            Name = "FinDavos Metro General Hospital",
            City = "Mumbai",
            Department = "Cardiology & Trauma Center",
            TotalBeds = 850,
            OccupiedBeds = 712
        };
        var doctor = new DoctorRecord
        {
            Hospital = hospital,
            LicenseNumber = "MD-CARD-1042",
            FullName = "Old Demo Doctor",
            Specialization = "Cardiology",
            Department = "Cardiology"
        };
        var record = new MedicalRecord
        {
            Hospital = hospital,
            Doctor = doctor,
            PatientMrn = "MRN-2026-001",
            PatientName = "Old Demo Patient",
            Diagnosis = "Legacy sample",
            TreatmentPlan = "Legacy sample plan"
        };

        _db.AddRange(hospital, doctor, record);
        await _db.SaveChangesAsync();

        var summary = await _sut.SeedSampleHospitalDataAsync();

        Assert.Equal(6, summary.TotalHospitals);
        Assert.Equal(12, summary.TotalDoctors);
        Assert.Equal(18, summary.TotalMedicalRecords);
        Assert.Equal("CityCare Multispecialty Hospital",
            (await _db.Hospitals.SingleAsync(h => h.HospitalCode == "HSP-METRO-01")).Name);
        Assert.Equal("Demo Patient 001",
            (await _db.MedicalRecords.SingleAsync(m => m.PatientMrn == "MRN-2026-001")).PatientName);

        var repeatedSummary = await _sut.SeedSampleHospitalDataAsync();
        Assert.Equal(6, repeatedSummary.TotalHospitals);
        Assert.Equal(12, repeatedSummary.TotalDoctors);
        Assert.Equal(18, repeatedSummary.TotalMedicalRecords);
    }

    [Fact]
    public async Task CreateHospitalDoctorAndMedicalRecord_PersistsAndSearchesRecords()
    {
        var hospital = await _sut.CreateHospitalAsync(new CreateHospitalRecordDto(
            "HSP-CITY-09", "City Medical Center", "Pune", "Cardiology", 400, 310, 1200000m));

        var doctor = await _sut.CreateDoctorAsync(new CreateDoctorRecordDto(
            hospital.Id, "MD-9901", "Dr. Neha Kulkarni", "Cardiologist", "Cardiology", 120));

        var record = await _sut.CreateMedicalRecordAsync(new CreateMedicalRecordDto(
            hospital.Id, doctor.Id, "MRN-9001", "Suresh Rao", "Hypertension", "Medication & Monitoring", "Outpatient", 4500m, "Active"));

        Assert.Equal("Dr. Neha Kulkarni", record.DoctorName);

        var filtered = await _sut.GetMedicalRecordsAsync(hospital.Id, "Hypertension");
        Assert.Single(filtered);
        Assert.Equal("MRN-9001", filtered[0].PatientMrn);
    }

    public void Dispose() => _db.Dispose();
}
