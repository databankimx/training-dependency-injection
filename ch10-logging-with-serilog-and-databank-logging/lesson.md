# 10. Logging With Serilog and DataBank Logging

A logger is a part like any other. The order service needs to say what happened, and the way it says so should be a choice made in one place, not a call to a global object buried in the code. This chapter treats the logger the same way the earlier chapters treated the payment gateway or the clock: it is built in the composition root, passed through constructors, and can be replaced.

In C# the logger is Serilog, used directly. The lessons call Serilog's own logger type, `Serilog.ILogger`, in the constructors. In Python the equivalent is the standard `logging` module, which has the same ideas under other names. The last runnable step covers Databank.Logging, the DataBank wrapper around Serilog, and it is C# only.

The logging ideas are the same in both languages. A message has a level, such as Information or Warning. A message has a template with named values, such as the amount and the customer's address. And the configuration decides which levels are written, and where.

This chapter has four runnable steps and a summary. The first three steps run in both languages. The fourth step, DataBank Logging, runs in C# only. Each runnable step has its whole program in the Source tab, and the lesson breaks the code into pieces.

**Running the C# steps in Visual Studio or VS Code.** Each C# step has its own project file, named after the step, such as `ch10-01-a-logger-you-pass-in.csproj`. In Visual Studio, open `training-dependency-injection.sln`, and set the step's project as the startup project. In VS Code, open the repository folder, and choose Run project associated with this file on the step's `main.cs`. The first lines of each C# file point at the `OrderApp` library and the Serilog packages, so the file also runs on its own. The first build downloads the packages from NuGet, so it needs an internet connection once.

**Libraries.** The C# examples use Serilog 4.4.0 and Serilog.Sinks.Console 6.1.1. Serilog is licensed under Apache 2.0. The Python examples use the standard `logging` module, so they need no package.

---
