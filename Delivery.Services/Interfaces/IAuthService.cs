using Delivery.Model.DTO.Auth;
using Microsoft.AspNetCore.Identity;

namespace Delivery.Services.Interfaces
{
    public interface IAuthService
    {
        Task<IdentityResult> RegisterUserAsync(RegistrationModel model);
        Task<string> LoginUserAsync(LoginModel model);
    }
}
