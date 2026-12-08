# Checking Settings Early

Settings are written by people, and people make mistakes. A stock of minus one widgets is not a store, but nothing in the last two steps would stop it. The program would build the stock table without complaint, and the first problem would show up later, when an order arrived.

The better place to catch the mistake is where the settings enter the part. The constructor of `ConfiguredInventory` already receives the settings, so it can check them before it copies anything. If a value is wrong, the part refuses to be built. In the container, that refusal happens when the order service is first asked for, which is before any customer has ordered.

This step shows the check in both languages, and then runs one good set of settings and one bad set.

### The check

The constructor loops over the starting stock, and refuses any negative count. In C#, it throws an `InvalidOperationException` with a message that names the product. In Python, it raises a `ValueError` with the same message.

~~~examples readonly
```csharp
public ConfiguredInventory(IOptions<StoreOptions> options)
{
    foreach (var (sku, count) in options.Value.StartingStock)
    {
        if (count < 0)
        {
            throw new InvalidOperationException($"Starting stock for {sku} cannot be negative.");
        }
    }

    _stock = new Dictionary<string, int>(options.Value.StartingStock);
}
```
```python
def __init__(self, options: StoreOptions) -> None:
    for sku, count in options.starting_stock.items():
        if count < 0:
            raise ValueError(f"Starting stock for {sku} cannot be negative.")
    self._stock = dict(options.starting_stock)
```
~~~

This step's file keeps only the constructor, so the check stands alone. The full class, with `TryReserve`, is the one from the first step. Only the check at the top of the constructor is new.

### Good settings, then bad settings

The program builds a stock table from good settings, which is accepted. Then it builds one from a setting of minus one. The constructor refuses it, and the program catches the error and prints the message. The order service is never built, because the stock table could not be made.

~~~examples readonly
```csharp
var good = new StoreOptions { StartingStock = { ["WIDGET"] = 10 } };
_ = new ConfiguredInventory(Options.Create(good));
Console.WriteLine("Good settings accepted.");

var bad = new StoreOptions { StartingStock = { ["WIDGET"] = -1 } };
try
{
    _ = new ConfiguredInventory(Options.Create(bad));
    Console.WriteLine("Bad settings accepted.");
}
catch (InvalidOperationException error)
{
    Console.WriteLine("Refused: " + error.Message);
}
```
```python
good = StoreOptions(starting_stock={"WIDGET": 10})
ConfiguredInventory(good)
print("Good settings accepted.")

bad = StoreOptions(starting_stock={"WIDGET": -1})
try:
    ConfiguredInventory(bad)
    print("Bad settings accepted.")
except ValueError as error:
    print("Refused: " + str(error))
```
~~~

The `_ =` in C# discards the new object, because the program needs only the check. Run the whole program from the Source tab. The output is:

~~~text
Good settings accepted.
Refused: Starting stock for WIDGET cannot be negative.
~~~

> **Aside: where the check belongs.** The check sits in the part that uses the setting, because that part knows what a valid setting means. The order service does not need to know. The composition root does not need to know either.

> **Common mistake.** Checking the settings in the middle of the first order, after the stock has already been reserved and the customer charged. A check that runs too late can leave the store in a state that is hard to repair. Check when the part is built.

---
