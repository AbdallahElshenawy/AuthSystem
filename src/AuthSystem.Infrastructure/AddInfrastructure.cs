using AuthSystem.Application.Interfaces;
using AuthSystem.Infrastructure.Data;
using AuthSystem.Infrastructure.Helpers;
using AuthSystem.Infrastructure.Implementation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace AuthSystem.Infrastructure
{
    public static class AddInfrastructure
    {
        public static IServiceCollection AddInfrastructureService(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            services.Configure<JwtSettings>(configuration.GetSection(JwtSettings.SectionName));

            services.Configure<EmailSettings>(configuration.GetSection(EmailSettings.SectionName));


            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IRoleRepository, RoleRepository>();

            services.AddSingleton<IPasswordHasher, PasswordHasher>();
            services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();
            services.AddSingleton<IRefreshTokenGenerator, RefreshTokenGenerator>();

            services.AddScoped<IEmailService, MailKitEmailService>(); 

            return services;
        }
    }
}
