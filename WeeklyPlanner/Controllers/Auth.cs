using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using WeeklyPlanner.DTO;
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
        [HttpPost("mobile-login")]
        public async Task<ActionResult> MobileLogin(LoginUserRequest request)
        {
            var email = request.Email.Trim().ToLowerInvariant();
            var exist = await _userManager.FindByEmailAsync(email);
            if (exist == null)
            {
                return Problem(statusCode: 401, title: "Invalide Email or Password");
            }
            var login = await _signInManager.CheckPasswordSignInAsync(exist, request.Password, true);
            if (login.IsLockedOut)
            {
                return Problem(statusCode: 429, title: "To many attempts! Try later");
            }
            if (!login.Succeeded)
            {
                return Problem(statusCode: 401, title: "Invalide Email or Password");
            }

            List<Claim> claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, exist.Id.ToString()),
                new Claim(ClaimTypes.Email , exist.Email!),
                new Claim(JwtRegisteredClaimNames.Jti,Guid.NewGuid().ToString())
            };
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(60),
                signingCredentials: credentials
            );
            var jwtToken = new JwtSecurityTokenHandler().WriteToken(token);
            var response = new MobileLoginResponse
            {
                Id = exist.Id,
                FirstName = exist.FirstName,
                LastName = exist.LastName,
                Email = exist.Email!,
                Token = jwtToken
            };
            return Ok(response);
        }

        [HttpGet("google-login")]
        public IActionResult GoogleLogin()
        {
            var properties = _signInManager.ConfigureExternalAuthenticationProperties("Google", Url.Action("GoogleCallback"));
            return Challenge(properties, "Google");
        }
        [HttpGet("google-callback")]
        public async Task<IActionResult> GoogleCallback()
        {
            var info = await _signInManager.GetExternalLoginInfoAsync();
            if (info == null)
            {
                return Problem(statusCode: 401, title: "Generic messege");
            }
            var result = await _signInManager.ExternalLoginSignInAsync(info.LoginProvider, info.ProviderKey, false, true);

            if (result.Succeeded)
            {
                return Redirect("https://localhost:5173");
            }
            
            var email = info.Principal.FindFirstValue(ClaimTypes.Email);
            if (email == null)
            {
                return Problem(statusCode: 401, title: "Invalide Email or Password");
            }
            email = email.Trim().ToLowerInvariant();
            var user = await _userManager.FindByEmailAsync(email);
            if(user == null)
            {
                user = new User
                {
                    UserName = email,
                    FirstName = info.Principal.FindFirstValue(ClaimTypes.GivenName) ?? "",
                    LastName = info.Principal.FindFirstValue(ClaimTypes.Surname) ?? "",
                    Email =email,
                    EmailConfirmed = true
                };
                var created = await _userManager.CreateAsync(user);
                if(!created.Succeeded)
                {
                    return BadRequest(created.Errors);
                }  
            }
            await _userManager.AddLoginAsync(user, info);
            await _signInManager.SignInAsync(user, false);
            return Redirect("https://localhost:5173");
        }
    }
}
