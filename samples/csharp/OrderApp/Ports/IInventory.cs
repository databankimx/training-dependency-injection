namespace OrderApp.Ports;

/// <summary>
/// Reserves stock for an order.
/// </summary>
public interface IInventory
{
    /// <summary>
    /// Reserves a quantity of one product.
    /// </summary>
    /// <param name="sku">The product to reserve.</param>
    /// <param name="quantity">How many to reserve.</param>
    /// <returns>True if the stock was reserved; false if there is not enough.</returns>
    bool TryReserve(string sku, int quantity);
}
