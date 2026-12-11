namespace FinDavos.Identity.Contracts;

public record UserProfileDto(
    Guid Id,
    string OktaSubjectId,
    string Email,
    string FullName,
    bool IsActive,
    DateTime? LastLoginAt,
    IReadOnlyList<string> Roles);

public record UpdateProfileDto(string FullName);

public record AssignRoleDto(string RoleName);

public record AssignHealthcareAccessGrantRequest(
    string RoleName,
    Guid HospitalId,
    Guid? BranchId,
    Guid? DepartmentId,
    Guid? PatientId);

public record HealthcareAccessGrantDto(
    Guid Id,
    Guid UserId,
    string RoleName,
    Guid HospitalId,
    Guid? BranchId,
    Guid? DepartmentId,
    Guid? PatientId,
    DateTime AssignedAt,
    Guid? AssignedByUserId,
    DateTime? RevokedAt,
    Guid? RevokedByUserId);
