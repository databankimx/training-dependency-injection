# Dependency Injection in C# and Python

## What This Tutorial Covers

This tutorial teaches dependency injection from the first hard-coded dependency to a working container. You will see why a class that creates its own collaborators is hard to change and hard to test, how passing those collaborators in fixes both problems, and how a composition root wires the pieces together. Examples are in C# and Python, using one small order-processing application so you can compare the two languages side by side.

## Who Is This For

* Developers who have written classes that call other classes directly and want to know why that becomes painful as a project grows.
* Developers who already know C# or Python well enough to write classes, interfaces or protocols, and constructors.
* Developers who will be writing unit tests and want to replace real dependencies with test doubles. The [Unit Testing With Fixtures and Mocks](https://github.com/databankimx/training-unit-testing) tutorial covers the testing side in depth.

You do not need prior experience with a DI framework. The tutorial builds one by hand before it introduces one.

## License and Support

This repository is provided under the [MIT License](LICENSE). You are free to use, copy, modify, merge, publish, distribute, sublicense, and/or sell the materials in this repository, subject to the terms of that license.

This repository is provided for training and reference purposes only. DataBank IMX does not provide warranties, guarantees, maintenance, troubleshooting, implementation assistance, or technical support for this code or its use. Use it in any way permitted by the MIT License, but you are responsible for evaluating, adapting, testing, and supporting any use of it in your own environment.

## DataBank Responsibilities for Custom Code

All DataBank employees, including those working with AI-assisted tools, are bound by the [Development Rules of Engagement](https://databankimx.sharepoint.com/:b:/r/sites/Hub-PS/DevTools/Policies/development-rules-of-engagement.pdf?d=w1c01477e09e048acbe4c96eba851a183&csf=1&web=1&e=uL7JEw). That document defines the rules for quoting, approving, developing, reviewing, scanning, storing, and delivering custom code for client work.

> The policy link points to a DataBank internal location. It may not open for readers outside DataBank IMX.

Key obligations that apply to everyone on every custom code engagement:

* **You own the code you deliver.** This applies equally to hand-written code, AI-assisted code, and AI-generated code. "The AI wrote it" is not an acceptable explanation for a production issue, a failed review, a security finding, or a support problem.
* **Code must be reviewed before delivery.** Review must confirm that the code works, meets DataBank standards, is maintainable, and that the developer understands it well enough to explain, debug, and maintain it.
* **Code must be in source control before delivery.** All custom code must be committed to the appropriate DataBank GitHub Enterprise repository before it reaches a client.
* **CI scanning must pass before delivery.** Required checks are the standards policy scan, SonarQube, and Snyk. A passing local build is not a substitute.
* **All third-party dependencies must be license-vetted.** The license must permit closed-source commercial use. Dependencies must not be added simply because an AI tool suggested them.
* **Custom code is billable work.** Code must be tied to an approved quote or engagement before commitment or delivery.

## What You Need

* Windows 10 or 11
* Git, for cloning the repository
* The .NET 10 SDK, for the C# samples
* Python 3.12 or later, for the Python samples
* VS Code, or another editor you are comfortable with

## Quick Start

Clone the repository, then run its setup script from PowerShell. The script installs anything missing, creates the Python environment, installs the lesson runner's packages, runs the runner's tests, and opens the runner. If the script says it needs administrator rights, it stops before installing anything. Open PowerShell as Administrator, then run it again.

```pwsh
cd C:\Development\training
git clone https://github.com/databankimx/training-dependency-injection.git
cd training-dependency-injection
powershell -NoProfile -ExecutionPolicy Bypass -File .\setup.ps1
```

QUICKSTART.md covers the setup options, the manual steps for installing the tools yourself, running the C# steps in Visual Studio and VS Code, and troubleshooting.

## What the Tutorial Covers

The chapters are being written now, and the list below may change as they are tested. The plan is to work through the same small order-processing application in each chapter, starting from code that creates everything it needs and ending with a container that wires it up.

0. **Introduction.** What dependency injection is, the order application, and how the chapters fit together.
1. **Hard-Coded Dependencies.** Why a class that calls `new` on its collaborators is hard to change and hard to test.
2. **Constructor Injection.** Passing dependencies in through the constructor and what that buys you.
3. **Abstractions.** Interfaces in C# and protocols in Python, and depending on the contract instead of the class.
4. **The Composition Root.** Wiring the application together by hand, in one place.
5. **Lifetimes.** Transient, scoped, and singleton objects, and what goes wrong when they are mixed up.
6. **A Container.** The built-in container in C#, and a small container of our own in Python for comparison.
7. **Configuration.** Supplying settings through DI instead of reading them from a global.
8. **Testing With Injected Fakes.** Replacing real dependencies with test doubles, and the link to unit testing.
9. **Common Mistakes.** The service locator, captive dependencies, and circular dependencies.
10. **Logging With Serilog and DataBank Logging.** Injecting a logger instead of writing to the console. Serilog in the samples, then the DataBank logging packages from the DataBank NuGet feed. Only DataBank IMX developers can reach that feed, and they request access from development leadership.
11. **Summary: A Checklist for Good Injection.** Questions to ask of any class and its constructor.
12. **Appendix: Framework Cheat Sheet.** The C# container and the Python hand-written container side by side, with a reference table for each.

## Conventions Used in This Tutorial

* Use hyphens, not em dashes.
* Use plain text symbols, not emojis.
* End each lesson with a horizontal rule.

## Known Conflicts and Compatibility Notes

None yet. This section will list any version or platform issues found while the lessons are tested.

---

## Authorship Note

This repository holds my notes on dependency injection, written for DataBank IMX developers and anyone else who wants to learn the technique. I used generative AI in places for drafting and cleanup, as with the other training repositories.

~ Scott McLean, 2026

---

*Dependency Injection in C# and Python is a standalone tutorial. You do not need any other tutorial in this collection first. For a fuller treatment of testing, see Unit Testing With Fixtures and Mocks.*
