using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using WeeklyPlanner.DTO.Auth;
using WeeklyPlanner.Models;

namespace WeeklyPlanner.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class Auth : ControllerBase
    {
        private readonly SignInManager<User> _signInManager;
        private readonly UserManager<User> _userManager;
        private readonly IConfiguration _config;

        public Auth(SignInManager<User> signInManager, UserManager<User> userManager, IConfiguration configuration)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _config = configuration;
        }

        [HttpPost("register")]
        public async Task<ActionResult<RegisterUserResponse>> Register([FromBody] RegisterUserRequest request)
        {
            var email = request.Email.Trim().ToLowerInvariant();
            var exist = await _userManager.FindByEmailAsync(email);

            if (exist != null)
            {
                return Problem(statusCode: 409, title: "Email already registed");
            }
            var user = new User
            {
                UserName = email,
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = email
            };
            var result = await _userManager.CreateAsync(user, request.Password);
            if (!result.Succeeded)
            {
                return BadRequest(result.Errors);
            }

            var response = new RegisterUserResponse
            {
                Id = user.Id,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
            };

            return Ok(response);
        }
        [HttpPost("login")]
        public async Task<ActionResult<LoginUserResponse>> Login(LoginUserRequest request)
        {
            var email = request.Email.Trim().ToLowerInvariant();
            var exist = await _userManager.FindByEmailAsync(email);
            if (exist == null)
            {
                return Problem(statusCode: 401, title: "Invalide Email or Password");
            }

            var login = await _signInManager.PasswordSignInAsync(exist, request.Password, false, true);
            if (login.IsLockedOut)
            {
                return Problem(statusCode: 429, title: "To many attempts! Try later");
            }
            if (!login.Succeeded)
            {
                return Problem(statusCode: 401, title: "Invalide Email or Password");
            }
            var response = new LoginUserResponse
            {
                Id = exist.Id,
                Email = email,
                FirstName = exist.FirstName,
                LastName = exist.LastName,
            };

            return Ok(response);
        }
        [Authorize(AuthenticationSchemes = "Identity.Application,Bearer")]
        [HttpGet("me")]
        public async Task<ActionResult> Me()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized();
            }
            var response = new LoginUserResponse
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email!
            };
            return Ok(response);
        }
        [Authorize(AuthenticationSchemes = "Identity.Application")]
        [HttpPost("logout")]
        public async Task<ActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return Ok();
        }

    }
}
