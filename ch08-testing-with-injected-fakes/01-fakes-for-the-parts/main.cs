#:project ../../samples/csharp/OrderApp/OrderApp.csproj

using System;
using OrderApp;
using OrderApp.Adapters;
using OrderApp.Models;
using OrderApp.Ports;

// The order service, with fakes for the parts that would touch the outside world.
var clock = new FakeClock();
var gateway = new FakeGateway();
var repository = new FakeRepository();
var notifier = new FakeNotifier();
var orders = new OrderService(gateway, new StockTableInventory(), repository, notifier, clock);

// Place one order, then read what each fake recorded.
var result = orders.PlaceOrder("alice.carter@example.invalid", new[] { new OrderLine("WIDGET", 2, 1250) });
Console.WriteLine("Placed: " + result.Succeeded);
Console.WriteLine("Charged: " + gateway.Charges[0].Cents + " cents");
Console.WriteLine("Saved: " + repository.Saved.Count + " order(s)");
Console.WriteLine("Placed at: " + result.Order!.PlacedAt.ToString("yyyy-MM-dd HH:mm:ss"));
Console.WriteLine("Confirmation sent to: " + notifier.Sent[0].Recipient);

// A clock that always says the same time.
public sealed class FakeClock : IClock
{
    public DateTimeOffset UtcNow { get; } = new DateTimeOffset(2026, 12, 1, 9, 0, 0, TimeSpan.Zero);
}

// A payment gateway that records each charge, and approves or declines as it was told.
public sealed class FakeGateway : IPaymentGateway
{
    private readonly bool _approve;

    public FakeGateway(bool approve = true) => _approve = approve;

    public List<(string Email, long Cents)> Charges { get; } = new();

    public PaymentResult Charge(string customerEmail, long amountCents)
    {
        Charges.Add((customerEmail, amountCents));
        return new PaymentResult(_approve, _approve ? "FAKE-1" : "DECLINED");
    }
}

// A repository that keeps each saved order in a list.
public sealed class FakeRepository : IOrderRepository
{
    public List<Order> Saved { get; } = new();

    public void Save(Order order) => Saved.Add(order);
}

// A notifier that records each message it was asked to send.
public sealed class FakeNotifier : INotifier
{
    public List<(string Recipient, string Message)> Sent { get; } = new();

    public void Send(string recipient, string message) => Sent.Add((recipient, message));
}
