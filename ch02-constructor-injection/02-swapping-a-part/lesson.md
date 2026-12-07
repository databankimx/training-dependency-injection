# Swapping a Part

The last step passed in five parts, and the service worked. This step swaps one of them, and shows that the service does not need to change to allow it.

The part to swap is the payment gateway. A new one has been written that declines every charge. It fits the same slot in the constructor, because it has the same list of things a payment gateway can do. The lesson breaks the code into three pieces. The whole program is in the Source tab, in C# and in Python, and you can run it there.

### The declining gateway

The new gateway has the same method as the real one, `Charge`, with the same parameters. The only difference is the answer. It always says no, and it does not charge anything.

~~~examples readonly
```csharp
// A payment gateway that declines every charge. It has the same method as the real one.
internal sealed class DecliningGateway : IPaymentGateway
{
    public PaymentResult Charge(string customerEmail, long amountCents)
    {
        return new PaymentResult(false, "DECLINED-1");
    }
}
```
```python
# A payment gateway that declines every charge. It has the same method as the real one.
class DecliningGateway:
    def charge(self, customer_email, amount_cents):
        return PaymentResult(approved=False, reference="DECLINED-1")
```
~~~

In the C# file, this class sits at the bottom, after the top-level statements, because C# requires those statements to come first. The class is shown here first so you can read it before the code that uses it.

### Creating the service with the declining gateway

The only argument that changes is the first one. The other four are the same parts you saw in the last step. The `OrderService` class is untouched.

~~~examples readonly
```csharp
using System;
using OrderApp;
using OrderApp.Adapters;
using OrderApp.Models;
using OrderApp.Ports;

var service = new OrderService(
    new DecliningGateway(),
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
    PaymentResult,
    StockTableInventory,
    SystemClock,
)

service = OrderService(
    DecliningGateway(),
    StockTableInventory(),
    FileOrderRepository(),
    ConsoleNotifier(),
    SystemClock(),
)
```
~~~

### Placing the order

The order is placed exactly as before, with the same two widgets, and the result is printed.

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

Run the whole program from the Source tab, and the output is one line:

~~~text
The payment was declined.
~~~

The order was refused, and nothing was charged, saved, or sent. The stock was reserved before the charge was attempted, so within that run the stock table holds eight widgets afterward. Each run starts fresh with ten, so this is the order rule at work, not something the swap caused.

## What changed, and what did not

The only line that changed is the one that creates the payment gateway. The `OrderService` class is the same class you used in the last step. Its method, `PlaceOrder`, is the same method, and it has the same rules. It simply received a different part, and behaved in the way that part asked it to.

That is what the list of abilities in the interface or protocol is for. `OrderService` depends on what a payment gateway can do, which is to charge a customer and return an answer. It does not depend on how the gateway does it. So any part with that list of abilities can take the slot.

> **Aside: a part is only as good as its answer.** The service trusts the gateway's answer, so a gateway that approves everything, or declines everything, changes the outcome of every order. That is why the choice of part matters, even though the service code does not change.

> **Common mistake.** Thinking that swapping a part means editing the service. If a swap needs the service to change, the service was probably still depending on something it should not have depended on, such as a particular class rather than its list of abilities.

---
