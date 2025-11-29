using AuthSystem.Application.Interfaces;
using AuthSystem.Infrastructure.Helpers;
using Microsoft.Extensions.Options;
using System.Security.Cryptography;

namespace AuthSystem.Infrastructure.Implementation
{
    public class RefreshTokenGenerator : IRefreshTokenGenerator
    {
        private readonly JwtSettings _jwtSettings;

        public RefreshTokenGenerator(IOptions<JwtSettings> jwtOptions)
        {
            _jwtSettings = jwtOptions.Value;
        }

        public (string token, DateTime expiration) GenerateRefreshToken()
        {
            // 1. Generate a cryptographically random byte array
            var randomNumber = new byte[32];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomNumber);
            }

            // 2. Convert to a base64 URL-safe string
            var tokenString = Convert.ToBase64String(randomNumber)
                                     .Replace('+', '-') // Make it URL safe
                                     .Replace('/', '_')
                                     .Replace("=", ""); // Remove padding for cleaner URL usage

            // 3. Calculate expiration time (using a longer expiry than JWT, e.g., 7 days)
            var expirationTime = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenValidityDays);

            return (tokenString, expirationTime);
        }
    }
}