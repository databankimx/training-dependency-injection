# Cheat Sheet: Both Containers

Each table gives the operation, the code, and a note. The C# column uses `Microsoft.Extensions.DependencyInjection` 10.0.0, and the Python column uses the `MiniContainer` from chapter 7. The names are the ones the samples use, so a line here matches a line in the code you ran.

### Lifetimes

| Lifetime | C# | Python `MiniContainer` | Meaning |
| --- | --- | --- | --- |
| Transient | `AddTransient` | `add_transient` | A new object each time it is asked for. |
| Scoped | `AddScoped` | not provided | One object per scope. The Python container has no scopes. |
| Singleton | `AddSingleton` | `add_singleton` | One object for the life of the container or provider. |
| Existing instance | `AddSingleton<TContract>(instance)` | `add_instance` | Registers a value that already exists. It behaves as a singleton. |

### Registering

| Operation | C# | Python `MiniContainer` | Note |
| --- | --- | --- | --- |
| Create the registry | `var services = new ServiceCollection();` | `container = MiniContainer()` | One per composition root. |
| Map an abstraction to a class | `services.AddTransient<IContract, Impl>();` | `container.add_transient(Contract, Impl)` | The first name is the contract, the second is the class. |
| Register a class as itself | `services.AddTransient<OrderService>();` | `container.add_transient(OrderService)` | When there is no contract, the class is its own contract. |
| Register only if missing | `services.TryAddSingleton<IContract, Impl>();` | not provided | Found in `Microsoft.Extensions.DependencyInjection.Extensions`. |
| Bind a settings class | `services.Configure<StoreOptions>(o => ...);` | `container.add_instance(StoreOptions, value)` | C# adds a configuration step to the registry. Python registers a finished value. |

### Resolving

| Operation | C# | Python `MiniContainer` | Note |
| --- | --- | --- | --- |
| Build the provider | `var provider = services.BuildServiceProvider();` | not needed | The Python container resolves directly. |
| Get a required service | `provider.GetRequiredService<OrderService>()` | `container.resolve(OrderService)` | Throws when the service is not registered. |
| Get an optional service | `provider.GetService<OrderService>()` | not provided | Returns null in C#. Python raises `KeyError` for an unregistered contract. |
| Open a scope | `using var scope = provider.CreateScope();` | not provided | Resolve scoped services from `scope.ServiceProvider`. |
| Read the options value | `IOptions<StoreOptions>` and `.Value` | the `StoreOptions` parameter itself | Chapter 7 compared the two forms. |
| Wrap a value as options | `Options.Create(value)` | not needed | Gives a plain value to a class that asks for `IOptions<T>`. |

### Checking the registrations

| Operation | C# | Python `MiniContainer` | Note |
| --- | --- | --- | --- |
| Catch missing registrations at startup | `new ServiceProviderOptions { ValidateOnBuild = true }` as the argument to `BuildServiceProvider` | not provided | The C# check runs when the provider is built. |
| Catch scoped services used from the root | `new ServiceProviderOptions { ValidateScopes = true }` | not provided | This catches the captive dependency from chapter 5. |
| Catch a circular graph | throws `InvalidOperationException` | recurses until `RecursionError` | Chapter 9 showed both results. |

### What the Python container does not do

The `MiniContainer` is small on purpose, so you can read all of it. It has no scopes, no disposal, no validation at build, and no check for circular graphs. It also needs every constructor parameter to have a type annotation, since it reads those annotations to choose what to build. For a real project, use a container from the standard ecosystem, or keep this one for teaching.

> **Aside: when the table says not provided.** The entry means the sample container does not do it, not that the idea is wrong. The C# column shows what the framework adds.

> **Common mistake.** Copying the C# registration pattern into Python and expecting scopes to work. The Python container has transient and singleton registrations and no scopes. A line such as `container.add_scoped(...)` fails with an `AttributeError` when it runs, because the method does not exist.

---
