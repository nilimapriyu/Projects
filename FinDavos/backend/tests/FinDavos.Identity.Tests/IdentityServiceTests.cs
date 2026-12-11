using AutoMapper;
using FinDavos.Identity.Contracts;
using FinDavos.Identity.Application.Mappings;
using FinDavos.Identity.Application.Services;
using FinDavos.Identity.Application.Validators;
using FinDavos.Identity.Infrastructure.Persistence;
using FinDavos.Identity.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace FinDavos.Identity.Tests;

public class IdentityServiceTests : IDisposable
{
    private readonly IdentityDbContext _db;
    private readonly IdentityService _sut;

    public IdentityServiceTests()
    {
        var options = new DbContextOptionsBuilder<IdentityDbContext>()
            .UseInMemoryDatabase($"IdentityTestDb_{Guid.NewGuid()}")
            .Options;

        _db = new IdentityDbContext(options);
        _db.Database.EnsureCreated();

        var mapperConfig = new MapperConfiguration(
            cfg => cfg.AddProfile<IdentityMappingProfile>(),
            NullLoggerFactory.Instance);

        _sut = new IdentityService(
            new UserRepository(_db),
            new RoleRepository(_db),
            new AuditLogRepository(_db),
            new UserAccessGrantRepository(_db),
            mapperConfig.CreateMapper());
    }

    [Fact]
    public async Task GetOrProvisionCurrentUserAsync_ProvisionsNewUserWithoutImplicitAccess()
    {
        var profile = await _sut.GetOrProvisionCurrentUserAsync(
            "okta-sub-001",
            "alice@findavos.io",
            "Alice Analyst",
            []);

        Assert.Equal("alice@findavos.io", profile.Email);
        Assert.Empty(profile.Roles);
        Assert.Equal(1, await _db.AuditLogs.CountAsync(a => a.Action == "UserProvisioned"));
    }

    [Fact]
    public async Task GetOrProvisionCurrentUserAsync_RejectsInactiveIdentity()
    {
        var profile = await _sut.GetOrProvisionCurrentUserAsync(
            "okta-inactive",
            "inactive@findavos.io",
            "Inactive",
            []);
        var user = await _db.Users.SingleAsync(candidate => candidate.Id == profile.Id);
        user.IsActive = false;
        await _db.SaveChangesAsync();

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => _sut.GetOrProvisionCurrentUserAsync(
            user.OktaSubjectId,
            user.Email,
            user.FullName,
            []));
    }

    [Fact]
    public async Task AssignRoleAsync_AssignsAnalystRole_AndLogsAuditEntry()
    {
        var admin = await _sut.GetOrProvisionCurrentUserAsync("okta-admin", "admin@findavos.io", "Admin", ["Admin"]);
        var user = await _sut.GetOrProvisionCurrentUserAsync("okta-user", "bob@findavos.io", "Bob", []);

        var updated = await _sut.AssignRoleAsync(user.Id, new AssignRoleDto("Analyst"), admin.Id);

        Assert.Contains("Analyst", updated.Roles);
        Assert.Equal(1, await _db.AuditLogs.CountAsync(a => a.Action == "RoleAssigned"));
    }

    [Fact]
    public async Task AssignAccessGrantAsync_PersistsHospitalScopeAndAuditEntry()
    {
        var hospitalId = Guid.NewGuid();
        var branchId = Guid.NewGuid();
        var actor = await _sut.GetOrProvisionCurrentUserAsync(
            "okta-platform-admin",
            "admin@findavos.io",
            "Platform Admin",
            ["Admin"]);
        var user = await _sut.GetOrProvisionCurrentUserAsync(
            "okta-physician",
            "doctor@findavos.io",
            "Doctor",
            []);

        var grant = await _sut.AssignAccessGrantAsync(
            user.Id,
            new AssignHealthcareAccessGrantRequest(
                "Physician",
                hospitalId,
                branchId,
                null,
                null),
            actor.Id);

        Assert.Equal("Physician", grant.RoleName);
        Assert.Equal(hospitalId, grant.HospitalId);
        Assert.Equal(branchId, grant.BranchId);
        Assert.Null(grant.PatientId);
        Assert.Equal(1, await _db.UserAccessGrants.CountAsync());
        Assert.Equal(1, await _db.AuditLogs.CountAsync(a => a.Action == "HealthcareAccessGranted"));
    }

    [Fact]
    public async Task AssignAccessGrantAsync_IsIdempotentForAnActiveScope()
    {
        var actor = await _sut.GetOrProvisionCurrentUserAsync(
            "okta-platform-admin-repeat",
            "admin-repeat@findavos.io",
            "Platform Admin",
            ["Admin"]);
        var user = await _sut.GetOrProvisionCurrentUserAsync(
            "okta-physician-repeat",
            "doctor-repeat@findavos.io",
            "Doctor",
            []);
        var request = new AssignHealthcareAccessGrantRequest(
            "Physician",
            Guid.NewGuid(),
            null,
            Guid.NewGuid(),
            null);

        var firstGrant = await _sut.AssignAccessGrantAsync(user.Id, request, actor.Id);
        var repeatedGrant = await _sut.AssignAccessGrantAsync(user.Id, request, actor.Id);

        Assert.Equal(firstGrant.Id, repeatedGrant.Id);
        Assert.Equal(1, await _db.UserAccessGrants.CountAsync());
        Assert.Equal(1, await _db.AuditLogs.CountAsync(a => a.Action == "HealthcareAccessGranted"));
    }

    [Fact]
    public async Task AssignAccessGrantAsync_RequiresPatientScopeForPatientRole()
    {
        var actor = await _sut.GetOrProvisionCurrentUserAsync(
            "okta-platform-admin-2",
            "admin2@findavos.io",
            "Platform Admin",
            ["Admin"]);
        var user = await _sut.GetOrProvisionCurrentUserAsync(
            "okta-patient",
            "patient@findavos.io",
            "Patient",
            []);

        await Assert.ThrowsAsync<ArgumentException>(() => _sut.AssignAccessGrantAsync(
            user.Id,
            new AssignHealthcareAccessGrantRequest(
                "Patient",
                Guid.NewGuid(),
                null,
                null,
                null),
            actor.Id));
    }

    [Fact]
    public async Task RevokeAccessGrantAsync_RevokesOnlyGrantForRequestedUser()
    {
        var actor = await _sut.GetOrProvisionCurrentUserAsync(
            "okta-platform-admin-3",
            "admin3@findavos.io",
            "Platform Admin",
            ["Admin"]);
        var user = await _sut.GetOrProvisionCurrentUserAsync(
            "okta-nurse",
            "nurse@findavos.io",
            "Nurse",
            []);
        var grant = await _sut.AssignAccessGrantAsync(
            user.Id,
            new AssignHealthcareAccessGrantRequest("Nurse", Guid.NewGuid(), null, null, null),
            actor.Id);

        var revoked = await _sut.RevokeAccessGrantAsync(user.Id, grant.Id, actor.Id);

        Assert.NotNull(revoked.RevokedAt);
        Assert.Equal(actor.Id, revoked.RevokedByUserId);
        Assert.Equal(1, await _db.AuditLogs.CountAsync(a => a.Action == "HealthcareAccessRevoked"));
    }

    [Fact]
    public async Task UpdateProfileAsync_UpdatesFullName()
    {
        var user = await _sut.GetOrProvisionCurrentUserAsync("okta-u2", "carol@findavos.io", "Carol", []);

        var updated = await _sut.UpdateProfileAsync(user.Id, new UpdateProfileDto("Carol CFO"));

        Assert.Equal("Carol CFO", updated.FullName);
    }

    [Fact]
    public void AssignRoleDtoValidator_RejectsInvalidRole()
    {
        var validator = new AssignRoleDtoValidator();
        var result = validator.Validate(new AssignRoleDto("SuperUser"));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void AssignRoleDtoValidator_RejectsHospitalRoleWithoutAccessScope()
    {
        var validator = new AssignRoleDtoValidator();
        var result = validator.Validate(new AssignRoleDto("Physician"));

        Assert.False(result.IsValid);
    }

    [Fact]
    public void AssignHealthcareAccessGrantRequestValidator_RequiresPatientIdForPatientRole()
    {
        var validator = new AssignHealthcareAccessGrantRequestValidator();
        var result = validator.Validate(new AssignHealthcareAccessGrantRequest(
            "Patient",
            Guid.NewGuid(),
            null,
            null,
            null));

        Assert.False(result.IsValid);
    }

    public void Dispose() => _db.Dispose();
}
