
using AuthSystem.Application.DTOs.Auth;

namespace AuthSystem.Application.Services.Auth
{
    public interface IAuthService
    {
        Task<AuthResponse> RegisterAsync(RegisterRequest request);

        Task<AuthResponse> LoginAsync(LoginRequest request);

        Task RequestOtpAsync(string email);
        Task<AuthResponse> VerifyOtpAsync(string email, string otp);

        Task<AuthResponse> RefreshTokenAsync(string refreshToken);

    }
}
