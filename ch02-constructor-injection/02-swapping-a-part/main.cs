#:project ../../samples/csharp/OrderApp/OrderApp.csproj

using System;
using OrderApp;
using OrderApp.Adapters;
using OrderApp.Models;
using OrderApp.Ports;

var service = new OrderService(
    new DecliningGateway(),
    new StockTableInventory(),
    new FileOrderRepository(),
    new ConsoleNotifier(),
    new SystemClock());

var result = service.PlaceOrder(
    "alice.carter@example.invalid",
    new[] { new OrderLine("WIDGET", 2, 1250) });

Console.WriteLine(result.Succeeded ? "Order placed." : result.FailureReason);

// A payment gateway that declines every charge. It has the same method as the real one.
internal sealed class DecliningGateway : IPaymentGateway
{
    public PaymentResult Charge(string customerEmail, long amountCents)
    {
        return new PaymentResult(false, "DECLINED-1");
    }
}
