using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TatooDom.Api.Dtos;
using TatooDom.Api.Interfaces;

namespace TatooDom.Api.Controlleurs
{
    [ApiController]
    [Authorize]
    [Route("api/auth")]
    public class AuthControlleur : ControllerBase
    {
        private readonly IAuthService _authService;
        public AuthControlleur(IAuthService authService)
        {
            _authService = authService;
        }

        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> Register(AuthRequest request)
        {
            var result = await _authService.RegisterAsync(request);
            return result.Succeeded ? Ok(result) : BadRequest(result.Errors);
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login(AuthRequest request)
        {
            var result = await _authService.LoginAsync(request);
            return result ? Ok() : Unauthorized();
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            await _authService.LogoutAsync();
            return Ok();
        }
        [HttpGet("me")]
        public IActionResult Me()
        {
            string? email = User.Identity?.Name;

            var reponse = new
            {
                Email = email
            };
            return Ok(reponse);
        }
    }

}

