using AuthSystem.Domain.Entities;

namespace AuthSystem.Application.Interfaces
{
    public interface IJwtTokenGenerator
    {
        string GenerateToken(User user);
    }
}
