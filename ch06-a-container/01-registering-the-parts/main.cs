#:project ../../samples/csharp/OrderApp/OrderApp.csproj
#:package Microsoft.Extensions.DependencyInjection@10.0.0

using System;
using Microsoft.Extensions.DependencyInjection;
using OrderApp;
using OrderApp.Adapters;
using OrderApp.Ports;

// Each registration says: when someone asks for this contract, build this class, with this lifetime.
var services = new ServiceCollection();
services.AddTransient<IPaymentGateway, CardPaymentGateway>();
services.AddSingleton<IInventory, StockTableInventory>();
services.AddSingleton<IOrderRepository, FileOrderRepository>();
services.AddTransient<INotifier, ConsoleNotifier>();
services.AddSingleton<IClock, SystemClock>();
services.AddTransient<OrderService>();

Console.WriteLine($"Registered {services.Count} services.");
