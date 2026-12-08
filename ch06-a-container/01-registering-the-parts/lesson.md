# Registering the Parts

A container starts with a list of registrations. Each one says three things: which contract is being asked for, which class fills it, and how long the one it builds should live. The list is the wiring of the application, written in one place, and it is the only part of the program that names the classes.

This step registers the six things the order application needs, in both languages. Nothing is built yet, so the output is a count. The next step asks the container for an order service.

The whole program is in the Source tab, in C# and in Python, and you can run it there. The lesson breaks the code into pieces.

### The C# registrations

In C#, the built-in container is `ServiceCollection`. Each `Add` call is one registration. The first word says the lifetime, and the two type names say the contract and the class.

~~~examples readonly
The Python version of these registrations is in the piece below.
```csharp
var services = new ServiceCollection();
services.AddTransient<IPaymentGateway, CardPaymentGateway>();
services.AddSingleton<IInventory, StockTableInventory>();
services.AddSingleton<IOrderRepository, FileOrderRepository>();
services.AddTransient<INotifier, ConsoleNotifier>();
services.AddSingleton<IClock, SystemClock>();
services.AddTransient<OrderService>();
```
~~~

The inventory and the order repository are singletons, because they must be shared. The stock table has to remember a reservation for the next order, and the repository writes to one file. The payment gateway and the notifier are transient, because they keep no state. The last line registers the order service itself, with no contract in front of it, because the program asks for that class directly.

### The Python registrations

Python has no built-in container, so the lesson includes a small one. It stores each registration in a dictionary, and it can count them. The methods that build objects come in the next step and in the last step of this chapter.

~~~examples readonly
Python only. C# has no equivalent class, because the built-in container does this job.
```python
class MiniContainer:
    def __init__(self):
        self._registrations = {}
        self._singletons = {}

    def add_transient(self, contract, implementation=None):
        self._registrations[contract] = (implementation or contract, "transient")

    def add_singleton(self, contract, implementation=None):
        self._registrations[contract] = (implementation or contract, "singleton")

    def count(self):
        return len(self._registrations)
```
~~~

The Python registrations are the same six lines as in C#, with the same lifetimes. The contract comes first, then the class that fills it. A class registered with no contract, such as `OrderService`, is its own contract.

~~~examples readonly
The C# version of these registrations is in the piece above.
```python
container = MiniContainer()
container.add_transient(PaymentGateway, CardPaymentGateway)
container.add_singleton(Inventory, StockTableInventory)
container.add_singleton(OrderRepository, FileOrderRepository)
container.add_transient(Notifier, ConsoleNotifier)
container.add_singleton(Clock, SystemClock)
container.add_transient(OrderService)
```
~~~

Run the whole program from the Source tab, and the output counts the registrations in each language:

~~~text
Registered 6 services.
~~~

> **Aside: a registration is a promise about how to build the class.** Nothing is built when you register it. The container only remembers the promise, and it keeps the promise when someone asks.

> **Common mistake.** Registering a class with a lifetime that does not match its job. A singleton that keeps one order's state will mix that state into every later order.

---
