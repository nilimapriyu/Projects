using BE.Common;
using BE.Entities;
using BE.Models;
using BE.Repositories;
using BE.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace BE.Tests;

[TestFixture]
public class AuthServiceTests
{
    private Mock<IUserRepository> _userRepositoryMock;
    private IConfiguration _configuration;
    private Mock<ILogger<AuthService>> _loggerMock;
    private AuthService _authService;

    [SetUp]
    public void Setup()
    {
        _userRepositoryMock = new Mock<IUserRepository>();
        _loggerMock = new Mock<ILogger<AuthService>>();

        var settings = new Dictionary<string, string?>
        {
            { "Jwt:Key", "ThisIsMyVeryLongSecretKeyForTesting123456" }, // 32+ characters
            { "Jwt:Issuer", "TestIssuer" },
            { "Jwt:Audience", "TestAudience" }
        };
        _configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(settings)
            .Build();

        _authService = new AuthService(_userRepositoryMock.Object, _configuration, _loggerMock.Object);
    }

    #region RegisterAsync Tests

    [Test]
    public async Task RegisterAsync_WhenEmailAlreadyExists_ReturnsNull()
    {
        // Arrange
        var registerDto = new RegisterDto
        {
            Name = "Milu Test",
            Email = "milu@test.com",
            Password = "Password@123",
            Role = UserRole.User,
            PhoneNumber = "9876543210"
        };

        var existingUser = new UserEntity
        {
            Id = Guid.NewGuid(),
            Name = "Existing User",
            Email = "milu@test.com"
        };

        _userRepositoryMock.Setup(repo => repo.GetByEmailAsync(registerDto.Email)).ReturnsAsync(existingUser);

        // Act
        var result = await _authService.RegisterAsync(registerDto);

        // Assert
        Assert.That(result, Is.Null);
        _userRepositoryMock.Verify(repo => repo.CreateAsync(It.IsAny<UserEntity>()), Times.Never);
    }

    [Test]
    public async Task RegisterAsync_WhenValidCustomer_CreatesUserAndReturnsDtoWithToken()
    {
        // Arrange
        var registerDto = new RegisterDto
        {
            Name = "Customer Test",
            Email = "customer@test.com",
            Password = "Password@123",
            Role = UserRole.User,
            PhoneNumber = "9876543210"
        };

        _userRepositoryMock.Setup(repo => repo.GetByEmailAsync(registerDto.Email)).ReturnsAsync((UserEntity?)null);
        _userRepositoryMock.Setup(repo => repo.CreateAsync(It.IsAny<UserEntity>()))
            .ReturnsAsync((UserEntity user) => user);

        // Act
        var result = await _authService.RegisterAsync(registerDto);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result!.Name, Is.EqualTo(registerDto.Name));
        Assert.That(result.Email, Is.EqualTo(registerDto.Email.ToLower().Trim()));
        Assert.That(result.Role, Is.EqualTo(UserRole.User));
        Assert.That(result.Token, Is.Not.Null.And.Not.Empty);
        Assert.That(result.RefreshToken, Is.Not.Null.And.Not.Empty);

        _userRepositoryMock.Verify(repo => repo.CreateAsync(It.Is<UserEntity>(u => u.Email == registerDto.Email.ToLower().Trim())), Times.Once);
        _userRepositoryMock.Verify(repo => repo.AddDeliveryProfileAsync(It.IsAny<DeliveryProfileEntity>()), Times.Never);
    }

    [Test]
    public async Task RegisterAsync_WhenDeliveryPartner_CreatesUserAndAddsDeliveryProfile()
    {
        // Arrange
        var registerDto = new RegisterDto
        {
            Name = "Rider Test",
            Email = "rider@test.com",
            Password = "Password@123",
            Role = UserRole.DeliveryPartner,
            PhoneNumber = "9876543210",
            VehicleNumber = "MH-12-AB-1234"
        };

        _userRepositoryMock.Setup(repo => repo.GetByEmailAsync(registerDto.Email)).ReturnsAsync((UserEntity?)null);
        _userRepositoryMock.Setup(repo => repo.CreateAsync(It.IsAny<UserEntity>()))
            .ReturnsAsync((UserEntity user) => user);

        // Act
        var result = await _authService.RegisterAsync(registerDto);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result!.Role, Is.EqualTo(UserRole.DeliveryPartner));
        Assert.That(result.Token, Is.Not.Null.And.Not.Empty);

        _userRepositoryMock.Verify(repo => repo.CreateAsync(It.IsAny<UserEntity>()), Times.Once);
        _userRepositoryMock.Verify(repo => repo.AddDeliveryProfileAsync(It.Is<DeliveryProfileEntity>(p => p.VehicleNumber == registerDto.VehicleNumber && p.IsAvailable)), Times.Once);
    }

    #endregion

    #region LoginAsync Tests

    [Test]
    public async Task LoginAsync_WhenUserNotFound_ReturnsNull()
    {
        // Arrange
        var loginDto = new LoginDto { Email = "nobody@test.com", Password = "Password@123" };
        _userRepositoryMock.Setup(repo => repo.GetByEmailAsync(loginDto.Email)).ReturnsAsync((UserEntity?)null);

        // Act
        var result = await _authService.LoginAsync(loginDto);

        // Assert
        Assert.That(result, Is.Null);
        _userRepositoryMock.Verify(repo => repo.UpdateAsync(It.IsAny<UserEntity>()), Times.Never);
    }

    [Test]
    public async Task LoginAsync_WhenPasswordIsWrong_ReturnsNull()
    {
        // Arrange
        var user = new UserEntity
        {
            Id = Guid.NewGuid(),
            Name = "Milu Test",
            Email = "milu@test.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password@123"),
            Role = UserRole.User,
            PhoneNumber = "9876543210"
        };
        var loginDto = new LoginDto { Email = "milu@test.com", Password = "WrongPassword" };

        _userRepositoryMock.Setup(repo => repo.GetByEmailAsync(loginDto.Email)).ReturnsAsync(user);

        // Act
        var result = await _authService.LoginAsync(loginDto);

        // Assert
        Assert.That(result, Is.Null);
        _userRepositoryMock.Verify(repo => repo.UpdateAsync(It.IsAny<UserEntity>()), Times.Never);
    }

    [Test]
    public async Task LoginAsync_WhenCredentialsValid_ReturnsUserDtoWithTokens()
    {
        // Arrange
        var user = new UserEntity
        {
            Id = Guid.NewGuid(),
            Name = "Milu Test",
            Email = "milu@test.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password@123"),
            Role = UserRole.User,
            PhoneNumber = "9876543210",
            ProfileImageUrl = "http://img/milu.png",
            RefreshToken = "old-refresh-token"
        };
        var loginDto = new LoginDto { Email = "milu@test.com", Password = "Password@123" };

        _userRepositoryMock.Setup(repo => repo.GetByEmailAsync(loginDto.Email)).ReturnsAsync(user);

        // Act
        var result = await _authService.LoginAsync(loginDto);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result!.Email, Is.EqualTo(user.Email));
        Assert.That(result.Role, Is.EqualTo(user.Role));
        Assert.That(result.Token, Is.Not.Null.And.Not.Empty);
        Assert.That(result.RefreshToken, Is.Not.Empty);
        Assert.That(result.ProfileImageUrl, Is.EqualTo(user.ProfileImageUrl));
        Assert.That(result.PhoneNumber, Is.EqualTo(user.PhoneNumber));
        Assert.That(result.Id, Is.EqualTo(user.Id));

        Assert.That(result.RefreshToken, Is.Not.EqualTo("old-refresh-token"));
        Assert.That(user.RefreshToken, Is.EqualTo(result.RefreshToken));
        Assert.That(user.RefreshTokenExpiryTime, Is.Not.Null);
        Assert.That(user.RefreshTokenExpiryTime, Is.GreaterThan(DateTime.UtcNow));

        _userRepositoryMock.Verify(repo => repo.UpdateAsync(It.IsAny<UserEntity>()), Times.Once);
    }

    [Test]
    public async Task LoginAsync_WhenCredentialsValid_ReturnsJwtWithCorrectClaims()
    {
        // Arrange
        var user = new UserEntity
        {
            Id = Guid.NewGuid(),
            Name = "Milu Test",
            Email = "milu@test.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password@123"),
            Role = UserRole.User,
        };
        var loginDto = new LoginDto { Email = "milu@test.com", Password = "Password@123" };

        _userRepositoryMock.Setup(repo => repo.GetByEmailAsync(loginDto.Email)).ReturnsAsync(user);

        // Act
        var result = await _authService.LoginAsync(loginDto);

        // Assert
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(result!.Token);

        Assert.That(jwt.Issuer, Is.EqualTo("TestIssuer"));
        Assert.That(jwt.Audiences, Does.Contain("TestAudience"));
        Assert.That(jwt.Claims.First(c => c.Type == ClaimTypes.NameIdentifier).Value, Is.EqualTo(user.Id.ToString()));
        Assert.That(jwt.Claims.First(c => c.Type == ClaimTypes.Email).Value, Is.EqualTo(user.Email));
        Assert.That(jwt.Claims.First(c => c.Type == ClaimTypes.Role).Value, Is.EqualTo(user.Role.ToString()));
        Assert.That(jwt.ValidTo, Is.GreaterThan(DateTime.UtcNow));
    }

    #endregion

    #region RefreshTokenAsync & RevokeTokenAsync Tests

    [Test]
    public async Task RefreshTokenAsync_WhenAccessTokenInvalid_ReturnsNull()
    {
        // Arrange
        var tokenRequest = new TokenRequestDto
        {
            AccessToken = "invalid.access.token",
            RefreshToken = "some-refresh-token"
        };

        // Act
        var result = await _authService.RefreshTokenAsync(tokenRequest);

        // Assert
        Assert.That(result, Is.Null);
    }

    [Test]
    public async Task RefreshTokenAsync_WhenUserNotFoundOrRefreshTokenMismatch_ReturnsNull()
    {
        // Arrange - generate a valid token first
        var user = new UserEntity
        {
            Id = Guid.NewGuid(),
            Name = "Test User",
            Email = "test@test.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Pass123"),
            Role = UserRole.User,
            RefreshToken = "actual-refresh-token",
            RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7)
        };

        _userRepositoryMock.Setup(repo => repo.GetByEmailAsync(user.Email)).ReturnsAsync(user);
        var loginResult = await _authService.LoginAsync(new LoginDto { Email = user.Email, Password = "Pass123" });

        // Act with mismatched refresh token
        _userRepositoryMock.Setup(repo => repo.GetByIdAsync(user.Id)).ReturnsAsync(user);
        var result = await _authService.RefreshTokenAsync(new TokenRequestDto
        {
            AccessToken = loginResult!.Token,
            RefreshToken = "wrong-refresh-token"
        });

        // Assert
        Assert.That(result, Is.Null);
    }

    [Test]
    public async Task RefreshTokenAsync_WhenTokenAndRefreshTokenValid_ReturnsUpdatedTokens()
    {
        // Arrange
        var user = new UserEntity
        {
            Id = Guid.NewGuid(),
            Name = "Test User",
            Email = "test@test.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Pass123"),
            Role = UserRole.User
        };

        _userRepositoryMock.Setup(repo => repo.GetByEmailAsync(user.Email)).ReturnsAsync(user);
        var loginResult = await _authService.LoginAsync(new LoginDto { Email = user.Email, Password = "Pass123" });

        var tokenRequest = new TokenRequestDto
        {
            AccessToken = loginResult!.Token,
            RefreshToken = loginResult.RefreshToken
        };

        _userRepositoryMock.Setup(repo => repo.GetByIdAsync(user.Id)).ReturnsAsync(user);

        // Act
        var result = await _authService.RefreshTokenAsync(tokenRequest);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result!.Id, Is.EqualTo(user.Id));
        Assert.That(result.Token, Is.Not.Null.And.Not.Empty);
        Assert.That(result.RefreshToken, Is.Not.Null.And.Not.Empty);
        _userRepositoryMock.Verify(repo => repo.UpdateAsync(It.IsAny<UserEntity>()), Times.AtLeast(2));
    }

    [Test]
    public async Task RevokeTokenAsync_WhenUserExists_ClearsRefreshTokenAndReturnsTrue()
    {
        // Arrange
        var user = new UserEntity
        {
            Id = Guid.NewGuid(),
            Name = "User To Revoke",
            Email = "revoke@test.com",
            RefreshToken = "active-token",
            RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7)
        };

        _userRepositoryMock.Setup(repo => repo.GetByIdAsync(user.Id)).ReturnsAsync(user);

        // Act
        var result = await _authService.RevokeTokenAsync(user.Id);

        // Assert
        Assert.That(result, Is.True);
        Assert.That(user.RefreshToken, Is.Null);
        Assert.That(user.RefreshTokenExpiryTime, Is.Null);
        _userRepositoryMock.Verify(repo => repo.UpdateAsync(user), Times.Once);
    }

    [Test]
    public async Task RevokeTokenAsync_WhenUserNotFound_ReturnsFalse()
    {
        // Arrange
        var userId = Guid.NewGuid();
        _userRepositoryMock.Setup(repo => repo.GetByIdAsync(userId)).ReturnsAsync((UserEntity?)null);

        // Act
        var result = await _authService.RevokeTokenAsync(userId);

        // Assert
        Assert.That(result, Is.False);
        _userRepositoryMock.Verify(repo => repo.UpdateAsync(It.IsAny<UserEntity>()), Times.Never);
    }

    #endregion

    #region GetAllUsersAsync & UpdateUserAsync Tests

    [Test]
    public async Task GetAllUsersAsync_ReturnsAllUsersWithDeliveryProfileWhenApplicable()
    {
        // Arrange
        var deliveryUserId = Guid.NewGuid();
        var users = new List<UserEntity>
        {
            new UserEntity { Id = Guid.NewGuid(), Name = "Alice", Email = "alice@test.com", Role = UserRole.User },
            new UserEntity { Id = deliveryUserId, Name = "Bob", Email = "bob@test.com", Role = UserRole.DeliveryPartner }
        };

        var deliveryProfile = new DeliveryProfileEntity
        {
            DeliveryPartnerId = deliveryUserId,
            VehicleNumber = "MH-01-1234",
            IsAvailable = true
        };

        _userRepositoryMock.Setup(repo => repo.GetAllAsync()).ReturnsAsync(users);
        _userRepositoryMock.Setup(repo => repo.GetDeliveryProfileAsync(deliveryUserId)).ReturnsAsync(deliveryProfile);

        // Act
        var result = (await _authService.GetAllUsersAsync()).ToList();

        // Assert
        Assert.That(result.Count, Is.EqualTo(2));
        Assert.That(result[0].Name, Is.EqualTo("Alice"));
        Assert.That(result[1].Name, Is.EqualTo("Bob"));
        Assert.That(result[1].VehicleNumber, Is.EqualTo("MH-01-1234"));
        Assert.That(result[1].IsAvailable, Is.True);
    }

    [Test]
    public async Task UpdateUserAsync_WhenUserNotFound_ReturnsNull()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var updateDto = new UserUpdateDto { Name = "New Name", Email = "new@test.com", Role = "User" };
        _userRepositoryMock.Setup(repo => repo.GetByIdAsync(userId)).ReturnsAsync((UserEntity?)null);

        // Act
        var result = await _authService.UpdateUserAsync(userId, updateDto);

        // Assert
        Assert.That(result, Is.Null);
    }

    [Test]
    public void UpdateUserAsync_WhenEmailAlreadyUsedByOtherUser_ThrowsInvalidOperationException()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var existingUser = new UserEntity { Id = userId, Name = "Original", Email = "orig@test.com", Role = UserRole.User };
        var duplicateUser = new UserEntity { Id = Guid.NewGuid(), Name = "Other", Email = "duplicate@test.com", Role = UserRole.User };

        var updateDto = new UserUpdateDto { Name = "Updated", Email = "duplicate@test.com", Role = "User" };

        _userRepositoryMock.Setup(repo => repo.GetByIdAsync(userId)).ReturnsAsync(existingUser);
        _userRepositoryMock.Setup(repo => repo.GetByEmailAsync("duplicate@test.com")).ReturnsAsync(duplicateUser);

        // Act & Assert
        var ex = Assert.ThrowsAsync<InvalidOperationException>(async () => await _authService.UpdateUserAsync(userId, updateDto));
        Assert.That(ex.Message, Does.Contain("Email is already registered"));
    }

    [Test]
    public void UpdateUserAsync_WhenRoleIsInvalid_ThrowsArgumentException()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var existingUser = new UserEntity { Id = userId, Name = "Original", Email = "orig@test.com", Role = UserRole.User };
        var updateDto = new UserUpdateDto { Name = "Updated", Email = "orig@test.com", Role = "InvalidRoleName" };

        _userRepositoryMock.Setup(repo => repo.GetByIdAsync(userId)).ReturnsAsync(existingUser);
        _userRepositoryMock.Setup(repo => repo.GetByEmailAsync("orig@test.com")).ReturnsAsync(existingUser);

        // Act & Assert
        var ex = Assert.ThrowsAsync<ArgumentException>(async () => await _authService.UpdateUserAsync(userId, updateDto));
        Assert.That(ex.Message, Does.Contain("Invalid user role"));
    }

    [Test]
    public async Task UpdateUserAsync_WhenValid_UpdatesAndReturnsDto()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var existingUser = new UserEntity { Id = userId, Name = "Old Name", Email = "old@test.com", Role = UserRole.User };
        var updateDto = new UserUpdateDto { Name = "New Name", Email = "new@test.com", Role = "Hotel", ProfileImageUrl = "http://img/new.png" };

        _userRepositoryMock.Setup(repo => repo.GetByIdAsync(userId)).ReturnsAsync(existingUser);
        _userRepositoryMock.Setup(repo => repo.GetByEmailAsync("new@test.com")).ReturnsAsync((UserEntity?)null);

        // Act
        var result = await _authService.UpdateUserAsync(userId, updateDto);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result!.Name, Is.EqualTo("New Name"));
        Assert.That(result.Email, Is.EqualTo("new@test.com"));
        Assert.That(result.Role, Is.EqualTo(UserRole.Hotel));
        Assert.That(result.ProfileImageUrl, Is.EqualTo("http://img/new.png"));
        _userRepositoryMock.Verify(repo => repo.UpdateAsync(existingUser), Times.Once);
    }

    #endregion
}
