# DataBank Logging

Most DataBank .NET projects do not call Serilog directly. They use an internal package, `Databank.Logging`, which wraps Serilog, reads its settings from a `serilog.json` file, and adds short extension methods on strings. This step runs a small program that uses it, so you can see how the ideas from this chapter look in a house package.

The package is version 2.0.1. It targets .NET 8 and .NET Framework 4.8, and it works in a .NET 10 project through the .NET 8 assets.

> **Note on the package.** `Databank.Logging` is published to the DataBank NuGet feed. This code can only be run if you have access to that feed.

### The settings file

`serilog.json` sets the minimum level and the sinks: a console sink that writes to the screen, a debug log that records everything, and an error log that records only errors. Without a settings file, the console sink is not set up and nothing is written to the console. In a project, the file sits in the project and is copied to the output folder, which the `main.csproj` does with `CopyToOutputDirectory` set to `Always`.

The runner does not copy that file into the folder it runs from. So `main.cs` writes the same console settings beside the program at run time, then calls `Logging.Initialize` with that path. The code shows how the file is used, and the same file works in a real project.

If the file is missing, the package writes to a rolling log file in a `logs` folder next to the program, so the messages are not lost. A project should still include its own `serilog.json`.

### The program

The program writes at three levels, logs a retry warning, and then logs an exception.

* `"Program started".Info();` writes at Information.
* `"Loading the default settings".Debug();` writes at Debug. The debug sink in `serilog.json` records it.
* `"Retry attempt {N}".Warn(attempt);` writes at Warning. The template fills `{N}` from the arguments, in order, just as Serilog templates do.
* `error.HandleException();` logs the exception, then each of its inner exceptions, each on its own line. A `DatabankException` is logged with its category and error type. Any other exception is logged at Error.

The `#:package` line at the top of `main.cs` lets Visual Studio Code and `dotnet run` restore the package for a file-based program. The project file, `ch10-04-databank-logging.csproj`, does the same for Visual Studio.

### Run it

Press **Run** in the runner. The output shows the messages in the console, and the same messages go to the rolling log files in the `logs` folder. The program writes its own settings file before it logs, so the console output should appear in the runner.

> **Aside: running this step from Visual Studio.** This step's project is not in the tutorial's solution file, so you add it once before you run it.
>
> * Open `training-dependency-injection.sln` in Visual Studio.
> * In Solution Explorer, right-click the solution, and choose **Add**, then **Existing Project**.
> * Browse to `ch10-logging-with-serilog-and-databank-logging\04-databank-logging\ch10-04-databank-logging.csproj` and select it.
> * Right-click the new project, choose **Set as Startup Project**, and press **F5** or **Ctrl+F5**.
>
> The output appears in the Visual Studio console window. The project needs the DataBank NuGet feed to restore, as in the note above.

### Where it fits with dependency injection

The extension methods are static. A class that writes `"Order placed".Info()` depends on a global, which is the hidden dependency the service locator had in chapter 9. A test cannot give such a class a different logger, and the constructor does not show that the class logs.

The usual pattern is to use the extension methods at the edges of the program: the entry point and the top-level exception handler. Inside the parts, pass a logger through the constructor, as the earlier steps in this chapter do. The lesson stops there, because the package's own API for handing its configured logger to other code is outside the scope of this chapter.

> **Common mistake.** Adding the extension methods throughout the parts because they are short and convenient. Each call then hides a dependency that the constructor does not show. Keep the calls at the edges, and pass a logger to everything in between.

---
