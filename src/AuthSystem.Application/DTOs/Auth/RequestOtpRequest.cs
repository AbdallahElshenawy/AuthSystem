using System.ComponentModel.DataAnnotations;

namespace AuthSystem.Application.DTOs.Auth
{
    public record RequestOtpRequest
        (
         [Required, EmailAddress] string Email
        );
}
