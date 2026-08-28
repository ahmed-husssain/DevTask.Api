using TaskManagment.Api.DTOs.Auth;

namespace TaskManagment.Api.Services
{
    public interface IAuthService
    {
        Task<AuthResponseDto?> RegisterAsync(RegisterDto dto);
        Task<AuthResponseDto?> LoginAsync(LoginDto dto);
        Task<UserResponseDto?> GetUserProfileAsync(int userId);
    }
}
