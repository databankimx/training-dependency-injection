# A Failure That Is Logged

Sometimes a part fails, and the program has to decide what to do. This step uses a notifier that cannot send the confirmation. The decision here is to keep the order, because the customer has already been charged and the order is saved. The failure is logged at Error, with the reason, so someone can follow it up.

The decision belongs to the decorator, not to the order service. The order service receives a notifier and trusts it. A different program might decide the opposite, and rethrow the error so the caller sees it. Either choice is a design decision, and it should be written down where the failure is handled.

### A notifier that fails

The broken notifier throws every time it is asked to send. It stands in for a mail server that does not answer.

~~~examples readonly
```csharp
public sealed class BrokenNotifier : INotifier
{
    public void Send(string recipient, string message) =>
        throw new InvalidOperationException("The mail server did not answer.");
}
```
```python
class BrokenNotifier:
    def send(self, recipient: str, message: str) -> None:
        raise RuntimeError("The mail server did not answer.")
```
~~~

### A decorator that logs the failure

The decorator calls the real notifier inside a `try`. If the call fails, it logs at Error. The template includes the reason, taken from the error's message. The exception object is passed as well, so a sink that writes exceptions can include its stack trace. The template in this step does not write exceptions, so only the message appears here.

~~~examples readonly
```csharp
public sealed class LoggingNotifier : INotifier
{
    private readonly INotifier _inner;
    private readonly Serilog.ILogger _log;

    public LoggingNotifier(INotifier inner, Serilog.ILogger log)
    {
        _inner = inner;
        _log = log;
    }

    public void Send(string recipient, string message)
    {
        try
        {
            _inner.Send(recipient, message);
        }
        catch (Exception error)
        {
            _log.Error(error, "Could not send the confirmation to {Recipient}: {Reason}", recipient, error.Message);
        }
    }
}
```
```python
class LoggingNotifier:
    def __init__(self, inner, log: logging.Logger) -> None:
        self._inner = inner
        self._log = log

    def send(self, recipient: str, message: str) -> None:
        try:
            self._inner.send(recipient, message)
        except Exception as error:
            self._log.error("Could not send the confirmation to %s: %s", recipient, error)
```
~~~

Python's `error` is written in the message, and the traceback is not printed, because `error` is not passed as exception information. Python's `logging` prints a traceback only when the call asks for one.

### One order with a failing notifier

The program builds the order service with the real gateway and repository, and with the logging decorator around the broken notifier. The order is placed, and the result is logged.

~~~examples readonly
```csharp
var orders = new OrderService(
    new CardPaymentGateway(),
    new StockTableInventory(),
    new FileOrderRepository(),
    new LoggingNotifier(new BrokenNotifier(), log),
    new SystemClock());

var result = orders.PlaceOrder("alice.carter@example.invalid", new[] { new OrderLine("WIDGET", 2, 1250) });
log.Information("Order result: {Succeeded}", result.Succeeded);
```
```python
orders = OrderService(
    CardPaymentGateway(),
    StockTableInventory(),
    FileOrderRepository(),
    LoggingNotifier(BrokenNotifier(), log),
    SystemClock(),
)

result = orders.place_order("alice.carter@example.invalid", [OrderLine("WIDGET", 2, 1250)])
log.info("Order result: %s", result.succeeded)
```
~~~

Run the whole program from the Source tab. The order is charged and saved, the failure is logged at Error, and the result still says the order succeeded:

~~~text
Charging 2500 cents to alice.carter@example.invalid on the live card service.
Order saved to orders.txt.
ERR Could not send the confirmation to alice.carter@example.invalid: The mail server did not answer.
INF Order result: True
~~~

The Python output is the same, except that the levels are written in full, as `ERROR` and `INFO`.

> **Aside: the log says what the program chose.** The error line states the reason and the customer. A reader can see that the order was kept, because the result line after it says so.

> **Common mistake.** Catching the error and logging nothing. A failure that is caught silently is the hardest kind to find later. Log every failure you catch, even when you choose to carry on.

---
