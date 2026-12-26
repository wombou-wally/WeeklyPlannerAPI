namespace WeeklyPlanner.Models
{
    public class Reminder
    {
        public User User { get; set; } = null!;
        public Guid UserId { get; set; }
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public DateTime DueAtUtc { get; set; }
        public bool Done { get; set; }
        public DateTime? LastNotifiedAtUtc { get; set; }
        public int NotificationCount {get; set;}
        public int LeadMinutes {get; set;}
        public DateTime NextNotifyAtUtc { get; set; }
    }
}