# 3. Abstractions

In the last chapter you passed a payment gateway into the order service, and then swapped it for one that declined every charge. The service did not change. This chapter explains why. The service depends on a contract, not on a particular class. The name for that contract is an abstraction. In C# an abstraction is an interface, and in Python it is a protocol.

The order application already has one contract for each of its five dependencies. In C# they sit in the Ports folder. In Python they are in `ports.py`.

This chapter has three steps and a summary. The first reads two of the contracts. The second runs a class that fits the clock's contract. The third runs a gateway that fits the payment gateway's contract and records each charge. Each step that runs code has its whole program in the Source tab, in C# and in Python, and the lesson breaks that code into pieces.

**Running the C# steps in Visual Studio or VS Code.** Each C# step has its own project file, `main.csproj`, in its step folder. In Visual Studio, open `training-dependency-injection.sln` and set the step's project as the startup project. In VS Code, open the repository folder, and choose Run project associated with this file on the step's `main.cs`. The first lines of each C# file point at the `OrderApp` library, so the file also runs on its own. The output is the same as in the Source tab.

**Libraries.** The examples use the order application from the samples folder, in both languages. No other packages are needed.

---
