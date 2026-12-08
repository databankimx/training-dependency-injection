#:project ../../samples/csharp/OrderApp/OrderApp.csproj

using System;
using System.Collections.Generic;
using OrderApp;
using OrderApp.Adapters;
using OrderApp.Models;
using OrderApp.Ports;

var checkout = new CheckoutPage();
var admin = new AdminPage();

Console.WriteLine("Checkout: " + checkout.Buy("alice.carter@example.invalid"));
Console.WriteLine("Admin: " + admin.Buy("alice.carter@example.invalid"));

// Builds its own order service, and makes its own choice of parts.
internal sealed class CheckoutPage
{
    private readonly OrderService _orders = new(
        new CardPaymentGateway(),
        new StockTableInventory(),
        new FileOrderRepository(),
        new ConsoleNotifier(),
        new SystemClock());

    public string Buy(string email)
    {
        var result = _orders.PlaceOrder(email, new[] { new OrderLine("WIDGET", 2, 1250) });
        return result.Succeeded ? "Order placed." : result.FailureReason!;
    }
}

// Builds a second order service, with a different payment gateway and order repository.
internal sealed class AdminPage
{
    private readonly OrderService _orders = new(
        new RecordingGateway(),
        new StockTableInventory(),
        new MemoryOrderRepository(),
        new ConsoleNotifier(),
        new SystemClock());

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
