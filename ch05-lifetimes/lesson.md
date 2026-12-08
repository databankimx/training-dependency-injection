# 5. Lifetimes

So far every part has been made once, when the program started. That is not always the right choice. A payment gateway may be fine to share for the whole run, while a cart belongs to one customer and should be thrown away afterward. A lifetime answers two questions: how long an object lives, and who shares it. This chapter shows the three common lifetimes, the trap that comes from mixing them, and how to choose.

This chapter has three steps and a summary. The first two steps run code, and the whole program for each is in the Source tab, in C# and in Python. The lesson breaks that code into pieces. The third step is reading only. The examples use no library, because the objects are small on purpose, so the numbers they print are easy to follow.

**Running the C# steps in Visual Studio or VS Code.** Each C# step has its own project file, `main.csproj`, in its step folder. In Visual Studio, open `training-dependency-injection.sln` and set the step's project as the startup project. In VS Code, open the repository folder, and choose Run project associated with this file on the step's `main.cs`. The first lines of each C# file point at the `OrderApp` library, so the file also runs on its own. The output is the same as in the Source tab.

---
