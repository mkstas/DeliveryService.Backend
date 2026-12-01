namespace Application.DTOs.CartItems
{
    /// <summary>
    /// Represents a cart item enriched with the dish and restaurant details.
    /// </summary>
    /// <param name="Id">The cart item identifier.</param>
    /// <param name="DishId">The dish identifier.</param>
    /// <param name="DishName">The dish name.</param>
    /// <param name="DishPrice">The dish price.</param>
    /// <param name="DishImageUrl">The dish image name, if any.</param>
    /// <param name="RestaurantId">The identifier of the restaurant the dish belongs to.</param>
    /// <param name="RestaurantName">The name of the restaurant the dish belongs to.</param>
    /// <param name="Quantity">The dish quantity.</param>
    public record CartItemResponse(
        Guid Id,
        Guid DishId,
        string DishName,
        decimal DishPrice,
        string? DishImageUrl,
        Guid RestaurantId,
        string RestaurantName,
        int Quantity);
}