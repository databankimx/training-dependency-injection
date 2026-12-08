# Settings Through the Container

The last step built the parts by hand, with the settings passed in directly. This step puts the settings into the container, the same way it holds the other registrations. You ask the container for an order service, and it hands the settings to the stock table for you.

The point of this step is the second half. The program builds two stores from the same code. One starts with ten widgets, and the other starts with four. The order service and every other part are identical in both. Only the setting differs, and the setting is the only thing that changes the result.

The whole program is in the Source tab, in C# and in Python. The lesson breaks the code into pieces. The classes `StoreOptions` and `ConfiguredInventory` are the same as in the last step, so this lesson shows only what is new.

### Registering the settings

In C#, the container has a method called `Configure`. You give it the settings class and an action that sets its values. The container builds an `IOptions<StoreOptions>` from that action, so `ConfiguredInventory` receives the options through its constructor, as before.

~~~examples readonly
```csharp
services.Configure<StoreOptions>(store => store.StartingStock["WIDGET"] = startingWidgets);
services.AddSingleton<IInventory, ConfiguredInventory>();
```
~~~

The inventory is still a singleton, so every order placed in one store shares one stock table, just as in chapter 5.

In Python, the small container has no `Configure`. It has `add_instance`, which registers a value you already have. Each time the container is asked for that value, it returns the same object.

~~~examples readonly
```python
def add_instance(self, contract, instance):
    # Register a value that already exists. Every time it is asked for, the container returns it.
    self._registrations[contract] = (lambda: instance, "singleton")
```
~~~

The lambda is a function with no parameters that returns the instance. The container calls it, and gets the value back. This is the only change to `MiniContainer` in this step.

### Building one store from the container

The function `BuildOrderService` (C#) or `build_order_service` (Python) registers everything for one store, and asks the container for the order service. The registrations are the only code that knows the setting exists. The order service never sees it.

~~~examples readonly
```csharp
OrderService BuildOrderService(int startingWidgets)
{
    var services = new ServiceCollection();
    services.Configure<StoreOptions>(store => store.StartingStock["WIDGET"] = startingWidgets);
    services.AddSingleton<IInventory, ConfiguredInventory>();
    services.AddSingleton<IOrderRepository, FileOrderRepository>();
    services.AddTransient<IPaymentGateway, CardPaymentGateway>();
    services.AddTransient<INotifier, ConsoleNotifier>();
    services.AddSingleton<IClock, SystemClock>();
    services.AddTransient<OrderService>();

    return services.BuildServiceProvider().GetRequiredService<OrderService>();
}
```
```python
def build_order_service(starting_widgets: int) -> OrderService:
    container = MiniContainer()
    container.add_instance(StoreOptions, StoreOptions(starting_stock={"WIDGET": starting_widgets}))
    container.add_singleton(Inventory, ConfiguredInventory)
    container.add_singleton(OrderRepository, FileOrderRepository)
    container.add_transient(PaymentGateway, CardPaymentGateway)
    container.add_transient(Notifier, ConsoleNotifier)
    container.add_singleton(Clock, SystemClock)
    container.add_transient(OrderService)
    return container.resolve(OrderService)
```
~~~

Each call makes a new container, so each store has its own stock table. Nothing is shared between the two stores.

### Two stores, one program

The program builds a store with ten widgets and a store with four. It sends each one an order for nine widgets.

~~~examples readonly
```csharp
var tenWidgets = BuildOrderService(10);
var fourWidgets = BuildOrderService(4);

var first = tenWidgets.PlaceOrder("alice.carter@example.invalid", new[] { new OrderLine("WIDGET", 9, 1250) });
Console.WriteLine("Ten in stock, nine ordered: " + (first.Succeeded ? "Order placed." : first.FailureReason));

var second = fourWidgets.PlaceOrder("alice.carter@example.invalid", new[] { new OrderLine("WIDGET", 9, 1250) });
Console.WriteLine("Four in stock, nine ordered: " + (second.Succeeded ? "Order placed." : second.FailureReason));
```
```python
ten_widgets = build_order_service(10)
four_widgets = build_order_service(4)

first = ten_widgets.place_order("alice.carter@example.invalid", [OrderLine("WIDGET", 9, 1250)])
print("Ten in stock, nine ordered: " + ("Order placed." if first.succeeded else first.failure_reason))

second = four_widgets.place_order("alice.carter@example.invalid", [OrderLine("WIDGET", 9, 1250)])
print("Four in stock, nine ordered: " + ("Order placed." if second.succeeded else second.failure_reason))
```
~~~

Run the whole program from the Source tab. The first order is charged, and the second is refused before any charge, because the second store never had nine widgets:

~~~text
Charging 11250 cents to alice.carter@example.invalid on the live card service.
Order saved to orders.txt.
Sending a confirmation to alice.carter@example.invalid.
Ten in stock, nine ordered: Order placed.
Four in stock, nine ordered: Not enough stock for WIDGET.
~~~

> **Aside: the code did not change between the two stores.** You changed one argument. Everything else, from the order service to the notifier, is identical, and the difference in the result comes from the setting alone.

> **Common mistake.** Registering the options as a singleton of the inventory, or building the inventory with `new` inside the order service. The container can supply the settings only when the part asks for them through its constructor. If the part builds its own stock table, the setting never reaches it.

---
