# 2. Constructor Injection

In the last chapter you saw a service that builds its own parts, and a test that could not get around them. This chapter fixes that. The service stops building its parts and asks for them instead, through its constructor. Someone else decides what the parts are, and passes them in when the service is created.

That one change is the whole idea of constructor injection. The rest of the chapter shows what it buys you, by running the same service with different parts and seeing that the service itself does not change.

The order application from the samples folder already has this design. Its `OrderService` takes five parts through its constructor, and the production versions of those parts sit alongside it in an `Adapters` folder. Each example in this chapter uses that library, so you can see the design in use rather than only in the code of one lesson.

This chapter has two steps and a summary. The code for each step is broken into pieces in the lesson. The whole program is in the Source tab, in C# and in Python, so you can run it there.

**Libraries.** The examples use the order application from the samples folder, in both languages. No other packages are needed.

---
