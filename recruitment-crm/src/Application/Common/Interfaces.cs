using RecruitmentCrm.Domain.Entities;
using RecruitmentCrm.Domain.Enums;

namespace RecruitmentCrm.Application.Common;

public interface ICurrentTenantService
{
    Guid? TenantId { get; }
    Guid? UserId { get; }
    UserRole? Role { get; }
    bool IsSuperAdmin { get; }
    Guid? ClientId { get; }
    Guid? CandidateId { get; }
    void SetTenantId(Guid tenantId);
    void SetCurrentUser(Guid? userId, UserRole? role, Guid? tenantId, Guid? clientId = null, Guid? candidateId = null);
}

public interface IPasswordHasher
{
    string HashPassword(string password);
    bool VerifyPassword(string password, string passwordHash);
}

public interface IJwtTokenGenerator
{
    string GenerateToken(User user);
}

