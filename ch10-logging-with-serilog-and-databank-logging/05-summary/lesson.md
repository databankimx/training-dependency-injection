# Summary: Logging With Serilog and DataBank Logging

You now know how a logger becomes a part, passed through a constructor, how levels and templates decide what is written, and how a failure can be logged without losing the order. You also know how the DataBank packages wrap Serilog, and where their static calls belong.

## What you learned

* A logger is a part. The composition root configures it once, and passes it to the parts that log.
* A decorator logs around a part that has the same contract, so the order service needs no change.
* The minimum level decides which messages are written. A change to the level changes the output, not the code.
* A template with named values keeps each value as data, so a log tool can read it.
* A caught failure should be logged, and the decision to carry on should be visible in the log.
* `Databank.Logging` configures Serilog from a settings file, and its static calls belong at the edges of a program.

## The picture so far

The diagram shows the logger built in the composition root and passed to two decorators. Each decorator wraps a real part, and writes its own messages. The order service receives the decorated parts through the same constructor as before.

```mermaid
flowchart TD
    Root["Composition root: configures Serilog once"] --> Log["Serilog logger"]
    Log --> Gateway["LoggingPaymentGateway"]
    Gateway --> Card["CardPaymentGateway"]
    Log --> Notifier["LoggingNotifier"]
    Notifier --> Broken["BrokenNotifier"]
    Root --> Orders["OrderService"]
    Gateway --> Orders
    Notifier --> Orders
    Settings["serilog.json, for DataBank.Logging"] -.->|"configures"| Log
```

The earlier diagrams still hold. The order service and its parts keep their shape, and logging is added around them as decorators, with the logger chosen in one place. The dotted line marks the DataBank route, where a settings file configures the same logger.

## Quizzes

Three questions. Pick an answer, and read the explanation whichever way it goes.

```quiz
Why does a decorator, not the order service, log each charge?
◉ Because the order service keeps its contract, and the logging is added around a part in the composition root.
→ Right. The order service does not change, and it does not know the logging exists.
○ Because the order service cannot write to a log at all.
→ It could, if it were given a logger. The decorator is a choice about where logging lives.
○ Because a decorator is faster than a logger in the order service.
→ Speed is not the reason. The reason is where the logging is added.
```

```quiz
What does the minimum level do?
○ It changes the message text that each call writes.
→ No. The text is the template. The minimum level only decides which levels are written.
○ It decides which parts of the program the logger can see.
→ No. The logger reaches every part that is given it.
◉ It drops messages below the level, so a change to it changes the output without a change to the code.
→ Right. Debug messages are dropped when the minimum is Information.
```

```quiz
Why does the DataBank lesson say that static logging calls belong at the edges of a program?
○ Because the static calls are too slow to use inside a class.
→ Speed is not the reason. The calls are short and fast.
◉ Because a class that calls a static logger depends on a global it does not name, and a test cannot give it another logger.
→ Right. The same reason the service locator is avoided in chapter 9.
○ Because the DataBank package forbids the calls inside a class.
→ The package does not forbid them. The problem is the hidden dependency they create.
```

---
