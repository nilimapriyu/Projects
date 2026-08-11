using BE.Models;

namespace BE.Services;

public interface IAuthService
{
    Task<UserDto?> RegisterAsync(RegisterDto registerDto);
    Task<UserDto?> LoginAsync(LoginDto loginDto);
    Task<UserDto?> RefreshTokenAsync(TokenRequestDto tokenRequestDto);
    Task<bool> RevokeTokenAsync(Guid userId);
    Task<IEnumerable<UserDto>> GetAllUsersAsync();
    Task<UserDto?> UpdateUserAsync(Guid id, UserUpdateDto updateDto);
}
