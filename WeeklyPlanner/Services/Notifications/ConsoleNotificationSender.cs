using WeeklyPlanner.Models;

namespace WeeklyPlanner.Services.Notifications
{
    public class ConsoleNotificationSender : INotificationSender
    {
        public Task SendAsync(Reminder r, CancellationToken ct)
        {
            Console.WriteLine($"Title :{r.Title}\n Due Time: {r.DueAtUtc}\n Status: {r.Done}\n Next notifiacation at: {r.NextNotifyAtUtc}");
            return Task.CompletedTask;
        }
    }
}
