# Passing the Parts In

The order service from the samples folder takes its five parts through its constructor. Nothing in the class says which payment gateway, stock table, or file it uses. Those choices are made outside the class, in the code that creates the service. In this step that code is the example itself.

The code is in two pieces below. The whole program is in the Source tab, in C# and in Python, and you can run it there.

### Creating the service with its parts

The first piece is the imports, followed by the statement that creates an `OrderService`. Inside the parentheses, each part is created and handed over. The order of the parts matches the order of the constructor's parameters: payments, inventory, orders, notifier, and clock.

~~~examples readonly
```csharp
using System;
using OrderApp;
using OrderApp.Adapters;
using OrderApp.Models;

var service = new OrderService(
    new CardPaymentGateway(),
    new StockTableInventory(),
    new FileOrderRepository(),
    new ConsoleNotifier(),
    new SystemClock());
```
```python
from orderapp import (
    CardPaymentGateway,
    ConsoleNotifier,
    FileOrderRepository,
    OrderLine,
    OrderService,
    StockTableInventory,
    SystemClock,
)

service = OrderService(
    CardPaymentGateway(),
    StockTableInventory(),
    FileOrderRepository(),
    ConsoleNotifier(),
    SystemClock(),
)
```
~~~

### Placing the order

The second piece places an order with two widgets, and prints the result. This line is the same as the one in the hard-coded version from chapter 1. Only the service that receives it has changed.

~~~examples readonly
```csharp
var result = service.PlaceOrder(
    "alice.carter@example.invalid",
    new[] { new OrderLine("WIDGET", 2, 1250) });

Console.WriteLine(result.Succeeded ? "Order placed." : result.FailureReason);
```
```python
result = service.place_order("alice.carter@example.invalid", [OrderLine("WIDGET", 2, 1250)])
print("Order placed." if result.succeeded else result.failure_reason)
```
~~~

Run the whole program from the Source tab, and the output is the same four lines as the hard-coded version in chapter 1:

~~~text
Charging 2500 cents to alice.carter@example.invalid on the live card service.
Order saved to orders.txt.
Sending a confirmation to alice.carter@example.invalid.
Order placed.
~~~

The behavior has not changed, but the design has. `OrderService` no longer names any particular part. The choice of parts has moved to the code that creates the service, which is the only place that needs to know them.

## Why the moved choice matters

There is one place where the parts are chosen: the code that creates the service. Change a part, and you change that one place. The service itself, the class that holds the order rules, is untouched. That is the benefit you are looking for. A rule can be read and understood without also reading how the payment gateway is wired up.

> **Aside: where the creating code lives.** In a larger application, the code that creates the service is usually kept in one place, called the composition root. For this small example, the lines that create the service are the composition root.

> **Common mistake.** Passing the parts in and then creating them again inside the service. If the service still calls `new` on a part, the constructor parameter is ignored for that part, and the design is only half done.

---
