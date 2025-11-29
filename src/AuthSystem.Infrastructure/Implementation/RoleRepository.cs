using AuthSystem.Application.Interfaces;
using AuthSystem.Domain.Entities;
using AuthSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AuthSystem.Infrastructure.Implementation
{
    public class RoleRepository(ApplicationDbContext context) : IRoleRepository
    {
        public async Task<Role?> GetRoleByIdAsync(Guid id)
        {
            return await context.Roles.FindAsync(id);
        }

        public async Task<Role?> GetRoleByNameAsync(string name)
        {
            return await context.Roles
                .FirstOrDefaultAsync(r => r.Name.ToLower() == name.ToLower());
        }

        public async Task AddRoleAsync(Role role)
        {
            await context.Roles.AddAsync(role);
            await context.SaveChangesAsync();
        }

        public async Task UpdateRoleAsync(Role role)
        {
            context.Roles.Update(role);
            await context.SaveChangesAsync();
        }

        public async Task<List<Role>> GetAllRolesAsync()
        {
            return await context.Roles
                .OrderBy(r => r.Name)
                .ToListAsync();
        }

        public async Task<bool> DeleteRoleAsync(Guid id)
        {
            var role = await context.Roles.FindAsync(id);
            if (role == null) return false;

            role.IsDeleted = true;
            await context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RoleExistsAsync(string name)
        {
            return await context.Roles
                .AnyAsync(r => r.Name.ToLower() == name.ToLower());
        }
    }
}