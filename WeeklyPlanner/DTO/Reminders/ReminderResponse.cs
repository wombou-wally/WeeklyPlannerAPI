namespace WeeklyPlanner.DTO.Reminders
{
    public class ReminderResponse
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public DateTime DueAtUtc { get; set; }
        public bool Done { get; set; }
        public int MaxNotifications { get; set; }
    }
}
