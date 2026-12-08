#:project ../../samples/csharp/OrderApp/OrderApp.csproj

using System;
using System.Collections.Generic;
using OrderApp;
using OrderApp.Adapters;
using OrderApp.Models;
using OrderApp.Ports;

var checkout = new CheckoutPage(CompositionRoot.CreateOrderService(new CardPaymentGateway(), new FileOrderRepository()));
var admin = new AdminPage(CompositionRoot.CreateOrderService(new RecordingGateway(), new MemoryOrderRepository()));

Console.WriteLine("Checkout: " + checkout.Buy("alice.carter@example.invalid"));
Console.WriteLine("Admin: " + admin.Buy("alice.carter@example.invalid"));

// The composition root: the one place that builds the order service and chooses its parts.
// The caller chooses the payment gateway and the order repository, because those are the parts that differ.
internal static class CompositionRoot
{
    public static OrderService CreateOrderService(IPaymentGateway payments, IOrderRepository orders)
    {
        return new OrderService(
            payments,
            new StockTableInventory(),
            orders,
            new ConsoleNotifier(),
            new SystemClock());
    }
}

// Receives its order service. It does not build one.
internal sealed class CheckoutPage
{
    private readonly OrderService _orders;

    public CheckoutPage(OrderService orders)
    {
        _orders = orders;
    }

    public string Buy(string email)
    {
        var result = _orders.PlaceOrder(email, new[] { new OrderLine("WIDGET", 2, 1250) });
        return result.Succeeded ? "Order placed." : result.FailureReason!;
    }
}

// Receives its order service. It does not build one.
internal sealed class AdminPage
{
    private readonly OrderService _orders;

    public AdminPage(OrderService orders)
    {
        _orders = orders;
    }

    public string Buy(string email)
    {
        var result = _orders.PlaceOrder(email, new[] { new OrderLine("WIDGET", 2, 1250) });
        return result.Succeeded ? "Order placed." : result.FailureReason!;
    }
}

// A payment gateway that approves each charge without touching a card.
internal sealed class RecordingGateway : IPaymentGateway
{
    public PaymentResult Charge(string customerEmail, long amountCents)
    {
        return new PaymentResult(true, "REC-1");
    }
}

// An order repository that keeps orders in a list, and writes nothing to a file.
internal sealed class MemoryOrderRepository : IOrderRepository
{
    public List<Order> Orders { get; } = new();

    public void Save(Order order)
    {
        Orders.Add(order);
        Console.WriteLine("Order kept in memory.");
    }
}
