#:project ../../samples/csharp/OrderApp/OrderApp.csproj
#:package Microsoft.Extensions.Options@10.0.0

using System;
using System.Collections.Generic;
using Microsoft.Extensions.Options;
using OrderApp;
using OrderApp.Adapters;
using OrderApp.Models;
using OrderApp.Ports;

// The settings live in one place. Here the store starts with ten widgets.
var settings = new StoreOptions { StartingStock = { ["WIDGET"] = 10 } };

// Build the parts by hand. The settings go to the one part that needs them.
var inventory = new ConfiguredInventory(Options.Create(settings));
var orders = new OrderService(
    new CardPaymentGateway(),
    inventory,
    new FileOrderRepository(),
    new ConsoleNotifier(),
    new SystemClock());

// The first order takes nine widgets, which leaves one in the stock table.
var first = orders.PlaceOrder("alice.carter@example.invalid", new[] { new OrderLine("WIDGET", 9, 1250) });
Console.WriteLine("First order: " + (first.Succeeded ? "Order placed." : first.FailureReason));

// The second order asks for two widgets, and only one is left.
var second = orders.PlaceOrder("alice.carter@example.invalid", new[] { new OrderLine("WIDGET", 2, 1250) });
Console.WriteLine("Second order: " + (second.Succeeded ? "Order placed." : second.FailureReason));

// The settings class holds values and nothing else.
public sealed class StoreOptions
{
    public Dictionary<string, int> StartingStock { get; set; } = new();
}

// The stock table takes its starting stock from the options it is given.
public sealed class ConfiguredInventory : IInventory
{
    private readonly Dictionary<string, int> _stock;

    public ConfiguredInventory(IOptions<StoreOptions> options)
    {
        _stock = new Dictionary<string, int>(options.Value.StartingStock);
    }

    public bool TryReserve(string sku, int quantity)
    {
        var available = _stock.GetValueOrDefault(sku, 0);
        if (available < quantity)
        {
            return false;
        }

        _stock[sku] = available - quantity;
        return true;
    }
}
