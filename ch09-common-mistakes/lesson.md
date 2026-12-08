# 9. Common Mistakes

The earlier chapters showed the pattern. Each part names what it needs in its constructor, and the composition root builds the parts and passes them along. Most mistakes in dependency injection are ways of breaking that pattern while the code still seems to work. This chapter shows three of them, in both languages, and how to spot each one.

The first mistake is the service locator. It looks like a container, and it runs, but it hides what a class needs. The second step shows the failure that the locator causes, and the fix. The third mistake is the circular dependency, where two classes each need the other. The container refuses to build either one, and the error shows the cycle.

The summary lists the mistakes, including the captive dependency from chapter 5, so you have one place to check a design.

This chapter has three steps and a summary. The first two run code, and the whole program for each is in the Source tab, in C# and in Python. The third step runs code too. The lesson breaks the code into pieces.

**Running the C# steps in Visual Studio or VS Code.** Each C# step has its own project file, `main.csproj`, in its step folder. In Visual Studio, open `training-dependency-injection.sln` and set the step's project as the startup project. In VS Code, open the repository folder, and choose Run project associated with this file on the step's `main.cs`. The first lines of each C# file point at the `OrderApp` library, so the file also runs on its own. The third step needs the container package from NuGet, so its first build needs an internet connection once.

**Libraries.** The third step's C# example uses `Microsoft.Extensions.DependencyInjection`, version 10.0.0, which is MIT licensed. The runner adds it for that step. The Python examples need no package.

---
