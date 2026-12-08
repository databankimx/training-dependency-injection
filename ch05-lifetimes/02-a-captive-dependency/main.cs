#:project ../../samples/csharp/OrderApp/OrderApp.csproj

using System;

// A storefront that lives for the whole program. It is given one scope when it is made, and keeps it.
Console.WriteLine("Captive storefront:");
var captive = new CaptiveStorefront(new Scope());
captive.Buy("first order");
captive.Buy("second order");

// A storefront that keeps no scope. Each order brings the scope it belongs to.
Console.WriteLine("Storefront with a scope per order:");
var store = new Storefront();
store.Buy(new Scope(), "first order");
store.Buy(new Scope(), "second order");

// A ticket takes the next number from a counter that the whole program shares.
internal sealed class Ticket
{
    private static int _last;

    public Ticket()
    {
        _last++;
        Number = _last;
    }

    public int Number { get; }
}

// A scope is one unit of work, such as one order. It gets one ticket when it is made.
internal sealed class Scope
{
    public Ticket Ticket { get; } = new Ticket();
}

// A singleton that holds a scoped object. The scope is captive: it lives as long as the storefront.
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

// A singleton that holds nothing short-lived. Each call receives the scope for its own order.
internal sealed class Storefront
{
    public void Buy(Scope scope, string order)
    {
        Console.WriteLine($"{order} is on ticket {scope.Ticket.Number}.");
    }
}
