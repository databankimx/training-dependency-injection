# 1. Hard-Coded Dependencies

In the last chapter you met the order service. It needs five things to do its job: a payment gateway, an inventory, an order repository, a notifier, and a clock. The design this tutorial recommends hands those five to the service through its constructor. Chapter 2 builds that design step by step. Here is what the shape looks like, so you recognize it when it comes up.

### The constructor

The service takes its five dependencies as constructor parameters, and stores each one. It never creates any of them itself. Someone else builds them and passes them in.

~~~examples readonly
```csharp
public sealed class OrderService
{
    public OrderService(
        IPaymentGateway payments,
        IInventory inventory,
        IOrderRepository orders,
        INotifier notifier,
        IClock clock)
    {
        // Each dependency is stored from the constructor arguments.
    }
}
```
```python
class OrderService:
    def __init__(self, payments, inventory, orders, notifier, clock):
        # Each dependency is stored from the constructor arguments.
        ...
```
~~~

### What a dependency looks like

Each dependency is described by an interface in C#, or a protocol in Python. The interface lists what a payment gateway can do, and says nothing about how it does it. The constructor can then accept any version of the gateway that has that list.

~~~examples readonly
```csharp
public interface IPaymentGateway
{
    PaymentResult Charge(string customerEmail, long amountCents);
}
```
```python
from typing import Protocol

class PaymentGateway(Protocol):
    def charge(self, customer_email: str, amount_cents: int) -> PaymentResult: ...
```
~~~

This chapter starts somewhere else on purpose: with a version of the service that builds its own dependencies. You need to see the problem in running code before the fix means anything.

The two steps in this chapter show the problem from two sides. The first shows the service creating its own parts, and what that looks like in the code. The second shows what happens when you try to test it.

This chapter has two steps and a summary. The code for each step is broken into pieces in the lesson, and the whole program is in the Source tab, in C# and in Python, so you can run it and see the output yourself.

**Running the C# steps in Visual Studio or VS Code.** Each C# step has its own project file, `main.csproj`, in its step folder. In Visual Studio, open `training-dependency-injection.sln` and set the step's project as the startup project. In VS Code, open the repository folder, and choose Run project associated with this file on the step's `main.cs`. The first lines of each C# file point at the `OrderApp` library, so the file also runs on its own. The output is the same as in the Source tab.

**Libraries.** This chapter uses the order application's models from the samples folder. It does not use any other packages.

---
