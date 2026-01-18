using AutoMapper;
using Delivery.Model.DTO.Auth;
using Delivery.Model.Entities;
using Delivery.Services.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace Delivery.Services.Services
{
    public class AuthService : IAuthService
    {
        private readonly IJwtService JwtService;
        private readonly UserManager<AppUser> UserManager;
        private readonly IMapper Mapper;

        public AuthService(IJwtService jwtService, UserManager<AppUser> userManager, IMapper mapper)
        {
            JwtService = jwtService;
            UserManager = userManager;
            Mapper = mapper;
        }

        public async Task<string> LoginUserAsync(LoginModel model)
        {
            AppUser? user = null;

            // Find user by email
            if (!string.IsNullOrEmpty(model.Email))
                user = await UserManager.FindByEmailAsync(model.Email);

            if (user == null)
                throw new UnauthorizedAccessException("Invalid email");
            if (!await UserManager.CheckPasswordAsync(user, model.Password))
                throw new UnauthorizedAccessException("Invalid password");

            var token = JwtService.GenerateJwt(user);

            return JwtService.WriteToken(token);
        }

        public async Task<string> RegisterUserAsync(RegistrationModel model)
        {
            var existingUser = await UserManager.FindByEmailAsync(model.Email);
            if (existingUser != null)
                throw new ArgumentException("User with this Email already exist");

            AppUser newUser = Mapper.Map<AppUser>(model);

            await UserManager.CreateAsync(newUser, model.Password);
            await UserManager.AddToRoleAsync(newUser, "User");

            // Reuturning token after registration
            var dbUser = await UserManager.FindByEmailAsync(model.Email);
            if (dbUser == null)
                throw new UnauthorizedAccessException("dbUser is null");

            var token = JwtService.GenerateJwt(dbUser);
            return JwtService.WriteToken(token);
        }
    }
}
