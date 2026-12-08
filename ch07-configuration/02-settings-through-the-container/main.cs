#:project ../../samples/csharp/OrderApp/OrderApp.csproj
#:package Microsoft.Extensions.DependencyInjection@10.0.0
#:package Microsoft.Extensions.Options@10.0.0

using System;
using System.Collections.Generic;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using OrderApp;
using OrderApp.Adapters;
using OrderApp.Models;
using OrderApp.Ports;

// Two stores, built from the same registrations. Only the setting differs.
var tenWidgets = BuildOrderService(10);
var fourWidgets = BuildOrderService(4);

// The first order takes nine widgets from a store that has ten.
var first = tenWidgets.PlaceOrder("alice.carter@example.invalid", new[] { new OrderLine("WIDGET", 9, 1250) });
Console.WriteLine("Ten in stock, nine ordered: " + (first.Succeeded ? "Order placed." : first.FailureReason));

// The same order against a store that has four is refused before any charge.
var second = fourWidgets.PlaceOrder("alice.carter@example.invalid", new[] { new OrderLine("WIDGET", 9, 1250) });
Console.WriteLine("Four in stock, nine ordered: " + (second.Succeeded ? "Order placed." : second.FailureReason));

// The registrations are the only code that knows about the setting. The order service never sees it.
OrderService BuildOrderService(int startingWidgets)
{
    var services = new ServiceCollection();
    services.Configure<StoreOptions>(store => store.StartingStock["WIDGET"] = startingWidgets);
    services.AddSingleton<IInventory, ConfiguredInventory>();
    services.AddSingleton<IOrderRepository, FileOrderRepository>();
    services.AddTransient<IPaymentGateway, CardPaymentGateway>();
    services.AddTransient<INotifier, ConsoleNotifier>();
    services.AddSingleton<IClock, SystemClock>();
    services.AddTransient<OrderService>();

    return services.BuildServiceProvider().GetRequiredService<OrderService>();
}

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
