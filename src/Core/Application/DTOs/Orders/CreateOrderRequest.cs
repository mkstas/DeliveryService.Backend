using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Orders
{
    /// <summary>
    /// Represents the data required to create a new order.
    /// </summary>
    /// <param name="Status">The order status.</param>
    /// <param name="Address">The delivery address.</param>
    /// <param name="CardNumber">The card number used to pay for the order.</param>
    /// <param name="Cost">The order cost.</param>
    /// <param name="Details">The dishes included in the order.</param>
    /// <param name="Comment">The comment left by the user, if any.</param>
    public record CreateOrderRequest(
        [Required(ErrorMessage = "Status is required.")]
        string Status,

        [Required(ErrorMessage = "Address is required.")]
        string Address,

        [Required(ErrorMessage = "Card number is required.")]
        [RegularExpression("^[0-9]{16}$", ErrorMessage = "Card number must consist of exactly 16 digits.")]
        string CardNumber,

        decimal Cost,
        IReadOnlyList<OrderDish>? Details = null,
        string? Comment = null);
}