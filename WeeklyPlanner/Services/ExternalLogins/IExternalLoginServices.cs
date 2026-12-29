using Microsoft.AspNetCore.Identity;
using WeeklyPlanner.Models;

namespace WeeklyPlanner.Services.ExternalLogins
{
    public interface IExternalLoginServices
    {
          Task<User?> ExternalLogin(ExternalLoginInfo info);
    }
}
