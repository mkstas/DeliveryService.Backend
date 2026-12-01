using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Users
{
    /// <summary>
    /// Represents the data required to confirm a password change.
    /// </summary>
    /// <param name="Code">The confirmation code sent to the user email address.</param>
    public record ConfirmPasswordChangeRequest(
        [Required(ErrorMessage = "Code is required.")]
        string Code);
}