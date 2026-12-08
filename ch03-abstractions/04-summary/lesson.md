# Summary: Abstractions

You now know what a contract is, what a class needs to fit one, and why the service does not notice when a part changes.

## What you learned

* An abstraction is a list of what a dependency can do. In C# it is an interface, and in Python it is a protocol.
* The service asks for the contract, so any class that fits it can take the slot.
* A class fits a contract when it has the members the contract lists, with the same parameters and return types.
* The clock is the easiest dependency to replace, because its answer changes every time you ask.
* A gateway that records charges and a gateway that declines them both fit the same slot, and the service does not change.
* The program that creates the service decides which class fills each contract. The service does not.

## The picture so far

The diagram shows the contracts. `OrderService` needs five things, and each one is named by a contract: an interface in C#, or a protocol in Python. The C# names are shown here, and the Python protocols drop the `I`. A class that fits a contract points to it with a dotted arrow. The recording gateway and the fixed clock fit their slots, so they can take the place the real parts usually fill.

```mermaid
flowchart LR
    Service["OrderService"] -->|"needs"| IPay["IPaymentGateway"]
    Service -->|"needs"| IClock["IClock"]
    Service -->|"needs"| IInv["IInventory"]
    Service -->|"needs"| IRepo["IOrderRepository"]
    Service -->|"needs"| INote["INotifier"]
    Card["CardPaymentGateway"] -.->|"fits"| IPay
    Declining["DecliningGateway"] -.->|"fits"| IPay
    Recording["RecordingGateway"] -.->|"fits"| IPay
    SysClock["SystemClock"] -.->|"fits"| IClock
    Fixed["FixedClock"] -.->|"fits"| IClock
```

## Quizzes

Three questions. Pick an answer, and read the explanation whichever way it goes.

```quiz
Why does OrderService ask for IClock rather than for SystemClock?
○ Because SystemClock is too slow to use in a real program.
→ Speed is not the reason. The contract is about what the service needs, not how fast the answer comes.
○ Because the language requires every dependency to be an interface.
→ Neither language requires that. It is a choice the design makes.
◉ So that any class with the same member can supply the time, including a fixed clock for a demo or a test.
→ Right. The service needs a time. The contract lets any class that can give one fill the slot.
```

```quiz
What makes RecordingGateway fit the slot where the payment gateway goes?
◉ It has a charge method with the same parameters and return type as the payment gateway contract.
→ Right. The service only needs the method, so a class with that method can take the slot.
○ It has the same name as the real gateway.
→ Names do not matter to the constructor. Only the members the contract lists do.
○ It copies the code of CardPaymentGateway line for line.
→ It does not need to copy anything. It only needs the same member.
```

```quiz
When the clock was swapped for a fixed one, what changed in the order?
○ The order's ID, which now comes from the clock.
→ The ID comes from the service, not the clock. It did not change.
◉ Only the placed time, which now comes from the fixed clock.
→ Right. The service asked the clock for the time, and got the fixed one.
○ The charge amount, which now depends on the time.
→ The charge depends on the order lines, not the clock. The amount did not change.
```

---
