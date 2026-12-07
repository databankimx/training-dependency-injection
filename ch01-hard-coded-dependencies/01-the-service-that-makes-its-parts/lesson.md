# The Service That Makes Its Parts

Here is a version of the order service that does everything itself. Look at the five lines at the top of the class. Each one uses `new` to build a dependency, and the service keeps it for the rest of its life. Nothing is passed in. The service decides what it talks to, and it makes that decision the moment it is created.

The dependencies are concrete classes this time, not interfaces. Each one does its job for real. The card gateway prints the charge it would make, and the file repository writes the order to `orders.txt`, so you can see that each part has run.

The whole program is in the Source tab, in C# and in Python, and you can run it there. Below, the code is broken into pieces, each with its own explanation. Read them in order.

### The card gateway

The first part is the payment gateway. It has one method, `Charge`. It only prints the charge, but it is written as the live version, the one a real shop would use. It approves every charge with the reference `LIVE-1`.

~~~examples readonly
```csharp
internal sealed class CardPaymentGateway
{
    public PaymentResult Charge(string customerEmail, long amountCents)
    {
        Console.WriteLine($"Charging {amountCents} cents to {customerEmail} on the live card service.");
        return new PaymentResult(true, "LIVE-1");
    }
}
```
```python
class CardPaymentGateway:
    def charge(self, customer_email, amount_cents):
        print(f"Charging {amount_cents} cents to {customer_email} on the live card service.")
        return PaymentResult(approved=True, reference="LIVE-1")
```
~~~

### The stock table

The inventory keeps a dictionary of stock, and it starts with ten widgets. `TryReserve` takes the quantity away when there is enough, and returns `false` when there is not. Nothing is taken away when the answer is `false`.

~~~examples readonly
```csharp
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
```
```python
class StockTableInventory:
    def __init__(self):
        self._stock = {"WIDGET": 10}

    def try_reserve(self, sku, quantity):
        if self._stock.get(sku, 0) < quantity:
            return False
        self._stock[sku] -= quantity
        return True
```
~~~

### The file repository

The repository saves an order by adding one line to `orders.txt`. The line holds the customer's email and the order total in cents. It prints a message afterward, so you can see that the save happened.

~~~examples readonly
```csharp
internal sealed class FileOrderRepository
{
    public void Save(Order order)
    {
        File.AppendAllText("orders.txt", $"{order.CustomerEmail} {order.TotalCents}{Environment.NewLine}");
        Console.WriteLine("Order saved to orders.txt.");
    }
}
```
```python
class FileOrderRepository:
    def save(self, order):
        with open("orders.txt", "a", encoding="utf-8") as file:
            file.write(f"{order.customer_email} {order.total_cents}\n")
        print("Order saved to orders.txt.")
```
~~~

### The notifier and the clock

The notifier prints a message instead of sending an email. The clock returns the current time in UTC. Both are kept small on purpose. The point of this chapter is which class creates them, not what they do.

~~~examples readonly
```csharp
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
```
```python
class ConsoleNotifier:
    def send(self, recipient, message):
        print(f"Sending a confirmation to {recipient}.")

class SystemClock:
    def utc_now(self):
        return datetime.now(timezone.utc)
```
~~~

### The five lines that create the parts

This is the heart of the chapter. The service has no constructor, and it does not take any parts from outside. Each field is set to a new part as soon as the service is built. `_payments` is the gateway, `_inventory` the stock table, and so on, in the same order as the five dependencies you met in the introduction. Nothing outside the class can change them.

~~~examples readonly
```csharp
internal sealed class HardCodedOrderService
{
    private readonly CardPaymentGateway _payments = new();
    private readonly StockTableInventory _inventory = new();
    private readonly FileOrderRepository _orders = new();
    private readonly ConsoleNotifier _notifier = new();
    private readonly SystemClock _clock = new();
```
```python
class HardCodedOrderService:
    def __init__(self):
        self._payments = CardPaymentGateway()
        self._inventory = StockTableInventory()
        self._orders = FileOrderRepository()
        self._notifier = ConsoleNotifier()
        self._clock = SystemClock()
```
~~~

### Checking the order lines

The method starts by refusing an empty order. Then it reserves the stock for each line. If one line cannot be reserved, the method stops and reports why. Stock already reserved for earlier lines is not given back, which is a point you will return to in a later chapter.

~~~examples readonly
```csharp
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
```
```python
    def place_order(self, customer_email, lines):
        if len(lines) == 0:
            return PlaceOrderResult.failure("An order needs at least one line.")

        for line in lines:
            if not self._inventory.try_reserve(line.sku, line.quantity):
                return PlaceOrderResult.failure(f"Not enough stock for {line.sku}.")
```
~~~

### Charging and building the order

Next, the method works out the total and asks the gateway to charge it. If the gateway declines, the method stops. Otherwise it builds the order, with a new ID, the customer's email, the lines, and the time from the clock the service created for itself.

~~~examples readonly
```csharp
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
```
```python
        total_cents = sum(line.quantity * line.unit_price_cents for line in lines)
        payment = self._payments.charge(customer_email, total_cents)
        if not payment.approved:
            return PlaceOrderResult.failure("The payment was declined.")

        order = Order(
            id=uuid.uuid4().hex,
            customer_email=customer_email,
            lines=tuple(lines),
            placed_at=self._clock.utc_now(),
        )
```
~~~

### Saving, notifying, and returning

The last part of the method saves the order, sends the confirmation, and returns a success result. The two closing braces in C# end the method and then the class.

~~~examples readonly
```csharp
        _orders.Save(order);
        _notifier.Send(customerEmail, $"Thanks for your order {order.Id}.");

        return PlaceOrderResult.Success(order);
    }
}
```
```python
        self._orders.save(order)
        self._notifier.send(customer_email, f"Thanks for your order {order.id}.")

        return PlaceOrderResult.success(order)
```
~~~

### Starting it

These three lines create the service, place an order, and print the result. The caller creates nothing except the service itself, and the service creates everything else. In the C# file these lines come first, because C# requires top-level statements to appear before the classes. In the Python file they come last, because Python reads from the top down.

~~~examples readonly
```csharp
var service = new HardCodedOrderService();
var result = service.PlaceOrder(
    "alice.carter@example.invalid",
    new[] { new OrderLine("WIDGET", 2, 1250) });

Console.WriteLine(result.Succeeded ? "Order placed." : result.FailureReason);
```
```python
service = HardCodedOrderService()
result = service.place_order("alice.carter@example.invalid", [OrderLine("WIDGET", 2, 1250)])
print("Order placed." if result.succeeded else result.failure_reason)
```
~~~

Run the whole program from the Source tab, and you get this output. Each part prints its own line, and the last line says the order was placed:

~~~text
Charging 2500 cents to alice.carter@example.invalid on the live card service.
Order saved to orders.txt.
Sending a confirmation to alice.carter@example.invalid.
Order placed.
~~~

The output matches the order application from the last chapter, with the same charge, the same stock check, and the same steps in the same order. The difference is who builds the parts.

## What the `new` lines cost you

The service now depends on `CardPaymentGateway` by name. If the company switches to a different payment provider, you open `HardCodedOrderService` and change it. If the stock table moves to a database, you open it again. Every change to a part reaches into the class that uses it.

The service also cannot be given something else. It has no constructor parameter to pass a different gateway through, so there is no way to hand it a version that does not charge a card. That is the problem the next step makes visible.

> **Aside: `new` is not wrong.** Creating a simple value, such as a list or a string, with `new` is perfectly fine. The trouble starts when a class creates the services it depends on, because those services are where the decisions are made.

> **Common mistake.** Thinking the problem is only about tests. It starts with tests, but the same `new` lines make the service harder to change, harder to reuse, and harder to read.

---
