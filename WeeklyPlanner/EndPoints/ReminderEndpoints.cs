using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using WeeklyPlanner.Data;
using WeeklyPlanner.DTO.Reminders;
using WeeklyPlanner.Models;

namespace WeeklyPlanner.EndPoints
{
    public static class ReminderEndpoints
    {
        public static void MapReminderEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("api/reminders").RequireAuthorization();
            group.MapPost("/", async (CreateReminder request, WeeklyDbContext db, ClaimsPrincipal claim) =>
            {
                if (request.DueAtUtc <= DateTime.UtcNow)
                {
                    return Results.BadRequest("Time must be in the future");
                }

                if (request.LeadMinutes < 0 || request.LeadMinutes > 10080)
                {
                    return Results.BadRequest("LeadMinutes must be between 0 and 10080 (one week)");
                }

                if (request.MaxNotifications < 1 || request.MaxNotifications > 20)
                {
                    return Results.BadRequest("MaxNotifications must be between 1 and 20");
                }
                var id = claim.FindFirstValue(ClaimTypes.NameIdentifier);

                if (!Guid.TryParse(id, out Guid userid))
                {
                    return Results.Unauthorized();
                }

                var reminder = new Reminder
                {
                    UserId = userid,
                    Title = request.Title,
                    DueAtUtc = request.DueAtUtc,
                    LeadMinutes = request.LeadMinutes,
                    MaxNotifications = request.MaxNotifications,
                    NextNotifyAtUtc = request.DueAtUtc.AddMinutes(-request.LeadMinutes),
                };
                db.Reminders.Add(reminder);
                await db.SaveChangesAsync();

                var response = new ReminderResponse
                {
                    Id = reminder.Id,
                    DueAtUtc = reminder.DueAtUtc,
                    Title = reminder.Title,
                    Done = reminder.Done,
                    MaxNotifications = reminder.MaxNotifications
                };

                return Results.Created($"/api/reminders/{reminder.Id}", response);
            }
            ).RequireAuthorization();
            group.MapGet("/", async (WeeklyDbContext db, ClaimsPrincipal claim) =>
            {
                var id = claim.FindFirstValue(ClaimTypes.NameIdentifier);

                if (!Guid.TryParse(id, out Guid userid))
                {
                    return Results.Unauthorized();
                }

                var reminders = await db.Reminders
                    .AsNoTracking()
                    .Where(r => r.UserId == userid)
                    .OrderBy(r => r.DueAtUtc)
                    .Select(r => new ReminderResponse
                    {
                        Id = r.Id,
                        Title = r.Title,
                        DueAtUtc = r.DueAtUtc,
                        Done = r.Done,
                        MaxNotifications = r.MaxNotifications
                    })
                    .ToListAsync();


                return Results.Ok(reminders);
            });
            group.MapPatch("/{id:guid}/done", async (Guid id, WeeklyDbContext db, ClaimsPrincipal claim) =>
            {
                var userClaim = claim.FindFirstValue(ClaimTypes.NameIdentifier);

                if (!Guid.TryParse(userClaim, out Guid userid))
                {
                    return Results.Unauthorized();
                }

                var updated = await db.Reminders.Where(r => r.Id == id && r.UserId == userid).ExecuteUpdateAsync(r => r.SetProperty(u => u.Done,true));
                if (updated == 0)
                {
                    return Results.NotFound();
                }

                
                return Results.NoContent();
            });
            group.MapDelete("/{id:guid}", async (Guid id, WeeklyDbContext db, ClaimsPrincipal claim) =>

            {
                var userClaim = claim.FindFirstValue(ClaimTypes.NameIdentifier);

                if (!Guid.TryParse(userClaim, out Guid userid))
                {
                    return Results.Unauthorized();
                }
            
                var deleted = await db.Reminders.Where(r => r.Id == id && r.UserId == userid).ExecuteDeleteAsync();
                if (deleted == 0)
                {
                    return Results.NotFound();
                }
                

                return Results.NoContent();
            }).RequireAuthorization();
        }

    }
}
