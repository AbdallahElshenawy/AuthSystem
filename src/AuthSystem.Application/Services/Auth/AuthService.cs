using AuthSystem.Application.DTOs.Auth;
using AuthSystem.Application.Interfaces;
using AuthSystem.Application.Services.OtpGenerator;
using AuthSystem.Domain.Entities;

namespace AuthSystem.Application.Services.Auth
{
    public class AuthService(
        IUserRepository userRepository,
        IJwtTokenGenerator jwtTokenGenerator,
        IPasswordHasher passwordHasher,
        IOtpGenerator otpGenerator,
        IEmailService emailService,
        IRoleRepository roleRepository, 
        IRefreshTokenGenerator refreshTokenGenerator
        ) : IAuthService
    {
        public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
        {
            if (await userRepository.GetUserByEmailAsync(request.Email) != null)
            {
                throw new ApplicationException($"User registration failed: email {request.Email} already in use.");
            }

            var hashedPassword = passwordHasher.HashPassword(request.Password);

            var defaultUserRole = await roleRepository.GetRoleByNameAsync("User")
                ?? throw new ApplicationException("System configuration error: Default 'User' role not found.");
           
            var user = new User
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                PasswordHash = hashedPassword,
                Roles =[defaultUserRole]
            };

            await userRepository.AddUserAsync(user);

            var accessToken = jwtTokenGenerator.GenerateToken(user);

            var (refreshToken, refreshTokenExpiration) = refreshTokenGenerator.GenerateRefreshToken();
            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiryTime = refreshTokenExpiration;
            await userRepository.UpdateUserAsync(user);

            var rolesString = string.Join(", ", user.Roles.Select(r => r.Name));

            return new AuthResponse(
                user.Id,
                user.FirstName,
                user.LastName,
                user.Email,
                rolesString,
                accessToken,
                refreshToken
            );
        }

        public async Task<AuthResponse> LoginAsync(LoginRequest request)
        {
            var user = await userRepository.GetUserByEmailAsync(request.Email);
            if (user == null || user.PasswordHash == null)
            {
                throw new ApplicationException("Login failed: Invalid credentials.");
            }

            if (!passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
            {
                throw new ApplicationException("Login failed: Invalid credentials.");
            }

            var accessToken = jwtTokenGenerator.GenerateToken(user);

            var (refreshToken, refreshTokenExpiration) = refreshTokenGenerator.GenerateRefreshToken();
            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiryTime = refreshTokenExpiration;
            await userRepository.UpdateUserAsync(user);

            var rolesString = string.Join(", ", user.Roles.Select(r => r.Name));

            return new AuthResponse(
                user.Id,
                user.FirstName,
                user.LastName,
                user.Email,
                rolesString,
                accessToken,
                refreshToken
            );
        }

        public async Task RequestOtpAsync(string email)
        {
            var user = await userRepository.GetUserByEmailAsync(email);
            if (user == null)
            {
                return;
            }

            var otpCode = otpGenerator.GenerateOtp();

            user.SetOtp(otpCode);
            await userRepository.UpdateUserAsync(user);

            const string subject = "Your One-Time Login Code";
            var body = $"Hello {user.FirstName},\n\nYour one-time password (OTP) is: <b>{otpCode}</b>. This code expires in 5 minutes.";

            await emailService.SendEmailAsync(user.Email, subject, body, isHtml: true);
        }

        public async Task<AuthResponse> VerifyOtpAsync(string email, string otp)
        {
            var user = await userRepository.GetUserByEmailAsync(email)
                
                ?? throw new ApplicationException("Verification failed: User not found.");
           
            if (!user.VerifyOtp(otp))
            {
                throw new ApplicationException("Verification failed: Invalid or expired OTP code.");
            }

            var accessToken = jwtTokenGenerator.GenerateToken(user);

            var (refreshToken, refreshTokenExpiration) = refreshTokenGenerator.GenerateRefreshToken();
            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiryTime = refreshTokenExpiration;

            await userRepository.UpdateUserAsync(user);

            var rolesString = string.Join(", ", user.Roles.Select(r => r.Name));

            return new AuthResponse(
                user.Id,
                user.FirstName,
                user.LastName,
                user.Email,
                rolesString,
                accessToken,
                refreshToken
            );
        }

        public async Task<AuthResponse> RefreshTokenAsync(string refreshToken)
        {
            var user = await userRepository.GetUserByRefreshTokenAsync(refreshToken);

            if (user == null || user.RefreshTokenExpiryTime <= DateTime.UtcNow)
            {
                throw new ApplicationException("Token refresh failed: Invalid or expired refresh token.");
            }

            var newAccessToken = jwtTokenGenerator.GenerateToken(user);

            var (newRefreshToken, newRefreshTokenExpiration) = refreshTokenGenerator.GenerateRefreshToken();

            user.RefreshToken = newRefreshToken;
            user.RefreshTokenExpiryTime = newRefreshTokenExpiration;
            await userRepository.UpdateUserAsync(user);

            var rolesString = string.Join(", ", user.Roles.Select(r => r.Name));

            return new AuthResponse(
                user.Id,
                user.FirstName,
                user.LastName,
                user.Email,
                rolesString,
                newAccessToken,
                newRefreshToken
            );
        }
    }
}