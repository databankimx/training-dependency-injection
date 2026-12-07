using OrderApp.Models;
using OrderApp.Ports;

namespace OrderApp.Adapters;

/// <summary>
/// Saves each order as a line in orders.txt, in the folder the application runs from.
/// </summary>
public sealed class FileOrderRepository : IOrderRepository
{
    /// <summary>
    /// Appends the order to orders.txt.
    /// </summary>
    /// <param name="order">The order to save.</param>
    public void Save(Order order)
    {
        File.AppendAllText("orders.txt", $"{order.CustomerEmail} {order.TotalCents}{Environment.NewLine}");
        Console.WriteLine("Order saved to orders.txt.");
    }
}
