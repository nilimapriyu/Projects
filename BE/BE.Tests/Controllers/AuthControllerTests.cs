using System.Security.Claims;
using BE.Common;
using BE.Controllers;
using BE.Models;
using BE.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using NUnit.Framework;

namespace BE.Tests.Controllers;

[TestFixture]
public class AuthControllerTests
{
    private Mock<IAuthService> _authServiceMock;
    private AuthController _controller;

    [SetUp]
    public void Setup()
    {
        _authServiceMock = new Mock<IAuthService>();
        _controller = new AuthController(_authServiceMock.Object);
    }

    private void SetUserContext(Guid userId, string role, string name = "Test User", string email = "test@test.com")
    {
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
            new Claim(ClaimTypes.Name, name),
            new Claim(ClaimTypes.Email, email),
            new Claim(ClaimTypes.Role, role)
        };
        var identity = new ClaimsIdentity(claims, "TestAuthType");
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(identity) }
        };
    }

    #region Register Tests

    [Test]
    public async Task Register_WhenModelStateInvalid_ReturnsBadRequest()
    {
        // Arrange
        _controller.ModelState.AddModelError("Email", "Email is required");
        var registerDto = new RegisterDto();

        // Act
        var result = await _controller.Register(registerDto);

        // Assert
        Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
    }

    [Test]
    public async Task Register_WhenServiceReturnsNull_ReturnsBadRequest()
    {
        // Arrange
        var registerDto = new RegisterDto { Email = "test@test.com", Password = "Pass" };
        _authServiceMock.Setup(s => s.RegisterAsync(registerDto)).ReturnsAsync((UserDto?)null);

        // Act
        var result = await _controller.Register(registerDto);

        // Assert
        Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
    }

    [Test]
    public async Task Register_WhenValid_ReturnsOkWithUserDto()
    {
        // Arrange
        var registerDto = new RegisterDto { Email = "test@test.com", Password = "Pass" };
        var userDto = new UserDto { Id = Guid.NewGuid(), Email = "test@test.com", Token = "jwt.token" };
        _authServiceMock.Setup(s => s.RegisterAsync(registerDto)).ReturnsAsync(userDto);

        // Act
        var result = await _controller.Register(registerDto);

        // Assert
        Assert.That(result, Is.InstanceOf<OkObjectResult>());
        var okResult = (OkObjectResult)result;
        Assert.That(okResult.Value, Is.SameAs(userDto));
    }

    #endregion

    #region Login Tests

    [Test]
    public async Task Login_WhenModelStateInvalid_ReturnsBadRequest()
    {
        // Arrange
        _controller.ModelState.AddModelError("Email", "Email is required");
        var loginDto = new LoginDto();

        // Act
        var result = await _controller.Login(loginDto);

        // Assert
        Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
    }

    [Test]
    public async Task Login_WhenInvalidCredentials_ReturnsUnauthorized()
    {
        // Arrange
        var loginDto = new LoginDto { Email = "test@test.com", Password = "Wrong" };
        _authServiceMock.Setup(s => s.LoginAsync(loginDto)).ReturnsAsync((UserDto?)null);

        // Act
        var result = await _controller.Login(loginDto);

        // Assert
        Assert.That(result, Is.InstanceOf<UnauthorizedObjectResult>());
    }

    [Test]
    public async Task Login_WhenValid_ReturnsOkWithUserDto()
    {
        // Arrange
        var loginDto = new LoginDto { Email = "test@test.com", Password = "Correct" };
        var userDto = new UserDto { Id = Guid.NewGuid(), Email = "test@test.com", Token = "jwt.token" };
        _authServiceMock.Setup(s => s.LoginAsync(loginDto)).ReturnsAsync(userDto);

        // Act
        var result = await _controller.Login(loginDto);

        // Assert
        Assert.That(result, Is.InstanceOf<OkObjectResult>());
        var okResult = (OkObjectResult)result;
        Assert.That(okResult.Value, Is.SameAs(userDto));
    }

    #endregion

    #region Refresh & Revoke & Validate Tests

    [Test]
    public async Task Refresh_WhenModelStateInvalid_ReturnsBadRequest()
    {
        // Arrange
        _controller.ModelState.AddModelError("Token", "Required");
        var result = await _controller.Refresh(new TokenRequestDto());

        // Assert
        Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
    }

    [Test]
    public async Task Refresh_WhenServiceReturnsNull_ReturnsBadRequest()
    {
        // Arrange
        var request = new TokenRequestDto { AccessToken = "acc", RefreshToken = "ref" };
        _authServiceMock.Setup(s => s.RefreshTokenAsync(request)).ReturnsAsync((UserDto?)null);

        // Act
        var result = await _controller.Refresh(request);

        // Assert
        Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
    }

    [Test]
    public async Task Refresh_WhenValid_ReturnsOkWithUserDto()
    {
        // Arrange
        var request = new TokenRequestDto { AccessToken = "acc", RefreshToken = "ref" };
        var userDto = new UserDto { Id = Guid.NewGuid(), Token = "new.token" };
        _authServiceMock.Setup(s => s.RefreshTokenAsync(request)).ReturnsAsync(userDto);

        // Act
        var result = await _controller.Refresh(request);

        // Assert
        Assert.That(result, Is.InstanceOf<OkObjectResult>());
        var okResult = (OkObjectResult)result;
        Assert.That(okResult.Value, Is.SameAs(userDto));
    }

    [Test]
    public async Task Revoke_WhenUserNotAuthenticated_ReturnsUnauthorized()
    {
        // Arrange
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(new ClaimsIdentity()) }
        };

        // Act
        var result = await _controller.Revoke();

        // Assert
        Assert.That(result, Is.InstanceOf<UnauthorizedResult>());
    }

    [Test]
    public async Task Revoke_WhenRevokeFails_ReturnsBadRequest()
    {
        // Arrange
        var userId = Guid.NewGuid();
        SetUserContext(userId, "User");
        _authServiceMock.Setup(s => s.RevokeTokenAsync(userId)).ReturnsAsync(false);

        // Act
        var result = await _controller.Revoke();

        // Assert
        Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
    }

    [Test]
    public async Task Revoke_WhenSuccess_ReturnsOk()
    {
        // Arrange
        var userId = Guid.NewGuid();
        SetUserContext(userId, "User");
        _authServiceMock.Setup(s => s.RevokeTokenAsync(userId)).ReturnsAsync(true);

        // Act
        var result = await _controller.Revoke();

        // Assert
        Assert.That(result, Is.InstanceOf<OkObjectResult>());
    }

    [Test]
    public void ValidateToken_ReturnsOkWithClaimDetails()
    {
        // Arrange
        var userId = Guid.NewGuid();
        SetUserContext(userId, "Admin", "Admin User", "admin@test.com");

        // Act
        var result = _controller.ValidateToken();

        // Assert
        Assert.That(result, Is.InstanceOf<OkObjectResult>());
    }

    [Test]
    public async Task GetAllUsers_ReturnsOkWithUsersList()
    {
        // Arrange
        var users = new List<UserDto> { new UserDto { Id = Guid.NewGuid(), Name = "User1" } };
        _authServiceMock.Setup(s => s.GetAllUsersAsync()).ReturnsAsync(users);

        // Act
        var result = await _controller.GetAllUsers();

        // Assert
        Assert.That(result, Is.InstanceOf<OkObjectResult>());
        var okResult = (OkObjectResult)result;
        Assert.That(okResult.Value, Is.SameAs(users));
    }

    #endregion

    #region UpdateUser Tests

    [Test]
    public async Task UpdateUser_WhenModelStateInvalid_ReturnsBadRequest()
    {
        // Arrange
        _controller.ModelState.AddModelError("Name", "Name required");
        var result = await _controller.UpdateUser(Guid.NewGuid(), new UserUpdateDto());

        // Assert
        Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
    }

    [Test]
    public async Task UpdateUser_WhenUnauthenticated_ReturnsUnauthorized()
    {
        // Arrange
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(new ClaimsIdentity()) }
        };

        // Act
        var result = await _controller.UpdateUser(Guid.NewGuid(), new UserUpdateDto());

        // Assert
        Assert.That(result, Is.InstanceOf<UnauthorizedResult>());
    }

    [Test]
    public async Task UpdateUser_WhenUserTriesToUpdateAnotherUserAndNotAdmin_ReturnsForbid()
    {
        // Arrange
        var currentUserId = Guid.NewGuid();
        var targetUserId = Guid.NewGuid();
        SetUserContext(currentUserId, "User");

        // Act
        var result = await _controller.UpdateUser(targetUserId, new UserUpdateDto());

        // Assert
        Assert.That(result, Is.InstanceOf<ForbidResult>());
    }

    [Test]
    public async Task UpdateUser_WhenUserNotFound_ReturnsNotFound()
    {
        // Arrange
        var userId = Guid.NewGuid();
        SetUserContext(userId, "User");
        var updateDto = new UserUpdateDto { Name = "New", Email = "new@test.com", Role = "User" };
        _authServiceMock.Setup(s => s.UpdateUserAsync(userId, updateDto)).ReturnsAsync((UserDto?)null);

        // Act
        var result = await _controller.UpdateUser(userId, updateDto);

        // Assert
        Assert.That(result, Is.InstanceOf<NotFoundObjectResult>());
    }

    [Test]
    public async Task UpdateUser_WhenEmailAlreadyRegistered_ReturnsConflict()
    {
        // Arrange
        var userId = Guid.NewGuid();
        SetUserContext(userId, "User");
        var updateDto = new UserUpdateDto { Name = "New", Email = "dupe@test.com", Role = "User" };
        _authServiceMock.Setup(s => s.UpdateUserAsync(userId, updateDto)).ThrowsAsync(new InvalidOperationException("Email is already registered"));

        // Act
        var result = await _controller.UpdateUser(userId, updateDto);

        // Assert
        Assert.That(result, Is.InstanceOf<ConflictObjectResult>());
    }

    [Test]
    public async Task UpdateUser_WhenInvalidRole_ReturnsBadRequest()
    {
        // Arrange
        var userId = Guid.NewGuid();
        SetUserContext(userId, "User");
        var updateDto = new UserUpdateDto { Name = "New", Email = "test@test.com", Role = "BadRole" };
        _authServiceMock.Setup(s => s.UpdateUserAsync(userId, updateDto)).ThrowsAsync(new ArgumentException("Invalid user role"));

        // Act
        var result = await _controller.UpdateUser(userId, updateDto);

        // Assert
        Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
    }

    [Test]
    public async Task UpdateUser_WhenValid_ReturnsOkWithUpdatedUser()
    {
        // Arrange
        var userId = Guid.NewGuid();
        SetUserContext(userId, "User");
        var updateDto = new UserUpdateDto { Name = "Updated", Email = "updated@test.com", Role = "User" };
        var updatedUser = new UserDto { Id = userId, Name = "Updated", Email = "updated@test.com" };

        _authServiceMock.Setup(s => s.UpdateUserAsync(userId, updateDto)).ReturnsAsync(updatedUser);

        // Act
        var result = await _controller.UpdateUser(userId, updateDto);

        // Assert
        Assert.That(result, Is.InstanceOf<OkObjectResult>());
        var okResult = (OkObjectResult)result;
        Assert.That(okResult.Value, Is.SameAs(updatedUser));
    }

    #endregion
}
