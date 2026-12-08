#:project ../../samples/csharp/OrderApp/OrderApp.csproj

using System;

// Transient: a new ticket every time one is asked for.
Console.WriteLine("Transient: " + new Ticket().Number + " " + new Ticket().Number + " " + new Ticket().Number);

// Singleton: one ticket, made once, shared by the whole program.
var shared = new Ticket();
Console.WriteLine("Singleton: " + shared.Number + " " + shared.Number + " " + shared.Number);

// Scoped: one ticket per scope. Each scope shares its ticket, and the next scope gets a new one.
var first = new Scope();
Console.WriteLine("Scoped, first scope: " + first.Ticket.Number + " " + first.Ticket.Number);
var second = new Scope();
Console.WriteLine("Scoped, second scope: " + second.Ticket.Number + " " + second.Ticket.Number);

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
