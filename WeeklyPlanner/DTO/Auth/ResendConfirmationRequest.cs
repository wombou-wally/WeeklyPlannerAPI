using System.ComponentModel.DataAnnotations;

namespace WeeklyPlanner.DTO.Auth
{
    public class ResendConfirmationRequest
    {
        [Required] [EmailAddress] public required string Email { get; set; }
    }
}
