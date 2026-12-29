namespace WeeklyPlanner.Services.Emails
{
    public interface IEmailService
    {
        Task SendAsync(string toEmail, string subject, string body, CancellationToken ct);
    }
}
