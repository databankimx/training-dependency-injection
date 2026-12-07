# What This Tutorial Covers

The tutorial rests on one idea: a class should ask for the things it needs, rather than going out and building them. Everything else in the tutorial follows from that. When a class asks for its dependencies, you can swap them, test the class without the real ones, and see at a glance what the class relies on.

## The parts

The tutorial is organized as a sequence of chapters, and each one adds one idea to the last.

1. **The problem.** A class that creates its own dependencies, and why that becomes painful as the program grows.
2. **The fix.** Passing dependencies in through the constructor, then describing them with interfaces in C# and protocols in Python.
3. **The wiring.** Putting all the creation in one place, the composition root, and then letting a container do the wiring for you.
4. **The rules.** Lifetimes, which control how long a dependency lives, and configuration, which supplies settings without a global.
5. **The mistakes.** The service locator, captive dependencies, and circular dependencies, and how to recognize each one.
6. **The checks.** Testing a class with fakes in place of its real dependencies, logging through an injected logger, and a summary checklist.

The appendix puts the C# container and the hand-written Python container side by side, with a reference for each.

## The two languages

Every idea is shown in C# and Python. The application is the same in both, with the same class names, the same method names, and the same behavior. When you compare the tabs, the design should match. The syntax won't.

C# has a built-in dependency injection container from Microsoft, and the container chapter uses it. Python does not have one in its standard library, so the Python chapter builds a small container by hand. That is deliberate. Once you have written one yourself, the framework's container stops looking like magic.

## What it leaves out

This is a tutorial about one design idea. It does not cover building a web application, using a particular web framework, or designing a database. Those are large subjects in their own right.

For a fuller explanation of testing, see *Unit Testing With Fixtures and Mocks*, which goes deeper than this tutorial does on writing tests.

> **Aside: why a small application.** A few classes are enough to show the idea. You can hold the whole design in your head, and the changes you make to it are easy to see. The same ideas scale to very large systems, but they are much harder to see there.

> **Common mistake.** Thinking that dependency injection means always using a framework. It doesn't. The idea is about where objects come from, and you can apply it with nothing more than a constructor. The framework is only a convenience for doing it in bulk.

---
