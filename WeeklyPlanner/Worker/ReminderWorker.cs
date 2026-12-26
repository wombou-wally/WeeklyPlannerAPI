using Microsoft.EntityFrameworkCore;
using WeeklyPlanner.Data;

namespace WeeklyPlanner.Worker
{
    public class ReminderWorker : BackgroundService
    {

        private readonly IServiceScopeFactory _serviceScopeFactory;
        
        public ReminderWorker(IServiceScopeFactory serviceScopeFactory)
        {
            _serviceScopeFactory = serviceScopeFactory;
        }
        protected async override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            const int MaxNotifications = 5;
            const int RepeatMinutes = 1;

            while (!stoppingToken.IsCancellationRequested)
            {
                DateTime now = DateTime.UtcNow;
                Console.WriteLine("Worker checking...");
                using var scope = _serviceScopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<WeeklyDbContext>();
                var dueReminders = await db.Reminders.Where(r => r.Done == false && r.NextNotifyAtUtc <= now && r.NotificationCount < MaxNotifications).ToListAsync(stoppingToken);
                Console.WriteLine("Due remiders: " + dueReminders.Count);
                foreach(var r  in dueReminders)
                {
                    Console.WriteLine("Title: " + r.Title + "\nIsDone: " + r.Done);
                    r.LastNotifiedAtUtc = now;
                    r.NotificationCount++;

                    if(now <= r.DueAtUtc)
                    {
                        r.NextNotifyAtUtc = r.DueAtUtc;
                    }
                    else
                    {
                        r.NextNotifyAtUtc = now + TimeSpan.FromMinutes(RepeatMinutes);
                    }
                }
                await db.SaveChangesAsync(stoppingToken);
                await Task.Delay(TimeSpan.FromMinutes(0.5), stoppingToken);
            }
        }

    }
}
