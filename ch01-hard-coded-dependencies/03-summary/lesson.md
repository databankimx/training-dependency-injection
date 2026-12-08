# Summary: Hard-Coded Dependencies

You have seen a service that builds its own parts, and a test that cannot step around them.

## What you learned

* A class that calls `new` on its dependencies decides, for itself, what it talks to.
* Changing one of those parts means opening the class that uses it.
* A test of such a class uses the live parts, so it can charge a real card, write real data, and send real messages.
* A test can pass for the wrong reason when it runs against the live system.
* The fix is to hand the dependencies to the class from outside, which is the subject of the next chapter.

## The picture so far

The diagram shows the hard-coded version from this chapter. Each arrow labelled `new` is a decision the service makes for itself. The test and the entry point both call the service, and neither can reach the parts behind it. To change a part, you change the service.

```mermaid
flowchart TD
    Test["Test or entry point"] -->|"calls PlaceOrder"| Service["HardCodedOrderService"]
    Service -->|"new"| Card["CardPaymentGateway"]
    Service -->|"new"| Stock["StockTableInventory"]
    Service -->|"new"| Files["FileOrderRepository"]
    Service -->|"new"| Notes["ConsoleNotifier"]
    Service -->|"new"| Clock["SystemClock"]
```

## Quizzes

Three questions. Pick an answer, and read the explanation whichever way it goes.

```quiz
Why does the test in the second step charge a card?
○ Because the test was written badly.
→ The test is fine. The problem is in how the service is built.
○ Because the card gateway is always called, whatever the test does.
→ The gateway is called because the service calls it. The test is not what forces the call.
◉ Because the service creates the live payment gateway itself, and the test has no way to replace it.
→ Right. The service decides which gateway it uses, so the test always gets the live one.
```

```quiz
If the company moves its stock from a table to a database, what changes in HardCodedOrderService?
◉ The service must change, because it builds the stock table itself.
→ Right. A change to one of its parts reaches into the class that uses it.
○ Nothing. The service does not care where the stock is held.
→ The service names the stock table class directly, so it must change.
○ Only the tests need to change.
→ The service itself has to change first, because that is where the stock table is created.
```

```quiz
Why does a passing test of the hard-coded service prove less than it seems to?
○ Because passing tests are never meaningful.
→ A passing test can be meaningful. The problem is what this one depended on.
○ Because the test framework cannot read the output.
→ The output is read correctly. The issue is what the test depends on.
◉ Because it passed against the live card service, so the result depends on things outside the rule being tested.
→ Right. A test that depends on the live system can pass or fail for reasons unrelated to the rule.
```

---
