# The Order Application

The application has one job that matters: placing an order. When a customer orders something, the application has to do five things in order. It checks that the stock is available and reserves it. It charges the customer's card. It saves the order. It sends a confirmation message. And it does all of that with a clock running, so that each order records the moment it was placed.

The class that does this work is `OrderService`. It has one public method, `PlaceOrder`, and everything else in the tutorial is built around it.

## What the class depends on

`OrderService` needs five things from the outside world to do its job. Each one is a dependency, and each one is described by a short list of what it can do.

* A payment gateway, which charges a card. The real one calls a payment service over the internet. A test one records the charges and never touches a card.
* An inventory service, which reserves stock. The real one reads a stock table. A test one returns whatever stock level the test asks for.
* An order repository, which saves orders. The real one writes to a file. A test one keeps the orders in memory.
* A notifier, which sends the confirmation. The real one writes to the console. A test one records the messages it was asked to send.
* A clock, which tells the time. The real one reads the system clock. A test one returns a time the test chooses.

## Describing a dependency without building it

In C# each dependency is described by an interface, and in Python it is described by a protocol. If you have not met either before, here is the idea in plain terms. An interface, or a protocol, is a list of the things something can do, with no detail about how it does them. A payment gateway interface says the gateway can charge a card and return a result. It does not say whether that happens over the internet or in a test.

That gap is the whole point. `OrderService` can rely on the list of things a gateway can do, and it does not need to know which gateway it has. Later chapters show what that buys you.

## What the flow looks like

The diagram shows the five steps in the order `PlaceOrder` runs them, and which dependency each step uses.

```mermaid
flowchart TD
    A["PlaceOrder receives an order"] --> B["Inventory: reserve the stock"]
    B --> C["Payment gateway: charge the card"]
    C --> D["Order repository: save the order"]
    D --> E["Notifier: send the confirmation"]
    F["Clock: stamp the order with the time"] --> D
```

Notice that the clock is not part of the main line. It feeds the order its timestamp, and the repository saves that timestamp with the order.

## The application is deliberately small

The business rules are simple on purpose. An order has a customer, a list of items, and a total. The application does not handle refunds, shipping, or discounts. Those would be interesting, but they would hide the design you are here to learn, and they would give you a lot to read before the design made any sense.

> **Aside: why five dependencies, not two.** Five is a number that makes the problem visible. With two dependencies, a class that creates them itself is annoying. With five, it is hard to change anything without reading the whole class.

> **Common mistake.** Assuming the interfaces and protocols exist only for testing. They are useful for testing, but they are also the way you keep the rest of the application from depending on one particular payment service, one particular database, or one particular clock.

---
