using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthSystem.Infrastructure.Helpers
{
    public class JwtSettings
    {
        public const string SectionName = "JwtSettings";

        public string Key { get; init; } = string.Empty;
        public string Issuer { get; init; } = string.Empty;
        public string Audience { get; init; } = string.Empty;
        public int ExpirationMinutes { get; init; }
        public int RefreshTokenValidityDays { get; set; }

    }
}