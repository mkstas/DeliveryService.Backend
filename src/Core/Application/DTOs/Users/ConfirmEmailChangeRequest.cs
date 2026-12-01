using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Users
{
    /// <summary>
    /// Represents the data required to confirm an email address change.
    /// </summary>
    /// <param name="NewEmailAddress">The new email address being confirmed.</param>
    /// <param name="Code">The confirmation code sent to the new email address.</param>
    public record ConfirmEmailChangeRequest(
        [Required(ErrorMessage = "Email address is required.")]
        [EmailAddress(ErrorMessage = "Invalid email address format.")]
        string NewEmailAddress,

        [Required(ErrorMessage = "Code is required.")]
        string Code);
}