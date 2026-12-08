# Summary: Lifetimes

You now know how long each part should live, who should share it, and what goes wrong when a long-lived object holds a short-lived one.

## What you learned

* A transient object is made each time it is asked for, so every caller gets its own copy.
* A singleton is made once and shared by the whole program.
* A scoped object is made once per unit of work, and shared only inside it.
* A captive dependency is a short-lived object held by a long-lived one. It outlives its work, and it can carry one customer's state into another's.
* The fix is to pass the short-lived object in when it is needed, so the long-lived object never keeps it.

## The picture so far

The diagram shows the three lifetimes and the captive arrow. The singleton lives for the whole run. Each scope lives for one order, and it holds its own ticket. The dotted arrow is the trap: a singleton that keeps the first scope, so the second order reuses it. The fixed design passes each scope in with its order, so nothing short-lived is kept.

```mermaid
flowchart TD
    Program["Program run, the whole time"] -->|"one instance"| Store["Singleton: storefront"]
    Store -.->|"captive: keeps the first scope"| Scope1["Scoped: scope for order 1"]
    Scope1 --> Ticket1["Ticket 1, shared inside the scope"]
    Program -->|"one new scope per order"| Scope2["Scoped: scope for order 2"]
    Scope2 --> Ticket2["Ticket 2, shared inside the scope"]
    Program -->|"new every time asked"| Transient["Transient: a new ticket each call"]
```

## Quizzes

Three questions. Pick an answer, and read the explanation whichever way it goes.

```quiz
What does a singleton mean in the three-lifetime example?
○ A new object every time it is asked for.
→ That is transient. A singleton is made once.
◉ One object, made once, shared by the whole program.
→ Right. Every ask gets the same object, so the same number comes back.
○ One object for each order.
→ That is scoped. A singleton is shared by the whole program, not by one order.
```

```quiz
Why is a singleton that holds a scoped object a problem?
◉ The scoped object lives as long as the singleton, so the next unit of work reuses the first one's state.
→ Right. The short-lived object is trapped, and it outlives the work it was made for.
○ The singleton is too slow to create.
→ Speed is not the issue. The lifetimes are.
○ Scoped objects cannot be stored in a field.
→ They can be stored. The problem is how long they live once they are stored.
```

```quiz
Which lifetime fits a part that holds state for a single order?
○ Singleton, because one copy is always cheaper.
→ Cheaper is not the test. A singleton would keep one order's state for every later order.
○ Transient, because a new copy each time means no state is shared.
→ Transient splits the work of one order across several copies, so the state is not kept together.
◉ Scoped, because one object per scope lasts for one order and is then discarded.
→ Right. The lifetime matches the work, so nothing outlives the order it belongs to.
```

---
