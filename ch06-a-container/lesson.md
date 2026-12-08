# 6. A Container

Until now, every chapter has built the wiring by hand. The composition root called `new` on each part, and passed it on. That works, and it is clear, but the list of parts grows as the application does. A container is a tool that keeps the list for you. You register each contract with the class that fills it, and the container builds any service you ask for, including every part that service needs.

This chapter shows that idea in both languages. In C# you use the built-in container from Microsoft's dependency injection package. In Python you use a small container written in the lesson itself, so you can see how it works. The two do the same job.

This chapter has three steps and a summary. The first two run code, and the whole program for each is in the Source tab, in C# and in Python. The lesson breaks that code into pieces. The third step compares the two containers and reads the small one in pieces.

**Running the C# steps in Visual Studio or VS Code.** Each C# step has its own project file, `main.csproj`, in its step folder. In Visual Studio, open `training-dependency-injection.sln` and set the step's project as the startup project. In VS Code, open the repository folder, and choose Run project associated with this file on the step's `main.cs`. The first lines of each C# file point at the `OrderApp` library, so the file also runs on its own. The output is the same as in the Source tab. The first build downloads the container package from NuGet, so it needs an internet connection once.

**Libraries.** The C# examples use `Microsoft.Extensions.DependencyInjection`, version 10.0.0, which is MIT licensed. The runner adds it for these steps. The Python examples need no package, because the container is part of the step's own code.

---
