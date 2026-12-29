using System.ComponentModel.DataAnnotations;

namespace WeeklyPlanner.DTO.Auth
{
    public class ResetPasswordRequest
    {
        [Required] [EmailAddress] public required string Email { get; set; }
        [Required] public required string Token { get; set; }
        [Required] public required string NewPassword { get; set; }
    }
}
