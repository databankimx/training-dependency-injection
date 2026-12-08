#:project ../../samples/csharp/OrderApp/OrderApp.csproj
#:package Serilog@4.4.0
#:package Serilog.Sinks.Console@6.1.1

using System;
using OrderApp;
using OrderApp.Adapters;
using OrderApp.Models;
using OrderApp.Ports;
using Serilog;

// The composition root configures Serilog once. The template shows only the level and the message.
var log = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console(outputTemplate: "{Level:u3} {Message:l}{NewLine}")
    .CreateLogger();

// The order service receives a gateway that logs. It does not know the decorator exists.
var orders = new OrderService(
    new LoggingPaymentGateway(new CardPaymentGateway(), log),
    new StockTableInventory(),
    new FileOrderRepository(),
    new ConsoleNotifier(),
    new SystemClock());

var result = orders.PlaceOrder("alice.carter@example.invalid", new[] { new OrderLine("WIDGET", 2, 1250) });
log.Information("Order result: {Succeeded}", result.Succeeded);

// A payment gateway that logs before and after the real one.
public sealed class LoggingPaymentGateway : IPaymentGateway
{
    private readonly IPaymentGateway _inner;
    private readonly Serilog.ILogger _log;

    public LoggingPaymentGateway(IPaymentGateway inner, Serilog.ILogger log)
    {
        _inner = inner;
        _log = log;
    }

    public PaymentResult Charge(string customerEmail, long amountCents)
    {
        _log.Information("Charging {Amount} cents to {Email}", amountCents, customerEmail);
        var result = _inner.Charge(customerEmail, amountCents);
        _log.Information("Charge approved: {Approved}", result.Approved);
        return result;
    }
}
