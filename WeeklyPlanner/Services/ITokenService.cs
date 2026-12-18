using WeeklyPlanner.Models;

namespace WeeklyPlanner.Services
{
    public interface ITokenService
    {
         string CreateToken(User user);
    }
}
