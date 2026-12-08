# Three Lifetimes

A lifetime answers two questions: how long does an object live, and who shares it? There are three answers you will meet most often, and this step shows each one by hand.

Every object here is a ticket. A ticket takes the next number from a counter that the whole program shares. So when you see the same number twice, you are looking at the same object. A new number means a new object. Read the numbers, and you can see the lifetime without reading anything else.

The whole program is in the Source tab, in C# and in Python, and you can run it there. The lesson breaks the code into pieces.

### The ticket

The ticket takes the next number from the shared counter when it is made. The counter is the only thing every ticket has in common, so it is the only way to tell two tickets apart.

~~~examples readonly
```csharp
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
```
```python
import itertools

_numbers = itertools.count(1)

class Ticket:
    def __init__(self):
        self.number = next(_numbers)
```
~~~

### The scope

A scope is one unit of work, such as one order. When a scope is made, it makes one ticket, and every use of that scope sees the same ticket. A new scope makes a new ticket.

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

### Transient: a new one every time

A transient object is made each time someone asks for it. The example asks three times, and gets three numbers.

~~~examples readonly
```csharp
Console.WriteLine("Transient: " + new Ticket().Number + " " + new Ticket().Number + " " + new Ticket().Number);
```
```python
print("Transient: " + " ".join(str(Ticket().number) for _ in range(3)))
```
~~~

### Singleton: one for the whole program

A singleton is made once and shared by everyone who asks for it. The example makes one ticket and reads its number three times. The same number comes back each time, because there is only one ticket.

~~~examples readonly
```csharp
var shared = new Ticket();
Console.WriteLine("Singleton: " + shared.Number + " " + shared.Number + " " + shared.Number);
```
```python
shared = Ticket()
print("Singleton: " + " ".join(str(shared.number) for _ in range(3)))
```
~~~

### Scoped: one for each unit of work

A scoped object is shared inside one scope, and a new scope gets a new one. The example makes two scopes. Each one reads its ticket twice, and the two scopes show different numbers.

~~~examples readonly
```csharp
var first = new Scope();
Console.WriteLine("Scoped, first scope: " + first.Ticket.Number + " " + first.Ticket.Number);
var second = new Scope();
Console.WriteLine("Scoped, second scope: " + second.Ticket.Number + " " + second.Ticket.Number);
```
```python
first = Scope()
print("Scoped, first scope: " + " ".join(str(first.ticket.number) for _ in range(2)))
second = Scope()
print("Scoped, second scope: " + " ".join(str(second.ticket.number) for _ in range(2)))
```
~~~

Run the whole program from the Source tab, and the output shows the three lifetimes side by side:

~~~text
Transient: 1 2 3
Singleton: 4 4 4
Scoped, first scope: 5 5
Scoped, second scope: 6 6
~~~

Read it like this. The transient numbers all differ, so each ask made a new ticket. The singleton numbers match, so one ticket was shared. The scoped numbers match inside each scope, and differ between the two scopes.

> **Aside: the lifetime is about how many objects exist, not how often they are used.** A scoped object can be used a hundred times in one order and still be one object. A transient object used once in each of a hundred places is a hundred objects.

> **Common mistake.** Thinking a singleton is the same as a scoped object because both are shared. A singleton is shared by the whole program. A scoped object is shared only inside its own scope.

---
