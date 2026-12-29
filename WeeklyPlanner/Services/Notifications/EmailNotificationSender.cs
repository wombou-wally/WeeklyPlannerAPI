using WeeklyPlanner.Models;
using WeeklyPlanner.Services.Emails;

namespace WeeklyPlanner.Services.Notifications
{
    public class EmailNotificationSender : INotificationSender
    {
        private readonly IEmailService _emailService;

        public EmailNotificationSender(IEmailService emailService)
        {
            _emailService = emailService;
        }

        public async Task SendAsync(Reminder r, CancellationToken ct)
        {
            var email = r.User?.Email;
            if (string.IsNullOrWhiteSpace(email))
            {
                return;
            }

            var subject = $"Reminder: {r.Title}";
            var body = $"Title: {r.Title}\n" + $"Your task is due at: {r.DueAtUtc} UTC\n";

            await _emailService.SendAsync(email, subject, body, ct);
        }
    }
}
