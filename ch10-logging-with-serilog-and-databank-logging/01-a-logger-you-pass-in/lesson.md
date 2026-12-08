# A Logger You Pass In

This step makes the logger a part. The composition root configures Serilog once, with a console sink and a minimum level. It then passes the logger into a payment gateway decorator. A decorator is a class that wraps another class with the same contract. This one logs before and after each charge, and then calls the real gateway.

The order service does not know the decorator exists. It receives an `IPaymentGateway`, as always, and the composition root decides that the gateway it receives also logs.

### The logger, configured in one place

The configuration is written once, in the composition root. It sets the minimum level to Information, so Debug messages are not written. It writes to the console, with a template that shows only the level and the message. The template is what makes the output in this step short and repeatable.

~~~examples readonly
```csharp
var log = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console(outputTemplate: "{Level:u3} {Message:l}{NewLine}")
    .CreateLogger();
```
```python
logging.basicConfig(level=logging.INFO, format="%(levelname)s %(message)s", stream=sys.stdout)
log = logging.getLogger("orders")
```
~~~

In Python, `basicConfig` sets the same things in one call: the level, the format, and the stream. The format writes the level name and the message. Python names the levels differently, so its output shows `INFO` where Serilog shows `INF`.

### A decorator that logs each charge

The decorator takes the real gateway and the logger through its constructor. Each message uses a template with a named value, such as `{Amount}`, not a message built with string concatenation. The sink can then keep the values as data, which matters once logs are read by a tool.

~~~examples readonly
```csharp
public sealed class LoggingPaymentGateway : IPaymentGateway
{
    private readonly IPaymentGateway _inner;
    private readonly Serilog.ILogger _log;

    public LoggingPaymentGateway(IPaymentGateway inner, Serilog.ILogger log)
    {
        _inner = inner;
        _log = log;
    }

    public PaymentResult Charge(string customerEmail, long amountCents)
    {
        _log.Information("Charging {Amount} cents to {Email}", amountCents, customerEmail);
        var result = _inner.Charge(customerEmail, amountCents);
        _log.Information("Charge approved: {Approved}", result.Approved);
        return result;
    }
}
```
```python
class LoggingPaymentGateway:
    def __init__(self, inner, log: logging.Logger) -> None:
        self._inner = inner
        self._log = log

    def charge(self, customer_email: str, amount_cents: int):
        self._log.info("Charging %d cents to %s", amount_cents, customer_email)
        result = self._inner.charge(customer_email, amount_cents)
        self._log.info("Charge approved: %s", result.approved)
        return result
```
~~~

### One order, logged

The program builds the order service with the decorated gateway and the library's other real parts. It places one order, and then logs the result through the same logger.

~~~examples readonly
```csharp
var orders = new OrderService(
    new LoggingPaymentGateway(new CardPaymentGateway(), log),
    new StockTableInventory(),
    new FileOrderRepository(),
    new ConsoleNotifier(),
    new SystemClock());

var result = orders.PlaceOrder("alice.carter@example.invalid", new[] { new OrderLine("WIDGET", 2, 1250) });
log.Information("Order result: {Succeeded}", result.Succeeded);
```
```python
orders = OrderService(
    LoggingPaymentGateway(CardPaymentGateway(), log),
    StockTableInventory(),
    FileOrderRepository(),
    ConsoleNotifier(),
    SystemClock(),
)

result = orders.place_order("alice.carter@example.invalid", [OrderLine("WIDGET", 2, 1250)])
log.info("Order result: %s", result.succeeded)
```
~~~

Run the whole program from the Source tab. The lines starting with a level come from the logger. The other lines come from the library's own parts, which print without the logger:

~~~text
INF Charging 2500 cents to alice.carter@example.invalid
Charging 2500 cents to alice.carter@example.invalid on the live card service.
INF Charge approved: True
Order saved to orders.txt.
Sending a confirmation to alice.carter@example.invalid.
INF Order result: True
~~~

The Python output is the same, except that each level is written in full, as `INFO`.

> **Aside: the decorator needs no change to the order service.** The gateway is still an `IPaymentGateway`. Logging is added around it, in the composition root, which is the only place that knows the decorator exists.

> **Common mistake.** Calling `Log.Information` or a similar global in the middle of a class. The class then depends on a logger it did not ask for, and a test cannot give it another one. Pass the logger in, as this step does.

---
