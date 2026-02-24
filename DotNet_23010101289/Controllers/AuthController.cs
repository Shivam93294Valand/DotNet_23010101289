using DotNet_23010101289.Dtos;
using DotNet_23010101289.Models;
using Microsoft.AspNetCore.Http;
using DotNet_23010101289.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace DotNet_23010101289.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [AllowAnonymous]
        [HttpPost("Login")]
        public async Task<ActionResult> Login(Users user)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var token = await _authService.LoginAsync(user.Email, user.Password);
            if (token == null)
            {
                return Unauthorized();
            }
            return Ok(new AuthResponse { token = token });
        }
    }
}