#:project ../../samples/csharp/OrderApp/OrderApp.csproj
#:package Serilog@4.4.0
#:package Serilog.Sinks.Console@6.1.1

using System;
using OrderApp;
using OrderApp.Adapters;
using OrderApp.Models;
using OrderApp.Ports;
using Serilog;

// The minimum level is set here, once. Debug messages are below it, so they are not written.
var log = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console(outputTemplate: "{Level:u3} {Message:l}{NewLine}")
    .CreateLogger();

var orders = new OrderService(
    new LoggingPaymentGateway(new CardPaymentGateway(), log),
    new StockTableInventory(),
    new FileOrderRepository(),
    new ConsoleNotifier(),
    new SystemClock());

const string customer = "alice.carter@example.invalid";

// A Debug message. The minimum level drops it.
log.Debug("Starting the order run for {Customer}", customer);

// A success is written at Information, with the total as a named value.
var first = orders.PlaceOrder(customer, new[] { new OrderLine("WIDGET", 9, 1250) });
if (first.Succeeded)
{
    log.Information("Order placed for {Customer}: {Total} cents", customer, first.Order!.TotalCents);
}

// A refusal is written at Warning. The program handled it correctly, so it is not an error.
var second = orders.PlaceOrder(customer, new[] { new OrderLine("WIDGET", 2, 1250) });
if (!second.Succeeded)
{
    log.Warning("Order refused: {Reason}", second.FailureReason);
}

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
