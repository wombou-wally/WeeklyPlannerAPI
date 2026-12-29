using WeeklyPlanner.Models;

namespace WeeklyPlanner.Services.Notifications
{
    public interface INotificationSender
    {
        Task SendAsync(Reminder r, CancellationToken ct);
    }
}
