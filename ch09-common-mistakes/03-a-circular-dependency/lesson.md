# A Circular Dependency

A circular dependency happens when class A needs class B before it can be built, and class B needs class A before it can be built. Neither can be made first, because each waits for the other. The mistake usually grows slowly. Two classes start talking to each other, one constructor gains a parameter, and the loop closes without anyone noticing.

A container makes the mistake visible. It tries to build A, sees that building A needs B, sees that building B needs A, and refuses. The built-in C# container reports the cycle. The small Python container from chapter 6 has no such check, so it keeps asking for the same class until Python stops it.

This step builds the two classes and asks each container for one of them.

### The two classes

`Pricing` needs `Discounts`, and `Discounts` needs `Pricing`. Each constructor takes the other class.

~~~examples readonly
```csharp
public sealed class Pricing
{
    private readonly Discounts _discounts;

    public Pricing(Discounts discounts) => _discounts = discounts;

    public long PriceCents(long baseCents) => baseCents - _discounts.DiscountCents(baseCents);
}

public sealed class Discounts
{
    private readonly Pricing _pricing;

    public Discounts(Pricing pricing) => _pricing = pricing;

    public long DiscountCents(long baseCents) => baseCents / 10;
}
```
```python
class Pricing:
    def __init__(self, discounts: "Discounts") -> None:
        self._discounts = discounts

    def price_cents(self, base_cents: int) -> int:
        return base_cents - self._discounts.discount_cents(base_cents)


class Discounts:
    def __init__(self, pricing: "Pricing") -> None:
        self._pricing = pricing

    def discount_cents(self, base_cents: int) -> int:
        return base_cents // 10
```
~~~

The quotation marks around `"Discounts"` in the Python version are needed, because `Discounts` is defined after `Pricing`. The string is a name the type hints can look up later.

### Asking the built-in container

The C# program registers both classes and asks for `Pricing`. The container starts building it, finds `Discounts`, finds `Pricing` again, and refuses before any object is made.

~~~examples readonly
The Python program does the same job with the small container, and it is in the Source tab.
```csharp
var services = new ServiceCollection();
services.AddTransient<Pricing>();
services.AddTransient<Discounts>();

try
{
    services.BuildServiceProvider().GetRequiredService<Pricing>();
    Console.WriteLine("Built pricing.");
}
catch (InvalidOperationException)
{
    Console.WriteLine("Refused: the container found a circular dependency.");
}
```
~~~

The `try` is there because the container throws when it refuses. The program catches the error and prints a plain message. Without the `try`, the error would stop the program, and the message would be the container's own.

### Asking the small container

The Python program does the same with the small container. The container has no check for cycles, so each `resolve` calls the next one, and the calls never end. Python stops the calls with a `RecursionError`, which the program catches.

~~~examples readonly
The C# program does the same job with the built-in container, and it is in the Source tab.
```python
container = MiniContainer()
container.add_transient(Pricing)
container.add_transient(Discounts)

try:
    container.resolve(Pricing)
    print("Built pricing.")
except RecursionError:
    print("Refused: the small container kept asking for the same class until Python stopped it.")
```
~~~

Run the whole program from the Source tab. Each language reports the cycle in its own way:

~~~text
Refused: the container found a circular dependency.
Refused: the small container kept asking for the same class until Python stopped it.
~~~

> **Aside: breaking the loop.** The usual fix is to remove one arrow. `Discounts` needs only a rate to do its arithmetic, so it can take the rate as a plain number, and not `Pricing`. Once the arrow is gone, one class can be built first, and the other follows.

> **Common mistake.** Silencing the error by making one of the classes take a `Lazy` or a factory for the other, without asking why the loop exists. The loop is usually a sign that two classes share a responsibility. Find the responsibility, and move it.

---
