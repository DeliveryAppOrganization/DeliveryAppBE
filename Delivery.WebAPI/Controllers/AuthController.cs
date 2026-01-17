using Delivery.Model.DTO.Auth;
using Delivery.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Delivery.WebAPI.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : Controller
    {
        private readonly IAuthService _userService;

        public AuthController(IAuthService userService)
        {
            _userService = userService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromForm] RegistrationModel model)
        {
            try
            {
                var result = await _userService.RegisterUserAsync(model);

                if (result.Succeeded)
                    return Created();
                return Conflict(new { message = result.Errors });
            }
            catch
            {
                return StatusCode(500, new { message = "An error occurred. Please try again later." });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromForm] LoginModel model)
        {
            try
            {
                var token = await _userService.LoginUserAsync(model);
                return Ok(token);
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized(new { message = "Invalid credentials" });
            }
            catch
            {
                return StatusCode(500, new { message = "An error occurred. Please try again later." });
            }
        }
    }
}
