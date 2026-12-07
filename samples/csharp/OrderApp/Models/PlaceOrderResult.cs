namespace OrderApp.Models;

/// <summary>
/// The outcome of placing an order. Either the order was placed, or the reason it was not.
/// </summary>
public sealed record PlaceOrderResult(bool Succeeded, Order? Order, string? FailureReason)
{
    /// <summary>
    /// Creates a result for an order that was placed.
    /// </summary>
    /// <param name="order">The order that was placed.</param>
    /// <returns>A successful result.</returns>
    public static PlaceOrderResult Success(Order order) => new(true, order, null);

    /// <summary>
    /// Creates a result for an order that was not placed.
    /// </summary>
    /// <param name="reason">A plain-language reason the order was refused.</param>
    /// <returns>A failed result.</returns>
    public static PlaceOrderResult Failure(string reason) => new(false, null, reason);
}
