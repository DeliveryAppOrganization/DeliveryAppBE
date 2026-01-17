using System.ComponentModel.DataAnnotations;

namespace Delivery.Model.DTO.Auth
{
    public class LoginModel
    {
        [EmailAddress]
        public string? Email { get; set; }
        public string Password { get; set; } = null!;
    }
}
