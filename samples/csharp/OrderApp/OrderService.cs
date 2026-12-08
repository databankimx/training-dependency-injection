using OrderApp.Models;
using OrderApp.Ports;

namespace OrderApp;

/// <summary>
/// Places orders. It receives everything it needs through its constructor and creates none of it.
/// </summary>
/// <remarks>
/// Stock reserved before a later line fails is not released in this version. A later chapter
/// is the place to add that, if the application needs it.
/// </remarks>
public sealed class OrderService
{
    #region Fields
    // Payments interface
    private readonly IPaymentGateway _payments;

    // Inventory interface
    private readonly IInventory _inventory;

    // Orders interface
    private readonly IOrderRepository _orders;

    // Notifier interface
    private readonly INotifier _notifier;

    // Clock interface
    private readonly IClock _clock;
    #endregion

    #region Constructors
    /// <summary>
    /// Creates an order service from the five things it depends on.
    /// </summary>
    /// <param name="payments">Charges the customer.</param>
    /// <param name="inventory">Reserves stock.</param>
    /// <param name="orders">Saves placed orders.</param>
    /// <param name="notifier">Sends the confirmation.</param>
    /// <param name="clock">Tells the time an order was placed.</param>
    public OrderService(
        IPaymentGateway payments,
        IInventory inventory,
        IOrderRepository orders,
        INotifier notifier,
        IClock clock)
    {
        _payments = payments ?? throw new ArgumentNullException(nameof(payments));
        _inventory = inventory ?? throw new ArgumentNullException(nameof(inventory));
        _orders = orders ?? throw new ArgumentNullException(nameof(orders));
        _notifier = notifier ?? throw new ArgumentNullException(nameof(notifier));
        _clock = clock ?? throw new ArgumentNullException(nameof(clock));
    }
    #endregion

    #region Public Methods
    /// <summary>
    /// Places an order: reserves the stock, charges the customer, saves the order, and sends a confirmation.
    /// </summary>
    /// <param name="customerEmail">The customer placing the order.</param>
    /// <param name="lines">What the customer is buying. Must not be empty.</param>
    /// <returns>The placed order, or the reason it was refused.</returns>
    public PlaceOrderResult PlaceOrder(string customerEmail, IReadOnlyList<OrderLine> lines)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(customerEmail);
        ArgumentNullException.ThrowIfNull(lines);

        if (lines.Count == 0)
        {
            return PlaceOrderResult.Failure("An order needs at least one line.");
        }

        foreach (var line in lines)
        {
            if (!_inventory.TryReserve(line.Sku, line.Quantity))
            {
                return PlaceOrderResult.Failure($"Not enough stock for {line.Sku}.");
            }
        }

        var totalCents = lines.Sum(line => line.Quantity * line.UnitPriceCents);
        var payment = _payments.Charge(customerEmail, totalCents);
        if (!payment.Approved)
        {
            return PlaceOrderResult.Failure("The payment was declined.");
        }

        var order = new Order(
            Guid.NewGuid().ToString("N"),
            customerEmail,
            lines.ToList(),
            _clock.UtcNow);

        _orders.Save(order);
        _notifier.Send(customerEmail, $"Thanks for your order {order.Id}.");

        return PlaceOrderResult.Success(order);
    }
    #endregion
}
