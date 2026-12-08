#:project ../../samples/csharp/OrderApp/OrderApp.csproj

using System;
using OrderApp;
using OrderApp.Adapters;
using OrderApp.Models;

var service = new OrderService(
    new CardPaymentGateway(),
    new StockTableInventory(),
    new FileOrderRepository(),
    new ConsoleNotifier(),
    new SystemClock());

var result = service.PlaceOrder(
    "alice.carter@example.invalid",
    new[] { new OrderLine("WIDGET", 2, 1250) });

Console.WriteLine(result.Succeeded ? "Order placed." : result.FailureReason);
