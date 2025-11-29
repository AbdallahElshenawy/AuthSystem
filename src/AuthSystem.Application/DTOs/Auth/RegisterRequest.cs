using System.ComponentModel.DataAnnotations;

namespace AuthSystem.Application.DTOs.Auth
{
    public record RegisterRequest(
         [Required] string FirstName,
         [Required] string LastName,
         [Required, EmailAddress] string Email,
         [Required, MinLength(8)] string Password
     );
}
