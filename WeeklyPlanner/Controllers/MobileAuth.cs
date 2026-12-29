using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WeeklyPlanner.DTO;
using WeeklyPlanner.DTO.Auth;
using WeeklyPlanner.Models;
using WeeklyPlanner.Services.Tokens;
using WeeklyPlanner.Services.ExternalLogins;

namespace WeeklyPlanner.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class MobileAuth : ControllerBase
    {
        private readonly SignInManager<User> _signInManager;
        private readonly UserManager<User> _userManager;
        private readonly ITokenService _tokenService;
        private readonly IExternalLoginServices _externalLoginServices;

        public MobileAuth(SignInManager<User> signInManager, UserManager<User> userManager, ITokenService tokenService, IExternalLoginServices externalLoginServices)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _tokenService = tokenService;
            _externalLoginServices = externalLoginServices;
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
            var jwtToken = _tokenService.CreateToken(exist);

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
        //External Auth
        [HttpGet("mobile-google-login")]
        public IActionResult MobileGoogleLogin()
        {
            var properties = _signInManager.ConfigureExternalAuthenticationProperties("Google", Url.Action("MobileGoogleCallback"));
            return Challenge(properties, "Google");
        }
        [HttpGet("mobile-google-callback")]
        public async Task<IActionResult> MobileGoogleCallback()
        {
            var info = await _signInManager.GetExternalLoginInfoAsync();
            if (info == null)
            {
                return Problem(statusCode: 401, title: "Generic messege");
            }
            var user = await _externalLoginServices.ExternalLogin(info);
            if (user == null)
            {
                return Problem(statusCode: 401, title: "External login fail");
            }
            var token = _tokenService.CreateToken(user);
            await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);

            return Redirect($"weeklyplannermobile://login?token={token}");
        }

        [HttpGet("mobile-github-login")]
        public IActionResult MobileGitHubLogin()
        {
            var properties = _signInManager.ConfigureExternalAuthenticationProperties("GitHub", Url.Action("MobileGitHubCallback"));
            return Challenge(properties, "GitHub");
        }

        [HttpGet("mobile-github-callback")]
        public async Task<IActionResult> MobileGitHubCallback()
        {
            var info = await _signInManager.GetExternalLoginInfoAsync();
            if (info == null)
            {
                return Problem(statusCode: 401, title: "Generic messege");
            }
            var user = await _externalLoginServices.ExternalLogin(info);
            if (user == null)
            {
                return Problem(statusCode: 401, title: "External login fail");
            }
            var token = _tokenService.CreateToken(user);
            await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);

            return Redirect($"weeklyplannermobile://login?token={token}");
        }
    }
}
    