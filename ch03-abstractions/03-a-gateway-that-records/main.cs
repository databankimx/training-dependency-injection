#:project ../../samples/csharp/OrderApp/OrderApp.csproj

using System;
using System.Collections.Generic;
using OrderApp;
using OrderApp.Adapters;
using OrderApp.Models;
using OrderApp.Ports;

var gateway = new RecordingGateway();
var service = new OrderService(
    gateway,
    new StockTableInventory(),
    new FileOrderRepository(),
    new ConsoleNotifier(),
    new SystemClock());

var result = service.PlaceOrder(
    "alice.carter@example.invalid",
    new[] { new OrderLine("WIDGET", 2, 1250) });

Console.WriteLine(result.Succeeded ? "Order placed." : result.FailureReason);

foreach (var charge in gateway.Charges)
{
    Console.WriteLine($"Recorded charge: {charge}");
}

// A payment gateway that records each charge and approves it, without touching a card.
internal sealed class RecordingGateway : IPaymentGateway
{
    public List<string> Charges { get; } = new();

    public PaymentResult Charge(string customerEmail, long amountCents)
    {
        Charges.Add($"{customerEmail} {amountCents} cents");
        return new PaymentResult(true, "REC-1");
    }
}
