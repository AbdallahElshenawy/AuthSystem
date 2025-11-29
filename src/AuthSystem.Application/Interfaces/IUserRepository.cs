
using AuthSystem.Domain.Entities;

namespace AuthSystem.Application.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetUserByEmailAsync(string email);
        Task<User?> GetUserByIdAsync(Guid id);
        Task<User> AddUserAsync(User user);
        Task UpdateUserAsync(User user);
        Task<User?> GetUserByRefreshTokenAsync(string refreshToken); 
        Task<List<User>> GetAllUsersAsync();
        Task<bool> DeleteUserAsync(Guid id); // Soft delete
        Task<bool> UserExistsAsync(Guid id);
    }
}
