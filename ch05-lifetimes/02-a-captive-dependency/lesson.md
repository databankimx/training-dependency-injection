# A Captive Dependency

A captive dependency happens when an object with a long life holds an object with a short life. The short-lived object is trapped. It was meant to serve one unit of work, but it stays alive for as long as its holder does, and every later unit of work gets it too.

This step shows the trap with numbers, then shows the fix. The whole program is in the Source tab, in C# and in Python, and you can run it there. The lesson breaks the code into pieces.

### The scope and the ticket

These are the same as in the last step. A scope is one unit of work, and it makes one ticket. The ticket takes the next number from a shared counter.

~~~examples readonly
```csharp
internal sealed class Scope
{
    public Ticket Ticket { get; } = new Ticket();
}
```
```python
class Scope:
    def __init__(self):
        self.ticket = Ticket()
```
~~~

### The storefront that holds a scope

The storefront is a singleton. It lives for the whole program, so it is made once. It is given one scope when it is made, and it keeps that scope in a field. The field is the trap. Every order placed through this storefront uses the same scope, because the storefront never lets it go.

~~~examples readonly
```csharp
internal sealed class CaptiveStorefront
{
    private readonly Scope _scope;

    public CaptiveStorefront(Scope scope)
    {
        _scope = scope;
    }

    public void Buy(string order)
    {
        Console.WriteLine($"{order} is on ticket {_scope.Ticket.Number}.");
    }
}
```
```python
class CaptiveStorefront:
    def __init__(self, scope):
        self._scope = scope

    def buy(self, order):
        print(f"{order} is on ticket {self._scope.ticket.number}.")
```
~~~

Using the captive storefront looks harmless. The program makes one scope and places two orders.

~~~examples readonly
```csharp
Console.WriteLine("Captive storefront:");
var captive = new CaptiveStorefront(new Scope());
captive.Buy("first order");
captive.Buy("second order");
```
```python
print("Captive storefront:")
captive = CaptiveStorefront(Scope())
captive.buy("first order")
captive.buy("second order")
```
~~~

### The fix: pass the scope in with each order

The fixed storefront holds nothing short-lived. Each order arrives with the scope it belongs to, so the storefront uses that scope for the order and then lets go of it. The storefront is still a singleton, and it is safe to keep for the whole program.

~~~examples readonly
```csharp
internal sealed class Storefront
{
    public void Buy(Scope scope, string order)
    {
        Console.WriteLine($"{order} is on ticket {scope.Ticket.Number}.");
    }
}
```
```python
class Storefront:
    def buy(self, scope, order):
        print(f"{order} is on ticket {scope.ticket.number}.")
```
~~~

The program gives each order its own scope:

~~~examples readonly
```csharp
Console.WriteLine("Storefront with a scope per order:");
var store = new Storefront();
store.Buy(new Scope(), "first order");
store.Buy(new Scope(), "second order");
```
```python
print("Storefront with a scope per order:")
store = Storefront()
store.buy(Scope(), "first order")
store.buy(Scope(), "second order")
```
~~~

Run the whole program from the Source tab, and the two storefronts print different results:

~~~text
Captive storefront:
first order is on ticket 1.
second order is on ticket 1.
Storefront with a scope per order:
first order is on ticket 2.
second order is on ticket 3.
~~~

The captive storefront gives both orders ticket 1, because it kept the first scope and used it for everything. The fixed storefront gives each order its own ticket, because each order brought its own scope.

## Why the trap matters

In this example, a shared ticket is harmless. In a real application the short-lived object is often a database connection, a unit of work, or a request-specific cache. Those objects are meant to be closed or cleared at the end of their scope. A captive one is used after its scope has ended, so it may fail, or it may quietly carry one customer's data into another customer's order.

> **Aside: the holder decides how long the captive lives.** The singleton did nothing wrong by existing. The trouble started when it kept an object whose life was shorter than its own.

> **Common mistake.** Making a dependency a singleton to make it "shared", when it actually belongs to one unit of work. Check what a class holds, and whether that object lives as long as the class does.

---
