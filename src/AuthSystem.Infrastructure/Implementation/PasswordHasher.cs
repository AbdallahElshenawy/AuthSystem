using AuthSystem.Application.Interfaces;
using BCryptNet = BCrypt.Net.BCrypt;


namespace AuthSystem.Infrastructure.Implementation
{
    public class PasswordHasher : IPasswordHasher
    {
        public string HashPassword(string password)
        {
            // Use default workload factor (10) for strong, secure hashing.
            return BCryptNet.HashPassword(password);
        }

        public bool VerifyPassword(string providedPassword, string hashedPassword)
        {
            // The Verify method safely re-hashes the provided password and compares it to the stored hash.
            return BCryptNet.Verify(providedPassword, hashedPassword);
        }
    }
}