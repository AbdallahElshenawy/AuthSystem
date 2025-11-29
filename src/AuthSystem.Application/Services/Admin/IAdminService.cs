using AuthSystem.Application.DTOs.Admin;

namespace AuthSystem.Application.Services.Admin
{
    public interface IAdminService
    {
        Task<List<UserListResponse>> GetAllUsersAsync();
        Task<UserDetailsResponse?> GetUserByIdAsync(Guid id);
        Task<bool> UpdateUserAsync(Guid id, UpdateUserRequest request);
        Task<bool> DeleteUserAsync(Guid id);

        Task<List<RoleDto>> GetAllRolesAsync();
        Task<RoleDto> CreateRoleAsync(CreateRoleRequest request);
        Task<bool> DeleteRoleAsync(Guid roleId);

        Task<bool> AddRoleToUserAsync(Guid userId, string roleName);
        Task<bool> RemoveRoleFromUserAsync(Guid userId, string roleName);
        Task<List<string>> GetUserRolesAsync(Guid userId);
    }
}