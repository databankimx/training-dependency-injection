# A Test With a Fake

A test is a claim about the code, and the steps that check the claim. The claim comes first. Then the test arranges the parts, acts on the order service, and asserts what should be true afterwards. Each test below starts with its claim in a comment, so you can read the claim before the code.

The fakes are in this step's `main.cs` and `main.py`, the same ones as in the last step, without the program. The tests are in `test.cs` and `test.py`. The tests are shown read-only in the runner. Run them there, and the results appear in the Test panel.

This step has two tests. Both use the library's real stock table, because it has no outside effects. Both use fakes for the gateway, the repository, the notifier, and the clock.

### The fakes the tests use

The test file uses the gateway, repository, notifier, and clock from the last step. Only the gateway is shown here, and it is the one that matters most for these tests. Its constructor takes an `approve` setting, so a test can ask for a declined charge.

~~~examples readonly
```csharp
public FakeGateway(bool approve = true) => _approve = approve;
```
```python
def __init__(self, approve: bool = True) -> None:
    self._approve = approve
```
~~~

### The first test: a refused order charges nothing

The stock table holds ten widgets, so an order for eleven cannot be covered. The claim is that the order service refuses it before it charges anyone. The test checks that no charge was recorded and nothing was saved.

~~~examples readonly
```csharp
[Test]
public void Refused_order_charges_nothing()
{
    // Claim: an order the stock cannot cover is refused before any charge is made.
    // Arrange
    var gateway = new FakeGateway();
    var repository = new FakeRepository();
    var orders = new OrderService(gateway, new StockTableInventory(), repository, new FakeNotifier(), new FakeClock());

    // Act
    var result = orders.PlaceOrder("alice.carter@example.invalid", new[] { new OrderLine("WIDGET", 11, 1250) });

    // Assert
    Assert.That(result.Succeeded, Is.False);
    Assert.That(result.FailureReason, Is.EqualTo("Not enough stock for WIDGET."));
    Assert.That(gateway.Charges, Is.Empty);
    Assert.That(repository.Saved, Is.Empty);
}
```
```python
def test_refused_order_charges_nothing():
    # Claim: an order the stock cannot cover is refused before any charge is made.
    # Arrange
    gateway = FakeGateway()
    repository = FakeRepository()
    orders = OrderService(gateway, StockTableInventory(), repository, FakeNotifier(), FakeClock())

    # Act
    result = orders.place_order("alice.carter@example.invalid", [OrderLine("WIDGET", 11, 1250)])

    # Assert
    assert result.succeeded is False
    assert result.failure_reason == "Not enough stock for WIDGET."
    assert gateway.charges == []
    assert repository.saved == []
```
~~~

The assertions are the important part. The test does not check how the order service reached its answer. It checks what the fakes recorded, which is the outcome that matters to a customer.

### The second test: a declined payment saves nothing

This time the stock is fine, and the gateway declines the charge. The claim is that a declined charge leaves no saved order and no confirmation.

~~~examples readonly
```csharp
[Test]
public void Declined_payment_saves_no_order_and_sends_no_message()
{
    // Claim: when the gateway declines the charge, nothing is saved and nothing is sent.
    // Arrange
    var notifier = new FakeNotifier();
    var repository = new FakeRepository();
    var orders = new OrderService(new FakeGateway(approve: false), new StockTableInventory(), repository, notifier, new FakeClock());

    // Act
    var result = orders.PlaceOrder("alice.carter@example.invalid", new[] { new OrderLine("WIDGET", 2, 1250) });

    // Assert
    Assert.That(result.FailureReason, Is.EqualTo("The payment was declined."));
    Assert.That(repository.Saved, Is.Empty);
    Assert.That(notifier.Sent, Is.Empty);
}
```
```python
def test_declined_payment_saves_no_order_and_sends_no_message():
    # Claim: when the gateway declines the charge, nothing is saved and nothing is sent.
    # Arrange
    notifier = FakeNotifier()
    repository = FakeRepository()
    orders = OrderService(FakeGateway(approve=False), StockTableInventory(), repository, notifier, FakeClock())

    # Act
    result = orders.place_order("alice.carter@example.invalid", [OrderLine("WIDGET", 2, 1250)])

    # Assert
    assert result.failure_reason == "The payment was declined."
    assert repository.saved == []
    assert notifier.sent == []
```
~~~

> **Aside: the arrange section is the setup.** Each test builds its own fakes, so no test can leave a record behind for the next one. That is why the two tests can run in any order.

> **Common mistake.** Sharing one fake repository between tests, by putting it in a field that every test reuses. The second test then sees the orders the first test saved, and it passes or fails depending on the order the tests ran in.

---
