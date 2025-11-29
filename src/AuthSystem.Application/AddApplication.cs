using AuthSystem.Application.Services.Admin;
using AuthSystem.Application.Services.Auth;
using AuthSystem.Application.Services.OtpGenerator;
using Microsoft.Extensions.DependencyInjection;

namespace AuthSystem.Application
{
    public static class AddApplication
    {
        public static IServiceCollection AddApplicationService(this IServiceCollection services)
        {
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IOtpGenerator, OtpGenerator>();
            services.AddScoped<IAdminService, AdminService>();

            return services;
        }
    }
}
