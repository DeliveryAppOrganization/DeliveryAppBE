using Delivery.Services.AutoMapperProfiles;
using Delivery.Services.Interfaces;
using Delivery.Services.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Delivery.Services.Configuration
{
    public class Dependencies
    {
        public static void Register(IServiceCollection services)
        {
            // Register application services
            services.AddScoped<IJwtService, JwtService>();
            services.AddScoped<IOrderService, OrderService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IUserContextService, UserContextService>();
            services.AddScoped<IUserService, UserSerwice>();

            // Register AutoMapper profiles
            services.AddAutoMapper(
                typeof(OrderServiceProfile),
                typeof(UserServiceProfile)
            );
        }
    }
}
