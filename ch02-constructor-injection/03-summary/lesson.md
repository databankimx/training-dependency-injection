# Summary: Constructor Injection

You now know how a class gets its parts without building them, and what that makes possible.

## What you learned

* A service takes its dependencies through its constructor, and creates none of them.
* The place that creates the service chooses the parts. That is the only place that needs to know which parts are used.
* A part can be swapped for another with the same abilities, and the service does not change.
* The service still trusts whatever a part returns, so the choice of part affects every result.

## The picture so far

The arrows now run the other way. The entry point creates the five parts, and passes them to the service through its constructor. The service only receives them. The payment gateway in its slot can be the card gateway or the declining one, and the service does not change.

```mermaid
flowchart TD
    Entry["Entry point"] -->|"new"| Pay["CardPaymentGateway or DecliningGateway"]
    Entry -->|"new"| Stock["StockTableInventory"]
    Entry -->|"new"| Files["FileOrderRepository"]
    Entry -->|"new"| Notes["ConsoleNotifier"]
    Entry -->|"new"| Clock["SystemClock"]
    Entry -->|"all five through the constructor"| Service["OrderService"]
    Service -->|"PlaceOrder"| Result["PlaceOrderResult"]
```

## Quizzes

Three questions. Pick an answer, and read the explanation whichever way it goes.

```quiz
When the payment gateway is swapped in the second step, which code had to change?
○ The OrderService class.
→ The service did not change. It received a different part through its constructor.
◉ Only the line that creates the service, where the declining gateway is passed in.
→ Right. The choice of part is made where the service is created.
○ Every class that uses a payment gateway.
→ Only the code that creates the service needs to know which gateway is used.
```

```quiz
What does OrderService depend on, so that a new gateway can take the same slot?
◉ The list of abilities a payment gateway has, which is its interface or protocol.
→ Right. Any part with the same abilities can be passed in.
○ The name of the payment gateway class.
→ A name does not allow a swap. What matters is what the gateway can do.
○ The gateway's source code, so the service can read how it works.
→ The service does not read the gateway's code. It only uses the abilities the interface lists.
```

```quiz
Why is a constructor parameter that is ignored a sign of a half-finished design?
○ Because the compiler refuses to build the class.
→ The compiler accepts it. The problem is in the design.
○ Because parameters must all be used in every method.
→ No such rule exists. The concern is whether the parameter controls behavior.
◉ Because the class still creates that part itself, so the parameter does not control what the class uses.
→ Right. If the class calls new on the part, the part passed in is never used.
```

---
