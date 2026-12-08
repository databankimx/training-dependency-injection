# Wiring Spread Out

This step has two pages in an imaginary shop. The checkout page takes a real payment. The admin page replays orders without charging a card. Each page builds its own order service, and each makes its own choice of parts. Nothing is wrong yet, and the program works.

The whole program is in the Source tab, in C# and in Python, and you can run it there. The lesson breaks the code into pieces.

### The checkout page builds its own service

The checkout page creates the order service in its own field, and passes in the real parts. The page now decides which card service it uses.

~~~examples readonly
```csharp
internal sealed class CheckoutPage
{
    private readonly OrderService _orders = new(
        new CardPaymentGateway(),
        new StockTableInventory(),
        new FileOrderRepository(),
        new ConsoleNotifier(),
        new SystemClock());

    public string Buy(string email)
    {
        var result = _orders.PlaceOrder(email, new[] { new OrderLine("WIDGET", 2, 1250) });
        return result.Succeeded ? "Order placed." : result.FailureReason!;
    }
}
```
```python
class CheckoutPage:
    def __init__(self):
        self._orders = OrderService(
            CardPaymentGateway(),
            StockTableInventory(),
            FileOrderRepository(),
            ConsoleNotifier(),
            SystemClock(),
        )

    def buy(self, email):
        result = self._orders.place_order(email, [OrderLine("WIDGET", 2, 1250)])
        return "Order placed." if result.succeeded else result.failure_reason
```
~~~

### The admin page builds a second service

The admin page builds a second order service. It makes different choices for the payment gateway and the order repository, and it repeats the other three parts. It does not charge anyone, and it keeps its orders in memory instead of writing them to the file.

~~~examples readonly
```csharp
internal sealed class AdminPage
{
    private readonly OrderService _orders = new(
        new RecordingGateway(),
        new StockTableInventory(),
        new MemoryOrderRepository(),
        new ConsoleNotifier(),
        new SystemClock());

    public string Buy(string email)
    {
        var result = _orders.PlaceOrder(email, new[] { new OrderLine("WIDGET", 2, 1250) });
        return result.Succeeded ? "Order placed." : result.FailureReason!;
    }
}
```
```python
class AdminPage:
    def __init__(self):
        self._orders = OrderService(
            RecordingGateway(),
            StockTableInventory(),
            MemoryOrderRepository(),
            ConsoleNotifier(),
            SystemClock(),
        )

    def buy(self, email):
        result = self._orders.place_order(email, [OrderLine("WIDGET", 2, 1250)])
        return "Order placed." if result.succeeded else result.failure_reason
```
~~~

The admin page needs the recording gateway, so the program includes it. It approves each charge without touching a card.

~~~examples readonly
```csharp
internal sealed class RecordingGateway : IPaymentGateway
{
    public PaymentResult Charge(string customerEmail, long amountCents)
    {
        return new PaymentResult(true, "REC-1");
    }
}
```
```python
class RecordingGateway:
    def charge(self, customer_email, amount_cents):
        return PaymentResult(approved=True, reference="REC-1")
```
~~~

### The admin page's repository

The admin page keeps its orders in a list in memory. Each save adds the order to the list and prints a message, so you can see it happened. Nothing is written to `orders.txt`, so only the checkout's orders reach the file.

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

### The entry point

The program creates the two pages, places one order on each, and prints the result.

~~~examples readonly
```csharp
var checkout = new CheckoutPage();
var admin = new AdminPage();

Console.WriteLine("Checkout: " + checkout.Buy("alice.carter@example.invalid"));
Console.WriteLine("Admin: " + admin.Buy("alice.carter@example.invalid"));
```
```python
checkout = CheckoutPage()
admin = AdminPage()

print("Checkout: " + checkout.buy("alice.carter@example.invalid"))
print("Admin: " + admin.buy("alice.carter@example.invalid"))
```
~~~

Run the whole program from the Source tab, and the output shows both pages. Only the checkout charges a card:

~~~text
Charging 2500 cents to alice.carter@example.invalid on the live card service.
Order saved to orders.txt.
Sending a confirmation to alice.carter@example.invalid.
Checkout: Order placed.
Order kept in memory.
Sending a confirmation to alice.carter@example.invalid.
Admin: Order placed.
~~~

The admin page's order went into memory, so only the checkout wrote a line to `orders.txt`. Run the program again, and the file gets one more line, from the checkout alone. That is why the output no longer shows "Order saved" twice.

## Why this hurts later

Each page now knows which parts it uses, and each one repeats the wiring for the rest of the parts. Suppose the shop moves its stock to a database. You must open both pages and change the stock line in each. If you miss one, the checkout and the admin page quietly use different stock. Nothing fails, and nothing warns you. The two pages simply disagree.

> **Aside: duplication is only part of the problem.** The bigger issue is that every page now has to know how the whole application is assembled. A page should only know what it needs to do its own job.

> **Common mistake.** Thinking that because each page builds its service correctly, the wiring is fine. Correct wiring in two places is still two places to change.

---
