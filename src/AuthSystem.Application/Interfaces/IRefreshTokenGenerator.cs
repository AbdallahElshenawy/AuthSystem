using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthSystem.Application.Interfaces
{
    public interface IRefreshTokenGenerator
    {
        (string token, DateTime expiration) GenerateRefreshToken();

    }
}
