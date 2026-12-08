#:project ../../samples/csharp/OrderApp/OrderApp.csproj
#:package Microsoft.Extensions.DependencyInjection@10.0.0

using System;
using Microsoft.Extensions.DependencyInjection;
using OrderApp;
using OrderApp.Adapters;
using OrderApp.Models;
using OrderApp.Ports;

var services = new ServiceCollection();
services.AddTransient<IPaymentGateway, CardPaymentGateway>();
services.AddSingleton<IInventory, StockTableInventory>();
services.AddSingleton<IOrderRepository, FileOrderRepository>();
services.AddTransient<INotifier, ConsoleNotifier>();
services.AddSingleton<IClock, SystemClock>();
services.AddTransient<OrderService>();

// Ask the container for an order service. It builds the whole graph of parts behind it.
var provider = services.BuildServiceProvider();
var orders = provider.GetRequiredService<OrderService>();

// The first order takes nine widgets, which leaves one in the shared stock table.
var first = orders.PlaceOrder("alice.carter@example.invalid", new[] { new OrderLine("WIDGET", 9, 1250) });
Console.WriteLine("First order: " + (first.Succeeded ? "Order placed." : first.FailureReason));

// The second order asks for two widgets. The stock table is a singleton, so it still holds only one.
var second = orders.PlaceOrder("alice.carter@example.invalid", new[] { new OrderLine("WIDGET", 2, 1250) });
Console.WriteLine("Second order: " + (second.Succeeded ? "Order placed." : second.FailureReason));
