using OrderApp.Models;

namespace OrderApp.Ports;

/// <summary>
/// Keeps placed orders.
/// </summary>
public interface IOrderRepository
{
    /// <summary>
    /// Saves an order that has been placed.
    /// </summary>
    /// <param name="order">The order to save.</param>
    void Save(Order order);
}
