namespace AuthSystem.Application.DTOs.Admin
{
    public record UserListResponse(
        Guid Id,
        string FirstName,
        string LastName,
        string Email,
        bool IsEmailVerified,
        List<string> Roles,
        DateTime CreatedAt
    );

    public record UserDetailsResponse(
        Guid Id,
        string FirstName,
        string LastName,
        string Email,
        bool IsEmailVerified,
        List<RoleDto> Roles,
        DateTime CreatedAt,
        DateTime? UpdatedAt
    );

    public record RoleDto(
        Guid Id,
        string Name
    );

    public record AddRoleToUserRequest(
        Guid UserId,
        string RoleName
    );

    public record RemoveRoleFromUserRequest(
        Guid UserId,
        string RoleName
    );

    public record CreateRoleRequest(
        string Name
    );

    public record UpdateUserRequest(
        string FirstName,
        string LastName,
        string Email
    );
}