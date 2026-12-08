#:project ../../samples/csharp/OrderApp/OrderApp.csproj

using System;
using System.Collections.Generic;
using OrderApp;
using OrderApp.Adapters;
using OrderApp.Models;
using OrderApp.Ports;

// The composition root registers one order service in the locator, at startup.
Locator.Register(new OrderService(
    new CardPaymentGateway(),
    new StockTableInventory(),
    new FileOrderRepository(),
    new ConsoleNotifier(),
    new SystemClock()));

// The checkout page asks the locator for what it needs. Its constructor says nothing about that.
var page = new CheckoutPage();
var result = page.Buy("alice.carter@example.invalid", new OrderLine("WIDGET", 2, 1250));
Console.WriteLine("Bought: " + (result.Succeeded ? "Order placed." : result.FailureReason));

// The locator: a shared place for registrations, which any class can reach.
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

// The page that asks the locator. Its constructor is empty, and the need is hidden in Buy.
public sealed class CheckoutPage
{
    public PlaceOrderResult Buy(string email, OrderLine line) =>
        Locator.Get<OrderService>().PlaceOrder(email, new[] { line });
}
