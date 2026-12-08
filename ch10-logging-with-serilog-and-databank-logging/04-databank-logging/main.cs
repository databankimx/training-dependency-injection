// WARNING: This code can only be run if you have access to the DataBank NuGet feed.
//
// Databank.Logging needs a serilog.json file to set up the console sink. The runner does not copy
// serilog.json into the folder it runs from, so this program writes the same settings itself, beside
// the program, and then points Databank.Logging at that file. In a real project, keep serilog.json in
// the project and copy it to the output folder instead.

#:package Databank.Logging@2.0.1

using System;
using System.IO;
using Databank.Extensions;

var settingsPath = Path.Combine(AppContext.BaseDirectory, "serilog.json");
File.WriteAllText(settingsPath, """
{
  "Serilog": {
    "MinimumLevel": { "Default": "Verbose" },
    "WriteTo": [
      {
        "Name": "Console",
        "Args": {
          "restrictedToMinimumLevel": "Debug",
          "outputTemplate": "{Level:u3} {Message:lj}{NewLine}{Exception}"
        }
      }
    ]
  }
}
""");
Logging.Initialize(settingsPath);

"Program started".Info();
"Loading the default settings".Debug();

// Each extension method writes at one level, and the template fills in its arguments in order.
var attempt = 2;
"Retry attempt {N}".Warn(attempt);

try
{
    // Stands in for a call to a mail server that does not answer.
    throw new InvalidOperationException("The mail server did not answer.");
}
catch (Exception error)
{
    // HandleException logs the exception and each inner exception, then returns.
    error.HandleException();
}

"Program finished".Info();
