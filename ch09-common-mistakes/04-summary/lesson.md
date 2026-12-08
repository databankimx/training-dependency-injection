# Summary: Common Mistakes

You now know three ways dependency injection goes wrong while the code still runs, and how each one shows up.

## What you learned

* A service locator is a shared place for registrations. A class that asks it for its needs hides them, and the need appears only when the code runs.
* A constructor shows the need to the reader, the compiler, and the composition root, so a missing part is found where the class is built.
* A circular dependency is a loop of constructors, where each class waits for the other. No object in the loop can be made first.
* The built-in C# container reports a cycle. The small Python container has no check, so it fails by running out of calls.
* Breaking a loop means removing one arrow. Usually one class needs a plain value, not the other class.

## A checklist from the whole tutorial

Use these questions when you review a design:

* Does any class call `new` on a part it uses? Chapter 4 moves that to the composition root.
* Does any class ask a locator or a global for a service? This chapter moves that to the constructor.
* Does a singleton hold a part that should be short-lived? Chapter 5 shows the captive dependency.
* Does any constructor lead back to the class that is building it? That is a circular dependency, and the container will refuse it.

## The picture so far

The diagram shows the two routes a class can take to its parts. The constructor route is the one this tutorial uses. The locator route is the one to avoid. The loop at the bottom is the cycle that the container refuses.

```mermaid
flowchart TD
    Root["Composition root: builds the parts"] -->|"passes through the constructor"| Page["CheckoutPage: needs OrderService"]
    Page --> Orders["OrderService"]
    Root -.->|"registers, but the class reaches in"| Locator["Locator: a shared place"]
    Locator -.->|"asked at buy time"| Hidden["LocatorCheckoutPage: need hidden in Buy"]
    Pricing["Pricing"] -->|"needs"| Discounts["Discounts"]
    Discounts -->|"needs"| Pricing
```

The earlier diagrams still hold. The constructor route is the only one that keeps every need visible. The loop between `Pricing` and `Discounts` is the one shape that no container can build.

## Quizzes

Three questions. Pick an answer, and read the explanation whichever way it goes.

```quiz
What is the main problem with a service locator?
○ It is too slow to use in a real program.
→ Speed is not the problem. The locator works, and it runs quickly.
○ It can hold only one service at a time.
→ It holds many services. The problem is what it hides.
◉ It hides what a class needs, so a missing service appears only when the code runs.
→ Right. The constructor says nothing, so the need is found late.
```

```quiz
Why does the constructor version of the checkout page fail earlier than the locator version?
◉ Because the page cannot be built without an order service, so a missing service shows up where the page is built.
→ Right. The composition root sees the need when it creates the page.
○ Because the constructor version runs the purchase when the page is built.
→ No. Building the page only stores the order service. The purchase happens in Buy.
○ Because constructors are checked by the library, and locators are not.
→ No. Neither is checked by the library. The difference is the parameter.
```

```quiz
What is the right way to deal with a circular dependency?
○ Catch the error from the container, and carry on.
→ Catching the error hides the loop. The classes still cannot be built.
◉ Find the shared responsibility, and remove one of the arrows in the loop.
→ Right. Usually one class needs a plain value, not the other class.
○ Make both classes singletons, so they are built only once.
→ Lifetimes do not remove a loop. Both still wait for each other.
```

---
