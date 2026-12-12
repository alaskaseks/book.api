using Microsoft.AspNetCore.Mvc;
using BookingApi.Application.DTO.Auth;
using BookingApi.Application.Services.Auth;

namespace BookingApi.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ApiControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest model)
        {
            await _authService.RegisterAsync(model);
            return Respond<object>(StatusCodes.Status201Created, "Registered. Check your email to confirm the address");
        }

        [HttpGet("confirm-email")]
        public async Task<IActionResult> ConfirmEmail([FromQuery] string token)
        {
            await _authService.ConfirmEmailAsync(token);
            return Respond<object>(StatusCodes.Status200OK, "Email confirmed. You can log in now");
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest model)
        {
            var result = await _authService.LoginAsync(model);
            return Respond(StatusCodes.Status200OK, "Ok", result);
        }
    }
}
