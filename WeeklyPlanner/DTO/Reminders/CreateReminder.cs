using System.ComponentModel.DataAnnotations;

namespace WeeklyPlanner.DTO.Reminders
{
    public class CreateReminder
    {
        [Required] [MaxLength(256)] public required string Title { get; set; }
        [Required] public required DateTime DueAtUtc { get; set; }
        [Required]public int LeadMinutes { get; set; } = 30;
    }
}
