using FinDavos.Reporting.Domain.Interfaces;
using FinDavos.Reporting.Domain.Models;
using FinDavos.Reporting.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FinDavos.Reporting.Infrastructure.Repositories;

public sealed class HospitalRecordsRepository(ReportingDbContext db) : IHospitalRecordsRepository
{
    public async Task<IReadOnlyList<HospitalRecord>> GetHospitalsAsync(CancellationToken cancellationToken = default) =>
        await db.Hospitals.AsNoTracking().OrderBy(h => h.Name).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<DoctorRecord>> GetDoctorsAsync(Guid? hospitalId = null, CancellationToken cancellationToken = default)
    {
        var query = db.Doctors.Include(d => d.Hospital).AsNoTracking().AsQueryable();
        if (hospitalId.HasValue)
        {
            query = query.Where(d => d.HospitalRecordId == hospitalId.Value);
        }
        return await query.OrderBy(d => d.FullName).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<MedicalRecord>> GetMedicalRecordsAsync(
        Guid? hospitalId = null,
        string? search = null,
        CancellationToken cancellationToken = default)
    {
        var query = db.MedicalRecords
            .Include(m => m.Hospital)
            .Include(m => m.Doctor)
            .AsNoTracking()
            .AsQueryable();

        if (hospitalId.HasValue)
        {
            query = query.Where(m => m.HospitalRecordId == hospitalId.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(m =>
                m.PatientName.Contains(term) ||
                m.PatientMrn.Contains(term) ||
                m.Diagnosis.Contains(term));
        }

        return await query.OrderByDescending(m => m.AdmittedAt).ToListAsync(cancellationToken);
    }

    public Task AddHospitalAsync(HospitalRecord hospital, CancellationToken cancellationToken = default) =>
        db.Hospitals.AddAsync(hospital, cancellationToken).AsTask();

    public Task AddDoctorAsync(DoctorRecord doctor, CancellationToken cancellationToken = default) =>
        db.Doctors.AddAsync(doctor, cancellationToken).AsTask();

    public Task AddMedicalRecordAsync(MedicalRecord record, CancellationToken cancellationToken = default) =>
        db.MedicalRecords.AddAsync(record, cancellationToken).AsTask();

    public Task UpdateHospitalAsync(HospitalRecord hospital, CancellationToken cancellationToken = default)
    {
        var tracked = db.Hospitals.Local.FirstOrDefault(entity => entity.Id == hospital.Id);
        if (tracked is null)
        {
            db.Entry(hospital).State = EntityState.Modified;
        }
        else
        {
            db.Entry(tracked).CurrentValues.SetValues(hospital);
            db.Entry(tracked).State = EntityState.Modified;
        }
        return Task.CompletedTask;
    }

    public Task UpdateDoctorAsync(DoctorRecord doctor, CancellationToken cancellationToken = default)
    {
        var tracked = db.Doctors.Local.FirstOrDefault(entity => entity.Id == doctor.Id);
        if (tracked is null)
        {
            db.Entry(doctor).State = EntityState.Modified;
        }
        else
        {
            db.Entry(tracked).CurrentValues.SetValues(doctor);
            db.Entry(tracked).State = EntityState.Modified;
        }
        return Task.CompletedTask;
    }

    public Task UpdateMedicalRecordAsync(MedicalRecord record, CancellationToken cancellationToken = default)
    {
        var tracked = db.MedicalRecords.Local.FirstOrDefault(entity => entity.Id == record.Id);
        if (tracked is null)
        {
            db.Entry(record).State = EntityState.Modified;
        }
        else
        {
            db.Entry(tracked).CurrentValues.SetValues(record);
            db.Entry(tracked).State = EntityState.Modified;
        }
        return Task.CompletedTask;
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        db.SaveChangesAsync(cancellationToken);
}
