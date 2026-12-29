using System.ComponentModel.DataAnnotations;

namespace WeeklyPlanner.DTO.Auth
{
    public class ForgotPasswordRequest
    {
        [Required] [EmailAddress] public required string Email { get; set; }
    }
}
