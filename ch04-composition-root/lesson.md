# 4. The Composition Root

Every class in the last three chapters was handed its parts, except one. Somewhere, a line of code decided which payment gateway, stock table, and clock the order service would use. That line is the one place where the whole application is put together. It has a name: the composition root.

This chapter is about that place. Where it sits, what it should contain, and what goes wrong when the wiring is spread through the code instead.

This chapter has three steps and a summary. The first shows the wiring spread out across two classes. The second moves it into one composition root. The third reads the rules for where the root belongs. The first two steps run code, and the whole program for each is in the Source tab, in C# and in Python. The lesson breaks the code into pieces.

**Running the C# steps in Visual Studio or VS Code.** Each C# step has its own project file, `main.csproj`, in its step folder. In Visual Studio, open `training-dependency-injection.sln` and set the step's project as the startup project. In VS Code, open the repository folder, and choose Run project associated with this file on the step's `main.cs`. The first lines of each C# file point at the `OrderApp` library, so the file also runs on its own. The output is the same as in the Source tab.

**Libraries.** The examples use the order application from the samples folder, in both languages. No other packages are needed.

---
