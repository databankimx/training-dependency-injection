# Inside Two Containers

The last two steps ran the same wiring in two containers. This step compares them, and reads the small Python container in pieces to show how it does its job. Nothing runs here.

### Side by side

Each job a container does has an equivalent in both. The left column is the built-in container from Microsoft's package. The right column is the small one from the lesson.

| Job | Built-in (C#) | Small (Python) |
|---|---|---|
| Map a contract to a class | `AddTransient<IPaymentGateway, CardPaymentGateway>()` | `add_transient(PaymentGateway, CardPaymentGateway)` |
| Keep one copy for the program | `AddSingleton<IInventory, StockTableInventory>()` | `add_singleton(Inventory, StockTableInventory)` |
| Ask for a service | `provider.GetRequiredService<OrderService>()` | `container.resolve(OrderService)` |
| Find the constructor's parts | Reflection on the constructor | `inspect.signature` and type hints |
| Count the registrations | `services.Count` | `count()` |

The built-in container does more than the small one. It also handles scopes, disposes of objects that need cleaning up, and checks the wiring for mistakes. Those are useful in a large program. None of them change the core job, which is the same in both: keep the promises made at registration, and build what is asked for.

### Asking for a service

The `resolve` method looks up the registration. If the lifetime is singleton, it builds the object the first time and keeps it. Otherwise it builds a new one. The building itself is handed to `_build`.

~~~examples readonly
Python only. The C# container does this work inside its own library.
```python
def resolve(self, contract):
    implementation, lifetime = self._registrations[contract]
    if lifetime == "singleton":
        if contract not in self._singletons:
            self._singletons[contract] = self._build(implementation)
        return self._singletons[contract]
    return self._build(implementation)
```
~~~

The singleton check is the same idea as the lifetimes in the earlier chapter. The container keeps the object in a dictionary keyed by the contract, so a second request for the same contract gets the same object.

### Building from the constructor

The `_build` method is where the container finds the parts an object needs. It asks Python for the constructor's parameters, reads the type hint on each one, and resolves each hint through the same method. A parameter that is typed as `PaymentGateway` is resolved through the registration for `PaymentGateway`, and the result is passed in by name.

~~~examples readonly
Python only. The C# container reads the constructor with reflection, as described above.
```python
def _build(self, implementation):
    parameters = inspect.signature(implementation).parameters
    if not parameters:
        return implementation()
    hints = get_type_hints(implementation.__init__)
    arguments = {name: self.resolve(hints[name]) for name in parameters}
    return implementation(**arguments)
```
~~~

This is how the container builds the whole graph. `OrderService` needs five parts. Each of those parts is resolved in the same way, and any that need parts of their own are resolved too. The method calls itself through `resolve`, so the depth of the graph does not matter.

The C# container does the same thing, and it reads the constructor with reflection. The name of the parameter does not matter in either language. The type is what the container uses to find the right registration.

> **Aside: the hand-written container is for understanding, not for production.** It has no checks for missing registrations, and it does not handle a class that depends on itself. Use the built-in container in C#, and treat the small one as a way to see what the built-in one is doing.

> **Common mistake.** Thinking the container decides how the application is wired. The container only does what the registrations say. The registrations are still the composition root, written in a different form.

---
