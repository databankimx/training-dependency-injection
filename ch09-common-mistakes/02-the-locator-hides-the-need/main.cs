#:project ../../samples/csharp/OrderApp/OrderApp.csproj

using System;
using System.Collections.Generic;
using OrderApp;
using OrderApp.Adapters;
using OrderApp.Models;
using OrderApp.Ports;

// Nothing is registered in the locator. The page builds without complaint, and the buy fails.
var locatorPage = new LocatorCheckoutPage();
try
{
    locatorPage.Buy("alice.carter@example.invalid", new OrderLine("WIDGET", 2, 1250));
}
catch (InvalidOperationException error)
{
    Console.WriteLine("Before: " + error.Message);
}

// The fix: the composition root builds the order service and passes it to the page.
var orders = new OrderService(
    new CardPaymentGateway(),
    new StockTableInventory(),
    new FileOrderRepository(),
    new ConsoleNotifier(),
    new SystemClock());
var page = new CheckoutPage(orders);
var result = page.Buy("alice.carter@example.invalid", new OrderLine("WIDGET", 2, 1250));
Console.WriteLine("After: " + (result.Succeeded ? "Order placed." : result.FailureReason));

// The locator, as in the last step.
public static class Locator
{
    private static readonly Dictionary<Type, object> Services = new();

    public static void Register<T>(T service) where T : notnull => Services[typeof(T)] = service;

    public static T Get<T>()
    {
        if (!Services.TryGetValue(typeof(T), out var service))
        {
            throw new InvalidOperationException($"No service is registered for {typeof(T).Name}.");
        }
        return (T)service;
    }
}

// The page with a hidden need. Its constructor is empty.
public sealed class LocatorCheckoutPage
{
    public PlaceOrderResult Buy(string email, OrderLine line) =>
        Locator.Get<OrderService>().PlaceOrder(email, new[] { line });
}

// The page with a visible need. It cannot be created without an order service.
public sealed class CheckoutPage
{
    private readonly OrderService _orders;

    public CheckoutPage(OrderService orders) => _orders = orders;

    public PlaceOrderResult Buy(string email, OrderLine line) =>
        _orders.PlaceOrder(email, new[] { line });
}
