using CampusStudy.Models;
using CampusStudy.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CampusStudy.Controllers.Api
{
    [ApiController]
    [Route("api/auth")]
    public class AuthApiController : ControllerBase
    {
        private readonly UserManager<IdentityUser> _users;
        private readonly TokenService _tokens;

        public AuthApiController(UserManager<IdentityUser> users, TokenService tokens)
        {
            _users = users;
            _tokens = tokens;
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginInput input)
        {
            var user = await _users.FindByEmailAsync(input.Email);
            if (user == null || !await _users.CheckPasswordAsync(user, input.Password))
            {
                return Unauthorized(new { message = "Invalid email or password." });
            }

            var roles = await _users.GetRolesAsync(user);
            var token = _tokens.CreateToken(user, roles);
            return Ok(new { token });
        }
    }
}
