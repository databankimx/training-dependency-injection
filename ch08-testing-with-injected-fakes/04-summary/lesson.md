# Summary: Testing With Injected Fakes

You now know how a fake stands in for a part, how a test arranges the order service with fakes, and how each test checks one claim the customer depends on.

## What you learned

* A fake is a small, hand-written stand-in for a part. It does just enough for the test, and it records what it was asked.
* Because the parts arrive through constructors, a test can pass the order service any stand-in it likes, with no change to the service.
* A fake clock gives one exact time, so a test can check the time an order carries.
* A test has a claim, then arranges the parts, acts on the service, and asserts what the fakes recorded.
* Each test checks one claim, so a failure names the promise that broke.
* Each test builds its own fakes, so no test depends on the one before it.

## The picture so far

The diagram shows the test at the top, with the order service it exercises. Four of the parts are fakes, and each fake keeps a record. The stock table is the library's real part, because it has no outside effects. The test reads the records once the order service has run.

```mermaid
flowchart LR
    Test["Test: claim, arrange, act, assert"] --> Service["OrderService"]
    Service -->|"charge"| Gateway["FakeGateway: records charges"]
    Service -->|"save"| Repo["FakeRepository: keeps orders"]
    Service -->|"send"| Notes["FakeNotifier: keeps messages"]
    Service -->|"now"| Clock["FakeClock: one fixed time"]
    Service -->|"reserve"| Stock["StockTableInventory: the real part"]
    Test -->|"reads the records"| Gateway
    Test -->|"reads the records"| Repo
    Test -->|"reads the records"| Notes
```

The earlier diagrams still hold. The order service and its parts have the same shape as before. The new piece is the test, which sits outside the application and passes it fakes through the same constructors the composition root uses.

## Quizzes

Three questions. Pick an answer, and read the explanation whichever way it goes.

```quiz
Why does a test give the order service a fake clock?
○ So that the order service runs faster in production.
→ No. The fake clock is for tests, and production uses the real clock.
◉ So that the test knows the exact time an order should carry, and can check it.
→ Right. A fixed time makes the expected value exact.
○ Because the order service cannot read the time at all.
→ It can, through the real clock. The fake is there to control the time in a test.
```

```quiz
What does a fake do that a real part would not do in a test?
○ It charges the customer more slowly, so the test takes longer.
→ No. A fake exists so that a test does not charge anyone.
○ It changes the order service so that the service passes the test.
→ No. The service is the same in the test as in production.
◉ It records what the order service asked it to do, so the test can check the record.
→ Right. The record is what the test reads to decide whether the claim holds.
```

```quiz
Why does the refused-order test check that no charge was recorded?
◉ Because the claim is that a refused order is turned away before any money is taken.
→ Right. The gateway's record is the evidence that no charge was made.
○ Because the gateway must always record exactly one charge.
→ No. A refused order should record none, and the test checks that.
○ Because the stock table is a fake that needs its charges counted.
→ The stock table is the real library part here, and it has no charges.
```

---
