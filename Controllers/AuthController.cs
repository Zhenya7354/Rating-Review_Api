using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Rating.ReviewApi.Models;
using Rating.ReviewApi.Services;

namespace Rating.ReviewApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(IAuthService authService) : ControllerBase
    {
        [HttpPost("register")]
        public async Task<ActionResult<User?>> Register(UserDto request)
        {
            var user = await authService.RegisterAsync(request);
            if (user is null) return BadRequest("User already exists.");

            return Ok(user);
        }

        [HttpPost("login")]
        public async Task<ActionResult<string?>> Login(UserDto request)
        {
            var token = await authService.LoginAsync(request);
            if (token is null) return BadRequest("Invalid identifier or password");
            return Ok(token);
        }

        
    }
}
