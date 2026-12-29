using Microsoft.EntityFrameworkCore;
using WeeklyPlanner.Data;
using WeeklyPlanner.Services.Notifications;

namespace WeeklyPlanner.Worker
{
    public class ReminderWorker : BackgroundService
    {
        private const int RepeatMinutes = 10;

        private readonly IServiceScopeFactory _serviceScopeFactory;

        public ReminderWorker(IServiceScopeFactory serviceScopeFactory)
        {
            _serviceScopeFactory = serviceScopeFactory;
        }

        protected async override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    DateTime now = DateTime.UtcNow;
                    Console.WriteLine("Worker checking...");

                    using var scope = _serviceScopeFactory.CreateScope();
                    var db = scope.ServiceProvider.GetRequiredService<WeeklyDbContext>();
                    var sender = scope.ServiceProvider.GetRequiredService<INotificationSender>();

                    var dueReminders = await db.Reminders
                        .Where(r => r.Done == false
                                    && r.NextNotifyAtUtc <= now
                                    && r.NotificationCount < r.MaxNotifications)
                        .Include(r => r.User)
                        .ToListAsync(stoppingToken);

                    foreach (var r in dueReminders)
                    {
                        try
                        {
                            await sender.SendAsync(r, stoppingToken);

                            r.LastNotifiedAtUtc = now;
                            r.NotificationCount++;
                            r.NextNotifyAtUtc = now < r.DueAtUtc
                                ? r.DueAtUtc
                                : now + TimeSpan.FromMinutes(RepeatMinutes);
                        }
                        catch (Exception ex) when (ex is not OperationCanceledException)
                        {
                            Console.WriteLine($"Failed to notify '{r.Title}' for {r.User?.Email}: {ex.Message}");
                        }
                    }

                    await db.SaveChangesAsync(stoppingToken);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Worker pass failed: " + ex.Message);
                }

                try
                {
                    await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
            }
        }
    }
}