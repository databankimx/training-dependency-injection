# 8. Testing With Injected Fakes

Chapter 2 passed each part into the order service through its constructor. This chapter shows the payoff for testing. Because every part arrives through a constructor, a test can hand the order service a stand-in for a part. A fake is a small, hand-written stand-in that does just enough for the test. It keeps a list, returns a fixed time, or pretends to approve a card.

You will not need a mocking library. The fakes are ordinary classes, and every line of them is in the step's file, where you can read it.

This chapter has three steps and a summary. The first step runs code, so you can see what each fake records. The second and third steps are tests. The test files are supplied, and you run them. In the runner, the tests are shown read-only next to the code.

**What the tests use.** The C# tests use NUnit 4.6.1, with the NUnit3TestAdapter 6.3.1 that lets Visual Studio find them. Those packages are MIT licensed, like the test SDK. The Python tests use pytest 9.2.0, listed in `requirements.txt` at the top of the repository.

**Running the C# steps in Visual Studio or VS Code.** The first step is a program, and runs in the same way as the earlier steps: choose Run project associated with this file on its `main.cs`, or set its project as the startup project. The second and third steps are test projects. In Visual Studio, open `training-dependency-injection.sln` and use Test Explorer. In VS Code, open the repository folder, and the Testing panel, with the C# Dev Kit extension, finds the tests in each step folder. The first build downloads the test packages from NuGet, so it needs an internet connection once.

**Running the Python tests outside the runner.** The Python tests import the order application from `samples\python`. From a terminal in a step folder, set the path once and run pytest:

```pwsh
$env:PYTHONPATH = "..\..\samples\python"
python -m pytest test.py
```

---
