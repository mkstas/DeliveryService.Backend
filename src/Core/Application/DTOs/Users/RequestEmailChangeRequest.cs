using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Users
{
    /// <summary>
    /// Represents the data required to request an email address change.
    /// </summary>
    /// <param name="NewEmailAddress">The new email address to confirm.</param>
    public record RequestEmailChangeRequest(
        [Required(ErrorMessage = "Email address is required.")]
        [EmailAddress(ErrorMessage = "Invalid email address format.")]
        string NewEmailAddress);
}