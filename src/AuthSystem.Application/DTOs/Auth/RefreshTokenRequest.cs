using System.ComponentModel.DataAnnotations;

namespace AuthSystem.Application.DTOs.Auth
{
    public record RefreshTokenRequest(
         [Required] string RefreshToken
     );
}
