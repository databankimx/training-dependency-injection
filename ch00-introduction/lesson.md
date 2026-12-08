# 0. Introduction

Most programs grow the same way. A class needs a database, so it creates one. Later it needs a logger, so it creates one of those too. Six months on, the class is welded to a particular database and a particular logger, and changing either one means opening the class and rewriting it. Dependency injection is a way to stop that from happening. Instead of a class building the things it depends on, the things are handed to it from outside.

This tutorial teaches that idea from the ground up, in C# and Python. It follows one small order application. The application places an order, takes payment, reserves stock, saves the order, and sends a confirmation. Every chapter returns to the same application, so you can see how one design choice changes the code around it.

You do not need to know anything about dependency injection, or any framework that does it, before you start. You do need to be comfortable writing a class, a method, and a constructor in one of the two languages. If you are not, a beginner course in that language will get you there, and this tutorial will be waiting.

This chapter has two reading steps and a summary, and no exercise. The next chapter shows the problem in running code, and it is the first place you will see a class that creates its own dependencies.

**Libraries.** This chapter uses no packages. The packages each chapter needs are introduced where the chapter first uses them.

---
