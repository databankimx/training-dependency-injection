#:project ../../samples/csharp/OrderApp/OrderApp.csproj
#:package Serilog@4.4.0
#:package Serilog.Sinks.Console@6.1.1

using System;
using OrderApp;
using OrderApp.Adapters;
using OrderApp.Models;
using OrderApp.Ports;
using Serilog;

// The composition root configures Serilog once.
var log = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console(outputTemplate: "{Level:u3} {Message:l}{NewLine}")
    .CreateLogger();

// The notifier fails. The decorator logs the failure and keeps the order, which is saved and charged.
var orders = new OrderService(
    new CardPaymentGateway(),
    new StockTableInventory(),
    new FileOrderRepository(),
    new LoggingNotifier(new BrokenNotifier(), log),
    new SystemClock());

var result = orders.PlaceOrder("alice.carter@example.invalid", new[] { new OrderLine("WIDGET", 2, 1250) });
log.Information("Order result: {Succeeded}", result.Succeeded);

// A notifier that always fails, as a mail server that does not answer would.
public sealed class BrokenNotifier : INotifier
{
    public void Send(string recipient, string message) =>
        throw new InvalidOperationException("The mail server did not answer.");
}

// A notifier decorator that logs a failed send at Error, and keeps the order.
public sealed class LoggingNotifier : INotifier
{
    private readonly INotifier _inner;
    private readonly Serilog.ILogger _log;

    public LoggingNotifier(INotifier inner, Serilog.ILogger log)
    {
        _inner = inner;
        _log = log;
    }

    public void Send(string recipient, string message)
    {
        try
        {
            _inner.Send(recipient, message);
        }
        catch (Exception error)
        {
            _log.Error(error, "Could not send the confirmation to {Recipient}: {Reason}", recipient, error.Message);
        }
    }
}
