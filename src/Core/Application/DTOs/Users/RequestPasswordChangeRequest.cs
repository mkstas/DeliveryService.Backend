using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Users
{
    /// <summary>
    /// Represents the data required to request a password change.
    /// </summary>
    /// <param name="CurrentPassword">The current password of the user.</param>
    /// <param name="NewPassword">The new password to confirm.</param>
    public record RequestPasswordChangeRequest(
        [Required(ErrorMessage = "Current password is required.")]
        string CurrentPassword,

        [Required(ErrorMessage = "New password is required.")]
        [MinLength(8, ErrorMessage = "The password must be at least 8 characters long.")]
        [MaxLength(32, ErrorMessage = "The password must be at most 32 characters long.")]
        string NewPassword);
}