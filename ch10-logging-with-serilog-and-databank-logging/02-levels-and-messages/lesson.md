# Levels and Messages

A level tells a reader how serious a message is, and the configuration decides which levels are written. Serilog has Verbose, Debug, Information, Warning, Error, and Fatal, from least serious to most. Python's `logging` has Debug, Info, Warning, Error, and Critical, which cover the same ground with different names.

The minimum level is a setting, and it belongs in the composition root with the rest of the configuration. Set it to Information, and every Debug message is dropped without a change to the code that writes it. This is what lets a program be quiet in production and detailed when a problem is being investigated.

This step writes three kinds of message. A Debug message records that a run has started, and the minimum level drops it. An Information message records a success. A Warning message records a refused order, which is not an error in the program but is worth a reader's attention.

### The minimum level

The level is set once. Debug is below Information, so Debug messages are not written.

~~~examples readonly
```csharp
var log = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console(outputTemplate: "{Level:u3} {Message:l}{NewLine}")
    .CreateLogger();

log.Debug("Starting the order run for {Customer}", customer);
```
```python
logging.basicConfig(level=logging.INFO, format="%(levelname)s %(message)s", stream=sys.stdout)
log = logging.getLogger("orders")

log.debug("Starting the order run for %s", customer)
```
~~~

### A success, with named values

The success message names what happened, and it passes the values as arguments. The template is the same whatever the values are, so a log tool can search for every "Order placed" message and read the totals as fields.

~~~examples readonly
```csharp
var first = orders.PlaceOrder(customer, new[] { new OrderLine("WIDGET", 9, 1250) });
if (first.Succeeded)
{
    log.Information("Order placed for {Customer}: {Total} cents", customer, first.Order!.TotalCents);
}
```
```python
first = orders.place_order(customer, [OrderLine("WIDGET", 9, 1250)])
if first.succeeded:
    log.info("Order placed for %s: %d cents", customer, first.order.total_cents)
```
~~~

### A refusal, at Warning

The second order is refused for lack of stock. The program did what it should, so the refusal is not an error. It is still worth a reader's attention, so it is written at Warning.

~~~examples readonly
```csharp
var second = orders.PlaceOrder(customer, new[] { new OrderLine("WIDGET", 2, 1250) });
if (!second.Succeeded)
{
    log.Warning("Order refused: {Reason}", second.FailureReason);
}
```
```python
second = orders.place_order(customer, [OrderLine("WIDGET", 2, 1250)])
if not second.succeeded:
    log.warning("Order refused: %s", second.failure_reason)
```
~~~

Run the whole program from the Source tab. The Debug line is missing, because the minimum level dropped it. The Python output writes `WARNING` in full:

~~~text
INF Charging 11250 cents to alice.carter@example.invalid
Charging 11250 cents to alice.carter@example.invalid on the live card service.
INF Charge approved: True
Order saved to orders.txt.
Sending a confirmation to alice.carter@example.invalid.
INF Order placed for alice.carter@example.invalid: 11250 cents
WRN Order refused: Not enough stock for WIDGET.
~~~

> **Aside: changing the level changes the output, not the code.** Set `MinimumLevel.Debug()` in the composition root, and the Debug line appears. Nothing else in the program changes.

> **Common mistake.** Writing a refused order at Error. The program handled the refusal correctly, and an error in the logs sends the reader looking for a fault that is not there. Reserve Error for something the program could not handle.

---
