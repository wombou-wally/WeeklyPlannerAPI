using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WeeklyPlanner.Models;
using WeeklyPlanner.Services.ExternalLogins;

namespace WeeklyPlanner.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class ExternalAuth : ControllerBase
    {
        private readonly SignInManager<User> _signInManager;
        private readonly IExternalLoginServices _externalLoginServices;

        public ExternalAuth(SignInManager<User> signInManager, IExternalLoginServices externalLoginServices)
        {
            _signInManager = signInManager;
            _externalLoginServices = externalLoginServices;
        }
        //Google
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

            var user = await _externalLoginServices.ExternalLogin(info);
            await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);

            if (user == null)
            {
                return Problem(statusCode: 401, title: "External login fail");
            }
            await _signInManager.SignInAsync(user, false);
            return Redirect("https://localhost:5173");
        }
        //Github
        [HttpGet("github-login")]
        public IActionResult GitHubLogin()
        {
            var properties = _signInManager.ConfigureExternalAuthenticationProperties("GitHub", Url.Action("GitHubCallback"));
            return Challenge(properties, "GitHub");
        }
        [HttpGet("github-callback")]
        public async Task<IActionResult> GitHubCallback()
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
            var user = await _externalLoginServices.ExternalLogin(info);
            await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);

            if ( user == null)
            {
                return Problem(statusCode: 401, title: "External login fail");
            }
            await _signInManager.SignInAsync(user, false);
            return Redirect("https://localhost:5173");
        }
    }
}
