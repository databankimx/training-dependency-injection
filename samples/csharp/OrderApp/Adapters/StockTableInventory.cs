using OrderApp.Ports;

namespace OrderApp.Adapters;

/// <summary>
/// Keeps stock in a table in memory. It starts with ten of each product.
/// </summary>
public sealed class StockTableInventory : IInventory
{
    #region Fields

    private readonly Dictionary<string, int> _stock = new() { ["WIDGET"] = 10 };

    #endregion

    #region Public Methods

    /// <summary>
    /// Reserves a quantity of one product, if there is enough.
    /// </summary>
    /// <param name="sku">The product to reserve.</param>
    /// <param name="quantity">How many to reserve.</param>
    /// <returns>True if the stock was reserved; false if there is not enough.</returns>
    public bool TryReserve(string sku, int quantity)
    {
        if (!_stock.TryGetValue(sku, out var available) || available < quantity)
        {
            return false;
        }

        _stock[sku] = available - quantity;
        return true;
    }

    #endregion
}
