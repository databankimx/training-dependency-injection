# Summary: Configuration

You now know how a setting reaches a part, why the part should receive it through its constructor, and where a wrong setting should be caught.

## What you learned

* A setting is a value that changes from one store, machine, or test to the next, and it does not belong inside the class that uses it.
* An options class holds settings and nothing else. In C# it is wrapped in `IOptions<T>`, and in Python it is a frozen dataclass.
* The part that uses a setting receives its options through its constructor, the same way it receives its other parts.
* The container registers the settings with `Configure` in C#, or with `add_instance` in the small Python container, and passes them along when it builds the part.
* The part checks its settings in its constructor, so a wrong value is refused when the part is built, not on the first order.
* Changing a setting changes the behavior, and the code of the order service stays the same.

## The picture so far

The diagram shows settings reaching the stock table through the registrations. The order service never sees the settings. It receives the stock table, as it always did, and the stock table is the only part that holds the starting values.

```mermaid
flowchart TD
    Settings["StoreOptions: the settings, as values"] --> Reg["Registrations: Configure, or add_instance"]
    Reg --> Container["Container"]
    Container -->|"resolve OrderService"| Build["Build OrderService"]
    Build -->|"needs Inventory"| Inv["ConfiguredInventory"]
    Settings -->|"passed as options"| Inv
    Inv -->|"checks the stock in its constructor"| Check["Negative stock is refused"]
    Build -->|"other parts, unchanged"| Parts["Card gateway, files, console, clock"]
```

The earlier diagrams still hold. The order service and its parts have the same shape as before. The only new piece is the settings, and they reach one part, the stock table, through its constructor.

## Quizzes

Three questions. Pick an answer, and read the explanation whichever way it goes.

```quiz
What is the main job of an options class?
○ It places the orders and charges the customer.
→ No. The order service does that. The options class only holds settings.
○ It saves each order to the file.
→ No. The repository does that. The options class holds values, and nothing more.
◉ It holds the settings as values, so that a part can receive them through its constructor.
→ Right. The options are passed in, so the part never reads a setting on its own.
```

```quiz
Why is a setting checked in the constructor of the part that uses it?
◉ So that a wrong value is refused when the part is built, before any order is placed.
→ Right. A check at construction catches the mistake before the first customer arrives.
○ Because the container cannot build a part with any settings at all.
→ It can. The check is about the values, not about the container.
○ Because checks make the settings faster to read.
→ Checks do not change speed. They catch mistakes early.
```

```quiz
What does the change between the two stores in the second step show?
○ That the order service must be told about every store.
→ No. The order service is the same in both stores, and it never sees the settings.
◉ That a setting can change the result without changing the code of the order service.
→ Right. Only the number passed into the registration differs between the two stores.
○ That singletons cannot hold settings.
→ Singletons can hold settings. The stock table is a singleton, and it holds them.
```

---
