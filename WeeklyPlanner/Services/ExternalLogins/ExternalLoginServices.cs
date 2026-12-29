using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using WeeklyPlanner.Models;

namespace WeeklyPlanner.Services.ExternalLogins
{
    public class ExternalLoginServices : IExternalLoginServices
    {
        private readonly UserManager<User> _userManager;
        public ExternalLoginServices(UserManager<User> userManager)
        {
            _userManager = userManager;
        }

        public async Task<User?> ExternalLogin(ExternalLoginInfo info)
        {
            var email = info.Principal.FindFirstValue(ClaimTypes.Email);
            if(email == null)
            {
                return null;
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
                    Email = email,
                    EmailConfirmed = true
                };
                var create = await _userManager.CreateAsync(user);
                if(!create.Succeeded)
                {
                    return null;
                }
                
            }
            if (user.EmailConfirmed == false)
            {
                return null;
            }
            await _userManager.AddLoginAsync(user, info);
            return user;
        }
    }
}
