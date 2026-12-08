# Where the Root Belongs

The last step put the wiring in one place. This step is about where that place is called from. The answer is short: the composition root is called once, at the start of the program, and everything else receives what it builds. Nothing is run here. You are reading rules and one example of how they break.

### The rule, in the entry point

The entry point is the code that starts the program. It is the only code that calls the root. In the last step it looked like this.

~~~examples readonly
```csharp
var checkout = new CheckoutPage(CompositionRoot.CreateOrderService(new CardPaymentGateway(), new FileOrderRepository()));
```
```python
checkout = CheckoutPage(create_order_service(CardPaymentGateway(), FileOrderRepository()))
```
~~~

Every class below the entry point receives its parts. The checkout page never asks where its service came from. It was handed to it.

### The mistake: a class that calls the root

Suppose someone moves the call into the page, so that the page builds its own service from the root. The code looks tidy, because the wiring is in one function. The page still decides its parts, and now it hides that decision.

~~~examples readonly
```csharp
internal sealed class CheckoutPage
{
    public string Buy(string email)
    {
        var orders = CompositionRoot.CreateOrderService(new CardPaymentGateway(), new FileOrderRepository());
        var result = orders.PlaceOrder(email, new[] { new OrderLine("WIDGET", 2, 1250) });
        return result.Succeeded ? "Order placed." : result.FailureReason!;
    }
}
```
```python
class CheckoutPage:
    def buy(self, email):
        orders = create_order_service(CardPaymentGateway(), FileOrderRepository())
        result = orders.place_order(email, [OrderLine("WIDGET", 2, 1250)])
        return "Order placed." if result.succeeded else result.failure_reason
```
~~~

The page's constructor now has nothing to say about its service. You cannot give the page a different order service in a test, because the page builds its own. A reader of the page's constructor sees no dependencies, and has to read the body to find them. That is the hidden dependency the design was meant to remove.

The fix is to take the service back through the constructor, as in the last step. The root is then called in the entry point, and only there.

### Rules to keep

* The composition root is called once, from the entry point, at the start of the program.
* Every other class receives what it needs through its constructor.
* A class never calls the root, and never calls `new` on a dependency it uses.
* A class that needs a different part is given a different service, not a way to build one.

> **Aside: bigger applications have the same shape.** Web frameworks and larger programs have their own startup code, which is where the root belongs. The name for the job is the same: the place that builds the whole application once, and hands the parts out.

> **Common mistake.** Calling the root from a helper that many classes share, so that the wiring is effectively everywhere again. A helper that is called from many places spreads the wiring out just as much as the `new` lines did.

---
