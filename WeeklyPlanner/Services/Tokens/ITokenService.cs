using WeeklyPlanner.Models;

namespace WeeklyPlanner.Services.Tokens
{
    public interface ITokenService
    {
         string CreateToken(User user);
    }
}
