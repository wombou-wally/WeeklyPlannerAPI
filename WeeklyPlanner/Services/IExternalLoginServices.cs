using Microsoft.AspNetCore.Identity;
using WeeklyPlanner.Models;

namespace WeeklyPlanner.Services
{
    public interface IExternalLoginServices
    {
          Task<User?> ExternalLogin(ExternalLoginInfo info);
    }
}
