namespace AuthSystem.Domain.Entities
{
    public class User : BaseEntity
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        // Nullable because a user might register via Social Auth or Magic Link initially
        public string? PasswordHash { get; set; }

        public ICollection<Role> Roles { get; set; } = new HashSet<Role>();
        public bool IsEmailVerified { get; set; } = false;

        public string? OtpCode { get; set; }
        public DateTime? OtpExpiration { get; set; }

        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiryTime { get; set; }


        public void SetOtp(string otp, int expirationInMinutes = 5)
        {
            OtpCode = otp;
            OtpExpiration = DateTime.UtcNow.AddMinutes(expirationInMinutes);
        }

        public bool VerifyOtp(string otp)
        {
            if (OtpCode == otp && OtpExpiration > DateTime.UtcNow)
            {
                IsEmailVerified = true; 
                OtpCode = null; // Clear OTP after use
                return true;
            }
            return false;
        }
    }
}