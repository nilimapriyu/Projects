using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using RecruitmentCrm.Application.Common;
using RecruitmentCrm.Domain.Entities;
using RecruitmentCrm.Domain.Enums;

namespace RecruitmentCrm.Infrastructure.Services;

public class CurrentTenantService : ICurrentTenantService
{
    public Guid? TenantId { get; private set; }
    public Guid? UserId { get; private set; }
    public UserRole? Role { get; private set; }
    public bool IsSuperAdmin => Role == UserRole.SuperAdmin;
    public Guid? ClientId { get; private set; }
    public Guid? CandidateId { get; private set; }

    public void SetTenantId(Guid tenantId)
    {
        TenantId = tenantId;
    }

    public void SetCurrentUser(Guid? userId, UserRole? role, Guid? tenantId, Guid? clientId = null, Guid? candidateId = null)
    {
        UserId = userId;
        Role = role;
        if (tenantId.HasValue && tenantId.Value != Guid.Empty)
        {
            TenantId = tenantId.Value;
        }
        ClientId = clientId;
        CandidateId = candidateId;
    }
}

public class PasswordHasher : IPasswordHasher
{
    public string HashPassword(string password)
    {
        return BCrypt.Net.BCrypt.HashPassword(password);
    }

    public bool VerifyPassword(string password, string passwordHash)
    {
        return BCrypt.Net.BCrypt.Verify(password, passwordHash);
    }
}

public class JwtTokenGenerator : IJwtTokenGenerator
{
    private readonly string _secretKey;
    private readonly string _issuer;
    private readonly string _audience;

    public JwtTokenGenerator(string? secretKey = null, string? issuer = null, string? audience = null)
    {
        _secretKey = secretKey ?? "MultiCountryRecruitmentCrmSecretJwtKey2026!SecureKeyMustBeLongEnough";
        _issuer = issuer ?? "RecruitmentCrmApi";
        _audience = audience ?? "RecruitmentCrmApp";
    }

    public string GenerateToken(User user)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.UTF8.GetBytes(_secretKey);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email),
            new(ClaimTypes.Name, user.FullName),
            new(ClaimTypes.Role, user.Role.ToString()),
            new("OrganizationId", user.OrganizationId.ToString()),
            new("TimeZoneId", user.TimeZoneId)
        };

        if (user.ClientId.HasValue)
        {
            claims.Add(new Claim("ClientId", user.ClientId.Value.ToString()));
        }

        if (user.CandidateId.HasValue)
        {
            claims.Add(new Claim("CandidateId", user.CandidateId.Value.ToString()));
        }

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddDays(7),
            Issuer = _issuer,
            Audience = _audience,
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }
}

