using System.ComponentModel.DataAnnotations;

namespace AuthSystem.Application.DTOs.Auth
{
    public record VerifyOtpRequest
        (
         [Required, EmailAddress] string Email,
         [Required, StringLength(6, MinimumLength = 6)] string Otp
        );
}
