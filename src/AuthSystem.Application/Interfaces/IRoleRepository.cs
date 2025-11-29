using AuthSystem.Domain.Entities;

namespace AuthSystem.Application.Interfaces
{
    public interface IRoleRepository
    {
    
        Task<Role?> GetRoleByIdAsync(Guid id);
 
        Task<Role?> GetRoleByNameAsync(string name);

        Task AddRoleAsync(Role role);
       
        Task UpdateRoleAsync(Role role);

        Task<List<Role>> GetAllRolesAsync();
        Task<bool> DeleteRoleAsync(Guid id); // Soft delete
        Task<bool> RoleExistsAsync(string name);

    }
}