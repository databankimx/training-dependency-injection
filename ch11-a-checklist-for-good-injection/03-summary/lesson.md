# Summary: A Checklist for Good Injection

You have now seen every rule in this tutorial, and you have seen each one broken and then repaired. The rules come down to a few questions that you can ask of any class and its constructor, in a minute or two, before you add to it or review it.

## The checklist

Ask these questions in order. A "no" to any of them is a finding, and the chapter named in brackets explains the fix.

* Does every part the class uses arrive through its constructor? [chapter 2]
* Does the class depend on an abstraction it owns, rather than on a concrete class or a global? [chapter 3]
* Does the constructor only store its parts, with no reading, connecting, or writing? [chapters 4 and 6]
* Do the settings come in as values, rather than from a global or the environment? [chapter 7]
* Could a test build the class with fakes in a line or two, with no real clock, file, or network? [chapter 8]
* Do the lifetimes agree, so that no longer-lived part holds a shorter-lived one? [chapter 5]
* Does the class ask nothing from a container or a service locator? [chapter 9]
* Does the class log through a logger it was given, rather than a static one? [chapter 10]

## The picture

The flowchart reads the checklist as a path. Each question either passes the class on to the next one, or sends it back to a change that the chapter describes. A class that reaches the end has no hidden inputs, and a test can build it with fakes.

```mermaid
flowchart TD
    Start["Read the constructor"] --> Q1{"Every part passed in?"}
    Q1 -->|No| Fix1["Pass the part in"]
    Q1 -->|Yes| Q2{"Depends on an abstraction it owns?"}
    Q2 -->|No| Fix2["Introduce an interface or protocol"]
    Q2 -->|Yes| Q3{"Constructor only stores its parts?"}
    Q3 -->|No| Fix3["Move the work to the composition root or a method"]
    Q3 -->|Yes| Q4{"Settings and clock passed in, not read?"}
    Q4 -->|No| Fix4["Pass the value in, or move it to options"]
    Q4 -->|Yes| Q5{"Test builds it with fakes in a line or two?"}
    Q5 -->|No| Fix5["Remove the hidden input the test cannot replace"]
    Q5 -->|Yes| Pass["The class passes the review"]
    Fix1 -.-> Q1
    Fix2 -.-> Q2
    Fix3 -.-> Q3
    Fix4 -.-> Q4
    Fix5 -.-> Q5
```

The dotted lines are the repairs. Each one sends the class back to the question it failed, so the review finishes only when every answer is yes. The lifetime, container, and logging questions from the checklist are not in the chart, but they are asked the same way.

## Quizzes

Three questions. Pick an answer, and read the explanation whichever way it goes.

```quiz
Why should a constructor only store its parts?
○ Because a constructor cannot contain any code.
→ It can. Storing is the point, not a rule of the language.
◉ Because a caller who builds the class should not get I/O, connections, or other work it did not ask for.
→ Right. Building an object should be cheap and predictable, and work belongs in an explicit call.
○ Because the container refuses constructors that do work.
→ The container does not check for that. The reason is what a caller can expect.
```

```quiz
A class reads DateTime.Now inside its Send method. What is the problem?
◉ The class depends on a clock it does not show, so a test cannot control the time it uses.
→ Right. Pass the clock in, as chapter 3 did.
○ DateTime.Now is slow, so the method is slow.
→ Speed is not the problem. The problem is the hidden input.
○ The method has no return value.
→ That is not the problem here. The problem is the hidden dependency.
```

```quiz
Which checklist answer points to a lifetime problem?
○ The constructor has four parameters.
→ Four is not a lifetime problem. Count parameters for readability instead.
○ The class depends on an interface.
→ An interface is the goal, not a problem.
◉ A singleton holds a scoped part, so the scoped part lives as long as the program does.
→ Right. This is the captive dependency from chapter 5.
```

---
