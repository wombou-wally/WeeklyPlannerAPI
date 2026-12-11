using Microsoft.EntityFrameworkCore;
using WeeklyPlanner.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace WeeklyPlanner.Data
{
    public class WeeklyDbContext : IdentityDbContext<User,IdentityRole<Guid>,Guid>
    {

        public WeeklyDbContext(DbContextOptions<WeeklyDbContext> options) : base(options)
        {
           
        }
    }
}
