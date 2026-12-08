# The Service Locator

A service locator is a place where registrations are kept, and any class can ask it for a service. It is tempting because it removes the constructor parameters. The checkout page below asks for the order service when it needs it, and its constructor is empty.

The code works. It places an order, and the output looks right. The problem is what the class does not say. Read the constructor of `CheckoutPage`: it takes nothing, but the page cannot work without an order service. That need is hidden inside the `Buy` method, where a reader will not look first.

This step runs the locator version. The next step shows what the hidden need costs.

### The locator

The locator is a shared place for registrations. Anything in the program can register a service, and anything can ask for it.

~~~examples readonly
```csharp
public static class Locator
{
    private static readonly Dictionary<Type, object> Services = new();

    public static void Register<T>(T service) where T : notnull => Services[typeof(T)] = service;

    public static T Get<T>()
    {
        if (!Services.TryGetValue(typeof(T), out var service))
        {
            throw new InvalidOperationException($"No service is registered for {typeof(T).Name}.");
        }
        return (T)service;
    }
}
```
```python
class ServiceLocator:
    _services: dict = {}

    @classmethod
    def register(cls, contract, service) -> None:
        cls._services[contract] = service

    @classmethod
    def get(cls, contract):
        if contract not in cls._services:
            raise LookupError(f"No service is registered for {contract.__name__}.")
        return cls._services[contract]
```
~~~

### The page that asks the locator

The checkout page has no constructor parameters. When it needs an order service, it asks the locator for one.

~~~examples readonly
```csharp
public sealed class CheckoutPage
{
    public PlaceOrderResult Buy(string email, OrderLine line) =>
        Locator.Get<OrderService>().PlaceOrder(email, new[] { line });
}
```
```python
class CheckoutPage:
    def buy(self, email: str, line: OrderLine):
        return ServiceLocator.get(OrderService).place_order(email, [line])
```
~~~

### Registering at the start

The program registers one order service at startup, built from the library's real parts. Then it buys two widgets through the page.

~~~examples readonly
```csharp
Locator.Register(new OrderService(
    new CardPaymentGateway(),
    new StockTableInventory(),
    new FileOrderRepository(),
    new ConsoleNotifier(),
    new SystemClock()));

var page = new CheckoutPage();
var result = page.Buy("alice.carter@example.invalid", new OrderLine("WIDGET", 2, 1250));
Console.WriteLine("Bought: " + (result.Succeeded ? "Order placed." : result.FailureReason));
```
```python
ServiceLocator.register(OrderService, OrderService(
    CardPaymentGateway(),
    StockTableInventory(),
    FileOrderRepository(),
    ConsoleNotifier(),
    SystemClock(),
))

page = CheckoutPage()
result = page.buy("alice.carter@example.invalid", OrderLine("WIDGET", 2, 1250))
print("Bought: " + ("Order placed." if result.succeeded else result.failure_reason))
```
~~~

Run the whole program from the Source tab. The output looks like any other successful order:

~~~text
Charging 2500 cents to alice.carter@example.invalid on the live card service.
Order saved to orders.txt.
Sending a confirmation to alice.carter@example.invalid.
Bought: Order placed.
~~~

> **Aside: the locator is the composition root, moved.** The registration at the start is still the place where the parts are chosen. The problem is that the checkout page reaches into that place on its own, instead of being given what it needs.

> **Common mistake.** Thinking a locator is acceptable because the code runs. A class that asks a locator for its needs can run fine in one program, and then fail in a test, a second program, or a different setup, with no warning from the constructor.

---
