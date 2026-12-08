# Asking for an Order Service

The last step registered the parts. This step asks the container for an order service, and then uses it. The container does the rest. It sees that the order service needs a payment gateway, a stock table, a repository, a notifier, and a clock, and it builds each one from its registration.

The step places two orders. The first takes nine widgets, and the second takes two. Read the results carefully, because they show what the singleton registration does.

The whole program is in the Source tab, in C# and in Python, and you can run it there. The lesson breaks the code into pieces.

### The registrations, once more

The program needs the same six registrations as in the last step. They are shown again here, so the piece below makes sense on its own. In C# the container is built from them. In Python the same registrations go into the small container, which is shown in the Source tab.

~~~examples readonly
```csharp
var services = new ServiceCollection();
services.AddTransient<IPaymentGateway, CardPaymentGateway>();
services.AddSingleton<IInventory, StockTableInventory>();
services.AddSingleton<IOrderRepository, FileOrderRepository>();
services.AddTransient<INotifier, ConsoleNotifier>();
services.AddSingleton<IClock, SystemClock>();
services.AddTransient<OrderService>();
```
```python
container = MiniContainer()
container.add_transient(PaymentGateway, CardPaymentGateway)
container.add_singleton(Inventory, StockTableInventory)
container.add_singleton(OrderRepository, FileOrderRepository)
container.add_transient(Notifier, ConsoleNotifier)
container.add_singleton(Clock, SystemClock)
container.add_transient(OrderService)
```
~~~

### Asking for the order service

Asking for the order service is one call. The container finds the registration for it, and builds it. Building it means building the five parts it needs first, which is the work you did by hand in the earlier chapters.

~~~examples readonly
```csharp
var provider = services.BuildServiceProvider();
var orders = provider.GetRequiredService<OrderService>();
```
```python
orders = container.resolve(OrderService)
```
~~~

### The first order

The first order takes nine widgets. Each widget is 1250 cents, so the total is 11250 cents. The stock table holds ten, so the order succeeds and leaves one widget.

~~~examples readonly
```csharp
var first = orders.PlaceOrder("alice.carter@example.invalid", new[] { new OrderLine("WIDGET", 9, 1250) });
Console.WriteLine("First order: " + (first.Succeeded ? "Order placed." : first.FailureReason));
```
```python
first = orders.place_order("alice.carter@example.invalid", [OrderLine("WIDGET", 9, 1250)])
print("First order: " + ("Order placed." if first.succeeded else first.failure_reason))
```
~~~

### The second order

The second order asks for two widgets. The stock table has only one left, so the order is refused before any charge. This is the lifetime at work: the stock table was registered as a singleton, so the container gave the second order the same table that the first order used.

~~~examples readonly
```csharp
var second = orders.PlaceOrder("alice.carter@example.invalid", new[] { new OrderLine("WIDGET", 2, 1250) });
Console.WriteLine("Second order: " + (second.Succeeded ? "Order placed." : second.FailureReason));
```
```python
second = orders.place_order("alice.carter@example.invalid", [OrderLine("WIDGET", 2, 1250)])
print("Second order: " + ("Order placed." if second.succeeded else second.failure_reason))
```
~~~

Run the whole program from the Source tab, and the output shows the first order charged and the second refused:

~~~text
Charging 11250 cents to alice.carter@example.invalid on the live card service.
Order saved to orders.txt.
Sending a confirmation to alice.carter@example.invalid.
First order: Order placed.
Second order: Not enough stock for WIDGET.
~~~

> **Aside: the container built the graph once, and the lifetimes decided what was shared.** The order service was transient, so each request makes a new one. The stock table was a singleton, so every order service it was built into shared the same table.

> **Common mistake.** Changing the inventory to transient to "fix" the refusal. The refusal is the correct result for a shared stock table. The fix, if the stock must reset, belongs in the stock itself, not in its lifetime.

---
