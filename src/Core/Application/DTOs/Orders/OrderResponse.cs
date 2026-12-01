namespace Application.DTOs.Orders
{
    /// <summary>
    /// Represents an order.
    /// </summary>
    /// <param name="Id">The order identifier.</param>
    /// <param name="UserId">The user identifier.</param>
    /// <param name="Status">The order status.</param>
    /// <param name="Address">The delivery address.</param>
    /// <param name="Cost">The order cost.</param>
    /// <param name="Details">The dishes included in the order.</param>
    /// <param name="Comment">The comment left by the user, if any.</param>
    /// <param name="CardNumber">The card number used to pay for the order, if any.</param>
    /// <param name="CreatedAt">The date and time the order was created.</param>
    public record OrderResponse(
        Guid Id,
        Guid UserId,
        string Status,
        string Address,
        decimal Cost,
        IReadOnlyList<OrderDish>? Details,
        string? Comment,
        string? CardNumber,
        DateTime CreatedAt);
}