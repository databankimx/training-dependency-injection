# Why a Test Cannot Avoid the Card

You now know the service creates its own parts. The question this step asks is what that means when you want to test it.

A test is a program that places an order and checks the answer. It might check that an order with two widgets succeeds, or that a declined card leaves nothing saved. To write any of those, the test calls `PlaceOrder`.

The test below uses the same `HardCodedOrderService` from the last step, with the same five parts. The whole program, parts, service, and test together, is in the Source tab, in C# and in Python. You can run it there. Below, the test is broken into pieces, each with its own explanation.

### Setting up the order

The test places an order for a test email address, with two widgets at 1250 cents each. It does not choose any parts. There is nothing to choose, because the service has already chosen them when it was built.

~~~examples readonly
```csharp
var service = new HardCodedOrderService();
var result = service.PlaceOrder(
    "test@example.invalid",
    new[] { new OrderLine("WIDGET", 2, 1250) });
```
```python
service = HardCodedOrderService()
result = service.place_order("test@example.invalid", [OrderLine("WIDGET", 2, 1250)])
```
~~~

### Checking the answer

The check is one line. It prints `PASS` when the order succeeded and `FAIL` when it did not. Notice what the check looks at: only whether the order succeeded. It does not look at whether a card was charged, or whether the order was saved.

~~~examples readonly
```csharp
Console.WriteLine(result.Succeeded ? "PASS" : "FAIL");
```
```python
print("PASS" if result.succeeded else "FAIL")
```
~~~

Run the whole program from the Source tab, and the output ends with a pass:

~~~text
Charging 2500 cents to test@example.invalid on the live card service.
Order saved to orders.txt.
Sending a confirmation to test@example.invalid.
PASS
~~~

The test passed, and it also charged a card on the live card service. It wrote a line to `orders.txt`, and it sent a confirmation email to an address that is only a test address. None of that was the test's choice. The service made each of those decisions when it was built, and the test had no way to ask for different ones.

## What a good test would have needed

A good test of this rule should check that the order is saved and that a confirmation is sent. It should not charge a card, because the rule being tested is about the order, not the payment. For the test to do that, it would need to hand the service a payment gateway that records the charge and approves it without moving any money. It would also need to hand it an inventory that holds a known amount of stock, and a repository that keeps orders in memory.

The hard-coded service offers no way to do that. Each dependency is decided inside the class, so the only version the test can ever reach is the live one.

> **Aside: why the card matters here.** A payment test that charges a real card on every run is a bad test, and the problem goes beyond money. The results depend on the live service being available, and the test can change real data each time it runs.

> **Common mistake.** Thinking that because the test passes, the service is fine. The test passed because the live card service approved the charge. It would have passed just as easily if the card service had been broken in a way the test cannot see.

---
