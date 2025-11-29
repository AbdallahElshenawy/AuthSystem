namespace AuthSystem.Application.DTOs.Auth
{
    public record AuthResponse(
        Guid Id,
        string FirstName,
        string LastName,
        string Email,
        string Roles, // Comma-separated string of user roles
        string AccessToken,
        string RefreshToken);
}
