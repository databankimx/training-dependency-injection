# Fakes for the Parts

The order service asks four parts for help: a payment gateway, a repository, a notifier, and a clock. In production, those parts charge a card, write a file, print a message, and read the computer's clock. In a test you want none of that. You want to know what the order service asked each part to do, and whether it asked the right things.

A fake answers that question. It takes the place of a part, does the minimum the test needs, and writes down what it was asked. The test can then look at the record.

This step builds four fakes and places one order with them. The stock table is the library's real `StockTableInventory`, because the stock table has no outside effects. The whole program is in the Source tab, in C# and in Python.

### The clock that stays still

The fake clock always returns the same time. A test that checks when an order was placed can then expect one exact value.

~~~examples readonly
```csharp
public sealed class FakeClock : IClock
{
    public DateTimeOffset UtcNow { get; } = new DateTimeOffset(2026, 12, 1, 9, 0, 0, TimeSpan.Zero);
}
```
```python
class FakeClock:
    def utc_now(self) -> datetime:
        return datetime(2026, 12, 1, 9, 0, 0, tzinfo=timezone.utc)
```
~~~

### The gateway that records

The fake gateway writes each charge into a list. It approves by default. A test can ask for a gateway that declines, and the gateway then returns a declined result.

~~~examples readonly
```csharp
public sealed class FakeGateway : IPaymentGateway
{
    private readonly bool _approve;

    public FakeGateway(bool approve = true) => _approve = approve;

    public List<(string Email, long Cents)> Charges { get; } = new();

    public PaymentResult Charge(string customerEmail, long amountCents)
    {
        Charges.Add((customerEmail, amountCents));
        return new PaymentResult(_approve, _approve ? "FAKE-1" : "DECLINED");
    }
}
```
```python
class FakeGateway:
    def __init__(self, approve: bool = True) -> None:
        self._approve = approve
        self.charges: list[tuple[str, int]] = []

    def charge(self, customer_email: str, amount_cents: int) -> PaymentResult:
        self.charges.append((customer_email, amount_cents))
        return PaymentResult(approved=self._approve, reference="FAKE-1" if self._approve else "DECLINED")
```
~~~

The fake repository and the fake notifier follow the same pattern. Each keeps a list of what it was given. Their code is in the step's file.

### One order, with fakes

The program builds the order service with the four fakes and the real stock table, and places one order for two widgets. Then it reads the record each fake kept.

~~~examples readonly
```csharp
var clock = new FakeClock();
var gateway = new FakeGateway();
var repository = new FakeRepository();
var notifier = new FakeNotifier();
var orders = new OrderService(gateway, new StockTableInventory(), repository, notifier, clock);

var result = orders.PlaceOrder("alice.carter@example.invalid", new[] { new OrderLine("WIDGET", 2, 1250) });
Console.WriteLine("Placed: " + result.Succeeded);
Console.WriteLine("Charged: " + gateway.Charges[0].Cents + " cents");
Console.WriteLine("Saved: " + repository.Saved.Count + " order(s)");
Console.WriteLine("Placed at: " + result.Order!.PlacedAt.ToString("yyyy-MM-dd HH:mm:ss"));
Console.WriteLine("Confirmation sent to: " + notifier.Sent[0].Recipient);
```
```python
clock = FakeClock()
gateway = FakeGateway()
repository = FakeRepository()
notifier = FakeNotifier()
orders = OrderService(gateway, StockTableInventory(), repository, notifier, clock)

result = orders.place_order("alice.carter@example.invalid", [OrderLine("WIDGET", 2, 1250)])
print("Placed: " + str(result.succeeded))
print("Charged: " + str(gateway.charges[0][1]) + " cents")
print("Saved: " + str(len(repository.saved)) + " order(s)")
print("Placed at: " + result.order.placed_at.strftime("%Y-%m-%d %H:%M:%S"))
print("Confirmation sent to: " + notifier.sent[0][0])
```
~~~

Run the whole program from the Source tab. Nothing is printed by the fakes themselves. Every line of output comes from the program reading what the fakes recorded:

~~~text
Placed: True
Charged: 2500 cents
Saved: 1 order(s)
Placed at: 2026-12-01 09:00:00
Confirmation sent to: alice.carter@example.invalid
~~~

> **Aside: the fakes are the test's eyes.** The order service never knows it is talking to a fake. It calls the same methods it calls in production, and the fake keeps the record that the test will read.

> **Common mistake.** Making a fake do real work, such as writing to a real file, because it is easy. A fake that touches the outside world brings back the problems the fake was meant to remove: slow tests, and tests that change shared data.

---
