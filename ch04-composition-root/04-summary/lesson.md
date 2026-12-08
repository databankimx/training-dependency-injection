# Summary: The Composition Root

You now know where the wiring of an application belongs, and why it should stay there.

## What you learned

* The composition root is the one place that builds the application's services and chooses their parts.
* When the wiring is spread across classes, each class repeats the choices, and a change must be made in every place.
* The root is called once, from the entry point, at the start of the program.
* Every other class receives its parts through its constructor, and never builds them.
* A class that calls the root itself hides its dependencies, and cannot be given a different service.

## The picture so far

The first diagram shows the arrangement the chapter recommends. The entry point is the only code that calls the composition root. It calls the root once for each page, and the root builds an order service each time, with the shared parts chosen in one place. The entry point then hands each service to the page that uses it. Everything past the entry point arrives through a constructor.

```mermaid
flowchart TD
    Entry["Entry point"] -->|"calls once per page"| Root["CompositionRoot.CreateOrderService"]
    Root -->|"builds"| Service1["OrderService for checkout"]
    Root -->|"builds"| Service2["OrderService for admin"]
    Entry -->|"passes service into"| Checkout["CheckoutPage"]
    Entry -->|"passes service into"| Admin["AdminPage"]
    Checkout -->|"PlaceOrder"| Service1
    Admin -->|"PlaceOrder"| Service2
```

The second diagram shows the mistake from the last step. A page that calls the root itself reaches into the wiring, so it decides its own parts again. Its constructor says nothing about the service, and a test cannot hand the page a different one.

```mermaid
flowchart TD
    Page["CheckoutPage"] -->|"calls the root itself"| Root["CompositionRoot"]
    Root -->|"builds"| Service["OrderService"]
    Page -->|"PlaceOrder"| Service
```

## Quizzes

Three questions. Pick an answer, and read the explanation whichever way it goes.

```quiz
Why is the composition root kept in one place?
○ So that the program runs faster.
→ Speed is not the reason. The root is about where decisions are made.
◉ So that the choice of parts lives in one place, and a change to a part touches only that place.
→ Right. The classes that use the parts never need to know which ones were chosen.
○ Because the language requires one root class in every program.
→ Neither language requires that. It is a choice the design makes.
```

```quiz
Where should the composition root be called?
○ In every class that needs a dependency, so that each class gets what it needs.
→ That spreads the wiring out again, which is the problem the root solves.
○ In the tests only, so that the program itself never needs it.
→ The program still has to build its services. The root is called there, at the entry point.
◉ Once, at the start of the program, from the entry point.
→ Right. Everything below the entry point receives its parts from that one call.
```

```quiz
What is wrong with a page that calls CreateOrderService itself?
◉ The page now decides its parts again, so its constructor no longer says what it depends on.
→ Right. A reader of the constructor cannot see the dependency, and a test cannot give the page a different service.
○ Nothing. Calling the root is always fine from any class.
→ Calling it from a class puts the wiring back where it was spread before.
○ The compiler rejects the call.
→ The compiler accepts it. The problem is in the design.
```

---
