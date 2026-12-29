using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WeeklyPlanner.DTO.Auth;
using WeeklyPlanner.Models;
using WeeklyPlanner.Services.Emails;

namespace WeeklyPlanner.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class Auth : ControllerBase
    {
        private readonly SignInManager<User> _signInManager;
        private readonly UserManager<User> _userManager;
        private readonly IConfiguration _config;
        private readonly IEmailService _emailService;

        public Auth(SignInManager<User> signInManager, UserManager<User> userManager, IConfiguration configuration, IEmailService emailService)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _config = configuration;
            _emailService = emailService;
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
            await SendConfirmationEmail(user);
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
        //Email confimation
        
        [HttpGet("confirm-email")]
        public async Task<ActionResult> ConfirmEmail(string userId, string token)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if(user == null)
            {
                return Problem(title: "Invalid confirmation link", statusCode:400);
            }
            var confrim = await _userManager.ConfirmEmailAsync(user, token);
            
            if(!confrim.Succeeded)
            {
                return Problem(title: "Invalid confirmation link", statusCode: 400);
            }
            return Ok("Email confrimed");
        }

        [HttpPost("resend-confirmation")]
        public async Task<ActionResult> ResendConfirmation(ResendConfirmationRequest request)
        {
            var email = request.Email.Trim().ToLowerInvariant();
            var user = await _userManager.FindByEmailAsync(email);

            if (user != null && !user.EmailConfirmed)
            {
                await SendConfirmationEmail(user);
            }

            return Ok("If that account exists and is not confirmed yet, a new email was sent.");
        }

        [HttpPost("forgot-password")]
        public async Task<ActionResult> ForgotPassword(ForgotPasswordRequest request)
        {
            var email = request.Email.Trim();
            var user = await _userManager.FindByEmailAsync(email);
            if(user == null || !user.EmailConfirmed)
            {
                return Ok("If an account exists for that email, we've sent a reset link.");
            }
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var baseUrl = _config["Client:BaseUrl"];
            string link = $"{baseUrl}/reset-password?email={Uri.EscapeDataString(email)}&token={Uri.EscapeDataString(token)}";
            await _emailService.SendAsync(email, "Reset you password", $"click this link {link}",HttpContext.RequestAborted);
            return Ok("If an account exists for that email, we've sent a reset link.");
        }


        [HttpPost("reset-password")]
        public async Task<ActionResult> ResetPassword(ResetPasswordRequest request)
        {
            var email = request.Email.Trim() ;
            var user = await _userManager.FindByEmailAsync(email);
            if(user == null || !user.EmailConfirmed)
            {
                return Problem(title: "Invalid or expired reset link", statusCode: 400);
            }
            var result = await _userManager.ResetPasswordAsync(user, request.Token, request.NewPassword);
            if(!result.Succeeded)
            {
                return Problem(title: "Invalid or expired reset link", statusCode: 400);
            }
            return Ok("Password updated");
        }

        private async Task SendConfirmationEmail(User user)
        {
            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            string link = $"https://localhost:7108/api/auth/confirm-email?userId={user.Id}&token={Uri.EscapeDataString(token)}";
            await _emailService.SendAsync(user.Email!, "Confirm your email", $"Click this link to confirm your email: {link}", HttpContext.RequestAborted);
        }

    }
}
