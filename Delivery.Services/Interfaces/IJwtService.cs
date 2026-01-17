using Delivery.Model.Entities;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Delivery.Services.Interfaces
{
    public interface IJwtService
    {
        public JwtSecurityToken GenerateJwt(AppUser user);
        public string WriteToken(JwtSecurityToken token);
        public ClaimsPrincipal? ValidateJwt(string token);
        public string? GetUserIdFromToken(string token);
    }
}
