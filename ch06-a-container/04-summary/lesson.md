# Summary: A Container

You now know what a container does for you, how it builds a service, and why the built-in and small containers do the same job.

## What you learned

* A container keeps a list of registrations, each one a contract, a class, and a lifetime.
* Asking the container for a service builds the whole graph of parts behind it, using the constructor's parameter types.
* A singleton registration makes one object and shares it, so the stock table can remember a reservation.
* The built-in C# container and the small Python container do the same job, with different amounts of checking.
* The registrations are still the composition root. A container moves the `new` calls into one list, and does not remove the decisions.

## The picture so far

The diagram shows the container building the order service. The registrations are the only place that names the classes. When the program asks for an order service, the container builds each part it needs from its own registration, and it keeps the singletons so they are shared.

```mermaid
flowchart TD
    Regs["Registrations: contract, class, lifetime"] --> Container["Container"]
    Container -->|"resolve OrderService"| Build["Build OrderService"]
    Build -->|"needs PaymentGateway"| Card["CardPaymentGateway, transient"]
    Build -->|"needs Inventory"| Stock["StockTableInventory, singleton"]
    Build -->|"needs OrderRepository"| Files["FileOrderRepository, singleton"]
    Build -->|"needs Notifier"| Notes["ConsoleNotifier, transient"]
    Build -->|"needs Clock"| Clock["SystemClock, singleton"]
```

The earlier diagrams still hold. Under the container, the order service is the same class, and its parts still arrive through its constructor.

## Quizzes

Three questions. Pick an answer, and read the explanation whichever way it goes.

```quiz
What does the container do when you ask it for an OrderService?
◉ It reads the constructor's parameters, and builds each part from its registration.
→ Right. The container fills each parameter with the service registered for its type.
○ It finds the OrderService class in the samples folder and runs it.
→ Containers do not search folders. They use the registrations.
○ It creates an empty OrderService and fills its fields with defaults.
→ It fills the parameters with registered services, not with defaults.
```

```quiz
Why is the inventory registered as a singleton?
○ Because singletons are always faster to build.
→ Speed is not always the reason. The choice is about what the inventory must remember.
○ So the container can find the inventory by its class name.
→ The container finds it by the registration, not by the name.
◉ So that every order sees the same stock, and a reservation by one order is seen by the next.
→ Right. A singleton is shared, so the stock table keeps the reservation between orders.
```

```quiz
What is the main difference between the built-in container and the small Python one?
○ The built-in one cannot build an OrderService.
→ Both build it. The built-in one is the one you would use in a real C# program.
◉ The built-in one does the same job, with more options such as scopes, disposal, and checks.
→ Right. The job is the same. The built-in container adds features for large programs.
○ The small one needs a framework to run.
→ It needs no framework. It is ordinary code in the step.
```

---
