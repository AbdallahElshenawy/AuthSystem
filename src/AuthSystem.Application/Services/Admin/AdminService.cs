using AuthSystem.Application.DTOs.Admin;
using AuthSystem.Application.Interfaces;
using AuthSystem.Domain.Entities;

namespace AuthSystem.Application.Services.Admin
{
    public class AdminService : IAdminService
    {
        private readonly IUserRepository _userRepository;
        private readonly IRoleRepository _roleRepository;

        public AdminService(IUserRepository userRepository, IRoleRepository roleRepository)
        {
            _userRepository = userRepository;
            _roleRepository = roleRepository;
        }

        public async Task<List<UserListResponse>> GetAllUsersAsync()
        {
            var users = await _userRepository.GetAllUsersAsync();

            return users.Select(u => new UserListResponse(
                u.Id,
                u.FirstName,
                u.LastName,
                u.Email,
                u.IsEmailVerified,
                u.Roles.Select(r => r.Name).ToList(),
                u.CreatedAt
            )).ToList();
        }

        public async Task<UserDetailsResponse?> GetUserByIdAsync(Guid id)
        {
            var user = await _userRepository.GetUserByIdAsync(id);
            if (user == null) return null;

            return new UserDetailsResponse(
                user.Id,
                user.FirstName,
                user.LastName,
                user.Email,
                user.IsEmailVerified,
                user.Roles.Select(r => new RoleDto(r.Id, r.Name)).ToList(),
                user.CreatedAt,
                user.UpdatedAt
            );
        }

        public async Task<bool> UpdateUserAsync(Guid id, UpdateUserRequest request)
        {
            var user = await _userRepository.GetUserByIdAsync(id);
            if (user == null)
                throw new ApplicationException("User not found");

            // Check if email is being changed and if new email already exists
            if (user.Email != request.Email)
            {
                var existingUser = await _userRepository.GetUserByEmailAsync(request.Email);
                if (existingUser != null)
                    throw new ApplicationException("Email already in use");
            }

            user.FirstName = request.FirstName;
            user.LastName = request.LastName;
            user.Email = request.Email;

            await _userRepository.UpdateUserAsync(user);
            return true;
        }

        public async Task<bool> DeleteUserAsync(Guid id)
        {
            return await _userRepository.DeleteUserAsync(id);
        }

        public async Task<List<RoleDto>> GetAllRolesAsync()
        {
            var roles = await _roleRepository.GetAllRolesAsync();
            return roles.Select(r => new RoleDto(r.Id, r.Name)).ToList();
        }

        public async Task<RoleDto> CreateRoleAsync(CreateRoleRequest request)
        {
            if (await _roleRepository.RoleExistsAsync(request.Name))
                throw new ApplicationException($"Role '{request.Name}' already exists");

            var role = new Role
            {
                Name = request.Name
            };

            await _roleRepository.AddRoleAsync(role);

            return new RoleDto(role.Id, role.Name);
        }

        public async Task<bool> DeleteRoleAsync(Guid roleId)
        {
            var role = await _roleRepository.GetRoleByIdAsync(roleId);
            if (role == null)
                throw new ApplicationException("Role not found");

            // Prevent deletion of default roles
            if (role.Name == "User" || role.Name == "Admin")
                throw new ApplicationException("Cannot delete default system roles");

            return await _roleRepository.DeleteRoleAsync(roleId);
        }

        public async Task<bool> AddRoleToUserAsync(Guid userId, string roleName)
        {
            var user = await _userRepository.GetUserByIdAsync(userId);
            if (user == null)
                throw new ApplicationException("User not found");

            var role = await _roleRepository.GetRoleByNameAsync(roleName);
            if (role == null)
                throw new ApplicationException($"Role '{roleName}' not found");

            if (user.Roles.Any(r => r.Id == role.Id))
                throw new ApplicationException($"User already has the '{roleName}' role");

            user.Roles.Add(role);
            await _userRepository.UpdateUserAsync(user);

            return true;
        }

        public async Task<bool> RemoveRoleFromUserAsync(Guid userId, string roleName)
        {
            var user = await _userRepository.GetUserByIdAsync(userId);
            if (user == null)
                throw new ApplicationException("User not found");

            var role = user.Roles.FirstOrDefault(r => r.Name.ToLower() == roleName.ToLower());
            if (role == null)
                throw new ApplicationException($"User does not have the '{roleName}' role");

            // Prevent removing the last role from a user
            if (user.Roles.Count == 1)
                throw new ApplicationException("Cannot remove the last role from a user. Assign another role first.");

            user.Roles.Remove(role);
            await _userRepository.UpdateUserAsync(user);

            return true;
        }

        public async Task<List<string>> GetUserRolesAsync(Guid userId)
        {
            var user = await _userRepository.GetUserByIdAsync(userId);
            if (user == null)
                throw new ApplicationException("User not found");

            return user.Roles.Select(r => r.Name).ToList();
        }
    }
}