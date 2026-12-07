# Summary: Introduction

That is the setup. You know what the tutorial is for and which application it follows.

## What you learned

* A class that creates its own dependencies is hard to change and hard to test.
* Dependency injection hands those dependencies to the class from outside.
* The order application places an order in five steps, and it depends on a payment gateway, an inventory service, an order repository, a notifier, and a clock.
* An interface in C# or a protocol in Python lists what a dependency can do, without saying how.
* The same design appears in both languages, and the container chapter is where a framework enters.

## Quizzes

Three questions, one for each big idea in the chapter. Pick an answer, and read the explanation whichever way it goes.

```quiz
Why does OrderService depend on an interface or protocol rather than a specific class?
◉ So that the class can use any version of the dependency that provides the same list of things.
→ Right. The class relies on what the dependency can do, so the real version and a test version can both fit.
○ So that the code is shorter.
→ An interface is not shorter than the class it describes. The reason is different.
○ Because the language requires it for every class.
→ Neither language requires it. It is a choice the design makes.
```

```quiz
In the order application, what does the clock feed into?
○ The payment gateway, so that the card is charged at the right time.
→ The gateway receives the charge request, not the time. The clock's output goes elsewhere.
○ The inventory service, so that stock is counted by time.
→ Stock is reserved by quantity. The clock is not involved in that step.
◉ The order repository, which saves the timestamp with the order.
→ Right. The clock stamps the order, and the repository saves that stamp.
```

```quiz
Which of these is the main reason to use dependency injection?
◉ It lets you change or replace a dependency without rewriting the class that uses it.
→ Right. The class asks for what it needs, so the thing it needs can change without the class changing.
○ It makes the program run faster.
→ Dependency injection is about structure, not speed. It can make the code a little more work to write.
○ It means the program needs no interfaces.
→ It usually needs them. The interfaces are what make the replacement possible.
```

---
