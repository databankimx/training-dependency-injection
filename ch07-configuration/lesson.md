# 7. Configuration

The parts you have built so far carry their settings inside them. The stock table starts with ten widgets. The repository saves to a file called `orders.txt`. Each number or name is written into a class, so changing it means editing that class. A part that is right for one store is wrong for the next one.

A setting is a value that changes from one store, machine, or test to the next. The part that uses a setting should receive it the same way it receives its other parts: through its constructor, with the value supplied by the composition root. The part never reads the setting from somewhere on its own. That keeps the part simple, and it lets a test give the part any value it likes.

This chapter does that in both languages. In C# you use the options pattern: a settings class, wrapped in `IOptions<T>`, and registered with the container. In Python you use an options class, a frozen dataclass, and the small container from the last chapter. The two do the same job.

This chapter has three steps and a summary. The first two run code, and the whole program for each is in the Source tab, in C# and in Python. The lesson breaks that code into pieces. The third step checks settings as they arrive, so a mistake shows up at once.

The order application in `samples` is not changed here. The stock table in the library still starts with ten widgets. This chapter adds a new part, `ConfiguredInventory`, that takes its starting stock from settings, and the steps use that part.

**Running the C# steps in Visual Studio or VS Code.** Each C# step has its own project file, `main.csproj`, in its step folder. In Visual Studio, open `training-dependency-injection.sln` and set the step's project as the startup project. In VS Code, open the repository folder, and choose Run project associated with this file on the step's `main.cs`. The first lines of each C# file point at the `OrderApp` library, so the file also runs on its own. The output is the same as in the Source tab. The first build downloads the packages from NuGet, so it needs an internet connection once.

**Libraries.** The C# examples use `Microsoft.Extensions.Options` and, in the second step, `Microsoft.Extensions.DependencyInjection`. Both are version 10.0.0 and MIT licensed. The runner adds them for these steps. The Python examples need no package, because the options class and the container are part of each step's own code.

---
