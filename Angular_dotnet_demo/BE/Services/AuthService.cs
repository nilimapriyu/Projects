using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BE.Common;
using BE.Entities;
using BE.Models;
using BE.Repositories;
using Microsoft.IdentityModel.Tokens;

namespace BE.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IConfiguration _configuration;

    private readonly ILogger<AuthService> _logger; // 👈 1. Ye line add karein

    public AuthService(IUserRepository userRepository, IConfiguration configuration, ILogger<AuthService> logger)
    {
        _userRepository = userRepository;
        _configuration = configuration;
        _logger = logger;
    }

       public async Task<UserDto?> RegisterAsync(RegisterDto registerDto)
    {
        var existingUser = await _userRepository.GetByEmailAsync(registerDto.Email);
        if (existingUser != null)
        {
            // 📝 Log: Email already exists warning
            _logger.LogWarning("Registration failed: Email {Email} is already registered.", registerDto.Email);
            return null;
        }

        var passwordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password);
        var user = new UserEntity
        {
            Id = Guid.NewGuid(),
            Name = registerDto.Name,
            Email = registerDto.Email.ToLower().Trim(),
            PasswordHash = passwordHash,
            Role = registerDto.Role,
            PhoneNumber = registerDto.PhoneNumber,
            RefreshToken = GenerateRefreshToken(),
            RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(Constants.TokenSettings.RefreshTokenExpiryDays),
            CreatedAt = DateTime.UtcNow
        };

        var createdUser = await _userRepository.CreateAsync(user);

        if (registerDto.Role == UserRole.DeliveryPartner)
        {
            var profile = new DeliveryProfileEntity
            {
                Id = Guid.NewGuid(),
                DeliveryPartnerId = createdUser.Id,
                VehicleNumber = registerDto.VehicleNumber ?? "N/A",
                IsAvailable = true
            };
            await _userRepository.AddDeliveryProfileAsync(profile);
        }

        // 📝 Log: User registered successfully
        _logger.LogInformation("New user registered successfully: UserId {UserId}, Role {Role}, Email {Email}", 
            createdUser.Id, createdUser.Role, createdUser.Email);

        var token = GenerateJwtToken(createdUser);
        return new UserDto
        {
            Id = createdUser.Id,
            Name = createdUser.Name,
            Email = createdUser.Email,
            Role = createdUser.Role,
            PhoneNumber = createdUser.PhoneNumber,
            ProfileImageUrl = createdUser.ProfileImageUrl,
            Token = token,
            RefreshToken = createdUser.RefreshToken ?? string.Empty
        };
    }

    public async Task<UserDto?> LoginAsync(LoginDto loginDto)
    {
        var user = await _userRepository.GetByEmailAsync(loginDto.Email);
        if (user == null || !BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash))
        {
            // 📝 Log: Invalid login attempt
            _logger.LogWarning("Failed login attempt for email: {Email}", loginDto.Email);
            return null;
        }

        user.RefreshToken = GenerateRefreshToken();
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(Constants.TokenSettings.RefreshTokenExpiryDays);
        await _userRepository.UpdateAsync(user);

        // 📝 Log: Login successful
        _logger.LogInformation("User logged in successfully: UserId {UserId}, Role {Role}, Email {Email}", 
            user.Id, user.Role, user.Email);

        var token = GenerateJwtToken(user);
        return new UserDto
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            Role = user.Role,
            Token = token,
            RefreshToken = user.RefreshToken ?? string.Empty,
            PhoneNumber = user.PhoneNumber,
            ProfileImageUrl = user.ProfileImageUrl
        };
    }

    public async Task<UserDto?> RefreshTokenAsync(TokenRequestDto tokenRequestDto)
    {
        var principal = GetPrincipalFromExpiredToken(tokenRequestDto.AccessToken);
        if (principal == null)
        {
            return null;
        }

        var userIdStr = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(userIdStr, out var userId))
        {
            return null;
        }

        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null || user.RefreshToken != tokenRequestDto.RefreshToken || user.RefreshTokenExpiryTime <= DateTime.UtcNow)
        {
            return null;
        }

        user.RefreshToken = GenerateRefreshToken();
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(Constants.TokenSettings.RefreshTokenExpiryDays);
        await _userRepository.UpdateAsync(user);

        var newAccessToken = GenerateJwtToken(user);
        return new UserDto
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            Role = user.Role,
            Token = newAccessToken,
            RefreshToken = user.RefreshToken ?? string.Empty,
            PhoneNumber = user.PhoneNumber,
            ProfileImageUrl = user.ProfileImageUrl
        };
    }

    public async Task<bool> RevokeTokenAsync(Guid userId)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null)
        {
            return false;
        }

        user.RefreshToken = null;
        user.RefreshTokenExpiryTime = null;
        await _userRepository.UpdateAsync(user);
        return true;
    }

    public async Task<IEnumerable<UserDto>> GetAllUsersAsync()
    {
        var users = await _userRepository.GetAllAsync();
        var dtos = new List<UserDto>();

        foreach (var user in users)
        {
            var dto = new UserDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role,
                ProfileImageUrl = user.ProfileImageUrl
            };

            if (user.Role == UserRole.DeliveryPartner)
            {
                var profile = await _userRepository.GetDeliveryProfileAsync(user.Id);
                if (profile != null)
                {
                    dto.VehicleNumber = profile.VehicleNumber;
                    dto.IsAvailable = profile.IsAvailable;
                }
            }

            dtos.Add(dto);
        }

        return dtos;
    }

    private string GenerateJwtToken(UserEntity user)
    {
        var jwtSettings = _configuration.GetSection("Jwt");
        var keyString = jwtSettings["Key"] ?? throw new InvalidOperationException("JWT Secret Key is missing");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyString));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Name),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role.ToString())
        };

        var token = new JwtSecurityToken(
            issuer: jwtSettings["Issuer"],
            audience: jwtSettings["Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(Constants.TokenSettings.AccessTokenExpiryMinutes),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private ClaimsPrincipal? GetPrincipalFromExpiredToken(string? token)
    {
        var jwtSettings = _configuration.GetSection("Jwt");
        var tokenValidationParameters = new TokenValidationParameters
        {
            ValidateAudience = true,
            ValidateIssuer = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"] ?? throw new InvalidOperationException())),
            ValidateLifetime = false,
            ValidIssuer = jwtSettings["Issuer"],
            ValidAudience = jwtSettings["Audience"]
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        try
        {
            var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out var securityToken);
            if (securityToken is not JwtSecurityToken jwtSecurityToken || 
                !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
            {
                return null;
            }
            return principal;
        }
        catch
        {
            return null;
        }
    }

    private string GenerateRefreshToken()
    {
        var randomNumber = new byte[64];
        using var rng = System.Security.Cryptography.RandomNumberGenerator.Create();
        rng.GetBytes(randomNumber);
        return Convert.ToBase64String(randomNumber);
    }

// for update user
    public async Task<UserDto?> UpdateUserAsync(
    Guid id,
    UserUpdateDto updateDto)
{
    var user = await _userRepository.GetByIdAsync(id);

    if (user == null)
    {
        return null;
    }

    var normalizedEmail = updateDto.Email.Trim().ToLower();

    var existingUser =
        await _userRepository.GetByEmailAsync(normalizedEmail);

    if (existingUser != null && existingUser.Id != id)
    {
        throw new InvalidOperationException(
            "Email is already registered");
    }

    if (!Enum.TryParse<UserRole>(
        updateDto.Role,
        true,
        out var role))
    {
        throw new ArgumentException(
            "Invalid user role");
    }

    user.Name = updateDto.Name.Trim();
    user.Email = normalizedEmail;
    user.Role = role;
    user.ProfileImageUrl = updateDto.ProfileImageUrl;

    await _userRepository.UpdateAsync(user);

    return new UserDto
    {
        Id = user.Id,
        Name = user.Name,
        Email = user.Email,
        Role = user.Role,
        ProfileImageUrl = user.ProfileImageUrl
    };
}
}
