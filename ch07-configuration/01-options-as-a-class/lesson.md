# Options as a Class

The order application so far has two values written straight into its parts: the ten widgets in the stock table, and the file name `orders.txt` in the repository. If you want a store that starts with four widgets, you have to change a class. A class that changes for each store is a class that is wrong for some of them.

The usual fix is an options class. It is a plain class that holds settings and nothing else. A part that needs a setting asks for the options through its constructor, the same way it asks for its other parts. The composition root creates the options, once, from values it chooses.

This step builds one options class, one part that uses it, and the order service. It builds them by hand, so you can see each piece. The next step lets the container do the building.

In C#, the options are wrapped in `IOptions<T>`, the standard .NET wrapper from the `Microsoft.Extensions.Options` package. In Python, the options are a frozen dataclass, which is a class whose fields cannot be changed once it is made.

### The settings class

The settings class holds one setting: the starting stock for each product, keyed by the product's code.

~~~examples readonly
```csharp
public sealed class StoreOptions
{
    public Dictionary<string, int> StartingStock { get; set; } = new();
}
```
```python
@dataclass(frozen=True)
class StoreOptions:
    starting_stock: dict[str, int]
```
~~~

The class has no behavior. It does not reserve stock or place orders. It only says what the settings are, which is what makes it easy to read and easy to change.

### A part that takes the settings

`ConfiguredInventory` is the stock table for this chapter. It keeps the same rules as the library's table, but its starting stock comes from the options. The constructor copies the starting stock into its own table, and then `TryReserve` (C#) or `try_reserve` (Python) works as before.

~~~examples readonly
```csharp
public sealed class ConfiguredInventory : IInventory
{
    private readonly Dictionary<string, int> _stock;

    public ConfiguredInventory(IOptions<StoreOptions> options)
    {
        _stock = new Dictionary<string, int>(options.Value.StartingStock);
    }

    public bool TryReserve(string sku, int quantity)
    {
        var available = _stock.GetValueOrDefault(sku, 0);
        if (available < quantity)
        {
            return false;
        }

        _stock[sku] = available - quantity;
        return true;
    }
}
```
```python
class ConfiguredInventory:
    def __init__(self, options: StoreOptions) -> None:
        self._stock = dict(options.starting_stock)

    def try_reserve(self, sku: str, quantity: int) -> bool:
        available = self._stock.get(sku, 0)
        if available < quantity:
            return False
        self._stock[sku] = available - quantity
        return True
```
~~~

The part does not know where the settings came from. It receives an options object, and that is all it needs.

### Building the parts by hand

The composition root creates the settings, passes them to the stock table, and builds the order service from the parts. This is the same wiring you did in chapter 4, with one new value.

~~~examples readonly
```csharp
var settings = new StoreOptions { StartingStock = { ["WIDGET"] = 10 } };
var inventory = new ConfiguredInventory(Options.Create(settings));
var orders = new OrderService(
    new CardPaymentGateway(),
    inventory,
    new FileOrderRepository(),
    new ConsoleNotifier(),
    new SystemClock());
```
```python
settings = StoreOptions(starting_stock={"WIDGET": 10})
orders = OrderService(
    CardPaymentGateway(),
    ConfiguredInventory(settings),
    FileOrderRepository(),
    ConsoleNotifier(),
    SystemClock(),
)
```
~~~

`Options.Create` wraps the settings class in an `IOptions<StoreOptions>`, which is the type the constructor asks for. The number ten now lives in one line, and it is the only line that changes for another store.

### The two orders

The program places two orders, as in the last chapter. The first takes nine widgets, which leaves one. The second takes two, and the stock table refuses it because only one is left.

~~~examples readonly
```csharp
var first = orders.PlaceOrder("alice.carter@example.invalid", new[] { new OrderLine("WIDGET", 9, 1250) });
Console.WriteLine("First order: " + (first.Succeeded ? "Order placed." : first.FailureReason));

var second = orders.PlaceOrder("alice.carter@example.invalid", new[] { new OrderLine("WIDGET", 2, 1250) });
Console.WriteLine("Second order: " + (second.Succeeded ? "Order placed." : second.FailureReason));
```
```python
first = orders.place_order("alice.carter@example.invalid", [OrderLine("WIDGET", 9, 1250)])
print("First order: " + ("Order placed." if first.succeeded else first.failure_reason))

second = orders.place_order("alice.carter@example.invalid", [OrderLine("WIDGET", 2, 1250)])
print("Second order: " + ("Order placed." if second.succeeded else second.failure_reason))
```
~~~

Run the whole program from the Source tab. The output matches the last chapter, because the setting is still ten:

~~~text
Charging 11250 cents to alice.carter@example.invalid on the live card service.
Order saved to orders.txt.
Sending a confirmation to alice.carter@example.invalid.
First order: Order placed.
Second order: Not enough stock for WIDGET.
~~~

> **Aside: the same result, from a setting instead of a number.** Nothing about the behavior has changed. What has changed is where the number lives. The order service, the payment gateway, and the notifier have no idea that a setting exists.

> **Common mistake.** Reading the setting inside the part with a global lookup, such as a static settings class or an environment variable read in the constructor. The part then depends on a value it did not ask for, and a test cannot give it a different value without changing the global state. Ask for the options through the constructor instead.

---
