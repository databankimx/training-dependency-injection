#:project ../../samples/csharp/OrderApp/OrderApp.csproj

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using OrderApp.Models;

// A test of the order service. It places an order and checks that the order succeeded.
var service = new HardCodedOrderService();
var result = service.PlaceOrder(
    "test@example.invalid",
    new[] { new OrderLine("WIDGET", 2, 1250) });

Console.WriteLine(result.Succeeded ? "PASS" : "FAIL");

internal sealed class CardPaymentGateway
{
    public PaymentResult Charge(string customerEmail, long amountCents)
    {
        Console.WriteLine($"Charging {amountCents} cents to {customerEmail} on the live card service.");
        return new PaymentResult(true, "LIVE-1");
    }
}

internal sealed class StockTableInventory
{
    private readonly Dictionary<string, int> _stock = new() { ["WIDGET"] = 10 };

    public bool TryReserve(string sku, int quantity)
    {
        if (!_stock.TryGetValue(sku, out var available) || available < quantity)
        {
            return false;
        }

        _stock[sku] = available - quantity;
        return true;
    }
}

internal sealed class FileOrderRepository
{
    public void Save(Order order)
    {
        File.AppendAllText("orders.txt", $"{order.CustomerEmail} {order.TotalCents}{Environment.NewLine}");
        Console.WriteLine("Order saved to orders.txt.");
    }
}

internal sealed class ConsoleNotifier
{
    public void Send(string recipient, string message)
    {
        Console.WriteLine($"Sending a confirmation to {recipient}.");
    }
}

internal sealed class SystemClock
{
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}

internal sealed class HardCodedOrderService
{
    private readonly CardPaymentGateway _payments = new();
    private readonly StockTableInventory _inventory = new();
    private readonly FileOrderRepository _orders = new();
    private readonly ConsoleNotifier _notifier = new();
    private readonly SystemClock _clock = new();

    public PlaceOrderResult PlaceOrder(string customerEmail, IReadOnlyList<OrderLine> lines)
    {
        if (lines.Count == 0)
        {
            return PlaceOrderResult.Failure("An order needs at least one line.");
        }

        foreach (var line in lines)
        {
            if (!_inventory.TryReserve(line.Sku, line.Quantity))
            {
                return PlaceOrderResult.Failure($"Not enough stock for {line.Sku}.");
            }
        }

        var totalCents = lines.Sum(line => line.Quantity * line.UnitPriceCents);
        var payment = _payments.Charge(customerEmail, totalCents);
        if (!payment.Approved)
        {
            return PlaceOrderResult.Failure("The payment was declined.");
        }

        var order = new Order(
            Guid.NewGuid().ToString("N"),
            customerEmail,
            lines.ToList(),
            _clock.UtcNow);

        _orders.Save(order);
        _notifier.Send(customerEmail, $"Thanks for your order {order.Id}.");

        return PlaceOrderResult.Success(order);
    }
}
