# One Place to Wire

The last step had the wiring in two pages, and each one repeated the same four parts. This step moves that wiring into one place, called the composition root. The pages stop building services, and each one receives its service through its constructor.

The output has the same shape as before, with the admin's order kept in memory. What changes is where the decisions are made.

The whole program is in the Source tab, in C# and in Python, and you can run it there. The lesson breaks the code into pieces.

### The composition root

The composition root is a single function, or in C# a static class with one method. It builds the order service and decides which stock table, notifier, and clock it uses. The payment gateway and the order repository are passed in, because those are the two parts that differ between the pages.

~~~examples readonly
```csharp
internal static class CompositionRoot
{
    public static OrderService CreateOrderService(IPaymentGateway payments, IOrderRepository orders)
    {
        return new OrderService(
            payments,
            new StockTableInventory(),
            orders,
            new ConsoleNotifier(),
            new SystemClock());
    }
}
```
```python
def create_order_service(payments, orders):
    return OrderService(
        payments,
        StockTableInventory(),
        orders,
        ConsoleNotifier(),
        SystemClock(),
    )
```
~~~

The C# version is a static class, because the C# program has no module-level functions. Python needs no class around it. Both do the same job, and both are the only code that calls `new` on the three shared parts.

### The pages receive their service

The checkout page no longer builds anything. It asks for an order service in its constructor, and uses the one it is given.

~~~examples readonly
```csharp
internal sealed class CheckoutPage
{
    private readonly OrderService _orders;

    public CheckoutPage(OrderService orders)
    {
        _orders = orders;
    }

    public string Buy(string email)
    {
        var result = _orders.PlaceOrder(email, new[] { new OrderLine("WIDGET", 2, 1250) });
        return result.Succeeded ? "Order placed." : result.FailureReason!;
    }
}
```
```python
class CheckoutPage:
    def __init__(self, orders):
        self._orders = orders

    def buy(self, email):
        result = self._orders.place_order(email, [OrderLine("WIDGET", 2, 1250)])
        return "Order placed." if result.succeeded else result.failure_reason
```
~~~

The admin page is the same shape, so it is not repeated here. It differs only in its name.

### The admin page's repository

The admin page keeps its orders in memory. Nothing is written to `orders.txt`, so only the checkout's orders reach the file.

~~~examples readonly
```csharp
internal sealed class MemoryOrderRepository : IOrderRepository
{
    public List<Order> Orders { get; } = new();

    public void Save(Order order)
    {
        Orders.Add(order);
        Console.WriteLine("Order kept in memory.");
    }
}
```
```python
class MemoryOrderRepository:
    def __init__(self):
        self.orders = []

    def save(self, order):
        self.orders.append(order)
        print("Order kept in memory.")
```
~~~

### The entry point asks the root

The program calls the root for each page, passing in the gateway and the repository that page needs. Then it creates the pages and runs them.

~~~examples readonly
```csharp
var checkout = new CheckoutPage(CompositionRoot.CreateOrderService(new CardPaymentGateway(), new FileOrderRepository()));
var admin = new AdminPage(CompositionRoot.CreateOrderService(new RecordingGateway(), new MemoryOrderRepository()));

Console.WriteLine("Checkout: " + checkout.Buy("alice.carter@example.invalid"));
Console.WriteLine("Admin: " + admin.Buy("alice.carter@example.invalid"));
```
```python
checkout = CheckoutPage(create_order_service(CardPaymentGateway(), FileOrderRepository()))
admin = AdminPage(create_order_service(RecordingGateway(), MemoryOrderRepository()))

print("Checkout: " + checkout.buy("alice.carter@example.invalid"))
print("Admin: " + admin.buy("alice.carter@example.invalid"))
```
~~~

Run the whole program from the Source tab, and the output is the same as in the last step, with the admin's order kept in memory:

~~~text
Charging 2500 cents to alice.carter@example.invalid on the live card service.
Order saved to orders.txt.
Sending a confirmation to alice.carter@example.invalid.
Checkout: Order placed.
Order kept in memory.
Sending a confirmation to alice.carter@example.invalid.
Admin: Order placed.
~~~

## What changed, and what did not

The shared parts are now chosen in one function. If the shop moves its stock to a database, you change one line in the root, and both pages get the change. The pages did not change, and neither did the order service.

> **Aside: the root can be a little rigid.** This root fixes the shared parts and lets the caller choose the gateway and the repository. A larger application might let the root read its settings, or build different services for different needs. Either way, the decisions still live in the root.

> **Common mistake.** Moving the `new` calls into a helper that the pages call themselves. The code is in one file now, but each page still makes the choice. The root must be called from the outside, and the pages must only receive what it returns.

---
