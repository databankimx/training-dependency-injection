#:project ../../samples/csharp/OrderApp/OrderApp.csproj

using System;
using OrderApp;
using OrderApp.Adapters;
using OrderApp.Models;
using OrderApp.Ports;

var clock = new FixedClock(new DateTimeOffset(2026, 12, 1, 9, 0, 0, TimeSpan.Zero));
var service = new OrderService(
    new CardPaymentGateway(),
    new StockTableInventory(),
    new FileOrderRepository(),
    new ConsoleNotifier(),
    clock);

var result = service.PlaceOrder(
    "alice.carter@example.invalid",
    new[] { new OrderLine("WIDGET", 2, 1250) });

if (result.Succeeded)
{
    Console.WriteLine($"Order placed at {result.Order!.PlacedAt.UtcDateTime:yyyy-MM-dd HH:mm:ss}.");
}
else
{
    Console.WriteLine(result.FailureReason);
}

// A clock that always reports the same time. It has the same member as the real clock.
internal sealed class FixedClock : IClock
{
    private readonly DateTimeOffset _now;

    public FixedClock(DateTimeOffset now)
    {
        _now = now;
    }

    public DateTimeOffset UtcNow => _now;
}
