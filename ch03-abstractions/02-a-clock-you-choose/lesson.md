# A Clock You Choose

The order service asks for a clock, and it does not care which one. In this step you give it a clock that always reports the same time. The order then carries that time, and the rest of the service is unchanged.

The whole program is in the Source tab, in C# and in Python, and you can run it there. The lesson breaks the code into pieces.

### The fixed clock

The class has one member, the current time, and it returns a time that was set when the clock was created. It has the same member as the real clock, so it fits the slot the real clock would take.

~~~examples readonly
```csharp
internal sealed class FixedClock : IClock
{
    private readonly DateTimeOffset _now;

    public FixedClock(DateTimeOffset now)
    {
        _now = now;
    }

    public DateTimeOffset UtcNow => _now;
}
```
```python
class FixedClock:
    def __init__(self, now):
        self._now = now

    def utc_now(self):
        return self._now
```
~~~

### Giving the service the clock

The clock is created with a time of 9:00 AM UTC on 1 December 2026. The service is created the same way as in the last chapter, with the clock in the last position. The other four parts are the real ones.

~~~examples readonly
```csharp
var clock = new FixedClock(new DateTimeOffset(2026, 12, 1, 9, 0, 0, TimeSpan.Zero));
var service = new OrderService(
    new CardPaymentGateway(),
    new StockTableInventory(),
    new FileOrderRepository(),
    new ConsoleNotifier(),
    clock);
```
```python
clock = FixedClock(datetime(2026, 12, 1, 9, 0, 0, tzinfo=timezone.utc))
service = OrderService(
    CardPaymentGateway(),
    StockTableInventory(),
    FileOrderRepository(),
    ConsoleNotifier(),
    clock,
)
```
~~~

### Placing the order and reading the time

The order is placed as before. When it succeeds, the program reads the time from the order it received back, and prints it. That time came from the fixed clock, because the service asked the clock for it.

~~~examples readonly
```csharp
var result = service.PlaceOrder(
    "alice.carter@example.invalid",
    new[] { new OrderLine("WIDGET", 2, 1250) });

if (result.Succeeded)
{
    Console.WriteLine($"Order placed at {result.Order!.PlacedAt.UtcDateTime:yyyy-MM-dd HH:mm:ss}.");
}
```
```python
result = service.place_order("alice.carter@example.invalid", [OrderLine("WIDGET", 2, 1250)])
if result.succeeded:
    print(f"Order placed at {result.order.placed_at.strftime('%Y-%m-%d %H:%M:%S')}.")
```
~~~

Run the whole program from the Source tab, and the output shows the fixed time at the end:

~~~text
Charging 2500 cents to alice.carter@example.invalid on the live card service.
Order saved to orders.txt.
Sending a confirmation to alice.carter@example.invalid.
Order placed at 2026-12-01 09:00:00.
~~~

## What changed, and what did not

Only the clock in the last position is new. The service still asks the clock for the time, through the same contract, and it does not know that this clock is not the real one. The order's ID and its lines come from the service, exactly as before.

> **Aside: the real clock is still there.** Nothing in the service was removed. `SystemClock` is still in the Adapters folder, and a program that wants the real time still passes it in. Only the choice has moved.

> **Common mistake.** Thinking the fixed clock is a special case that the service must be told about. The service has no idea. That is the whole point of depending on the contract.

---
