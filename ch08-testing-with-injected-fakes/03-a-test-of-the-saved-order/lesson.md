# A Test of the Saved Order

The last step tested two ways an order can fail. This step tests the way one succeeds. A successful order has three things a customer depends on: it is saved once, with the right total and the right time; and it is confirmed to the customer afterwards. Each claim gets its own test, so a failure names the claim that broke.

The fakes are the same as in the last step, and they are in this step's `main.cs` and `main.py`. The tests are in `test.cs` and `test.py`, shown read-only in the runner.

### The saved order has the right total and time

Nine widgets at 1250 cents make an order of 11250 cents. The fake clock gives the time. The test checks that the repository holds one order, and that the order's total and time match.

~~~examples readonly
```csharp
[Test]
public void Placed_order_is_saved_once_with_its_total_and_time()
{
    // Claim: an order that is placed is saved once, with the total of its lines and the time from the clock.
    // Arrange
    var clock = new FakeClock();
    var repository = new FakeRepository();
    var orders = new OrderService(new FakeGateway(), new StockTableInventory(), repository, new FakeNotifier(), clock);

    // Act
    var result = orders.PlaceOrder("alice.carter@example.invalid", new[] { new OrderLine("WIDGET", 9, 1250) });

    // Assert
    Assert.That(result.Succeeded, Is.True);
    Assert.That(repository.Saved, Has.Count.EqualTo(1));
    Assert.That(repository.Saved[0].TotalCents, Is.EqualTo(11250));
    Assert.That(repository.Saved[0].PlacedAt, Is.EqualTo(clock.UtcNow));
}
```
```python
def test_placed_order_is_saved_once_with_its_total_and_time():
    # Claim: an order that is placed is saved once, with the total of its lines and the time from the clock.
    # Arrange
    clock = FakeClock()
    repository = FakeRepository()
    orders = OrderService(FakeGateway(), StockTableInventory(), repository, FakeNotifier(), clock)

    # Act
    result = orders.place_order("alice.carter@example.invalid", [OrderLine("WIDGET", 9, 1250)])

    # Assert
    assert result.succeeded is True
    assert len(repository.saved) == 1
    assert repository.saved[0].total_cents == 11250
    assert repository.saved[0].placed_at == clock.utc_now()
```
~~~

The time check compares the saved order with the clock's own value. The test does not need to know what the time is, only that the order carries it.

### The customer gets the confirmation

The confirmation goes to the customer's address, and its message names the order. The test reads the notifier's record. The message must start with the order's id, so the test takes the id from the order the service returned.

~~~examples readonly
```csharp
[Test]
public void Confirmation_goes_to_the_customer_after_the_order_is_saved()
{
    // Claim: the confirmation is sent to the customer, and it names the order.
    // Arrange
    var notifier = new FakeNotifier();
    var orders = new OrderService(new FakeGateway(), new StockTableInventory(), new FakeRepository(), notifier, new FakeClock());

    // Act
    var result = orders.PlaceOrder("alice.carter@example.invalid", new[] { new OrderLine("WIDGET", 9, 1250) });

    // Assert
    Assert.That(notifier.Sent, Has.Count.EqualTo(1));
    Assert.That(notifier.Sent[0].Recipient, Is.EqualTo("alice.carter@example.invalid"));
    Assert.That(notifier.Sent[0].Message, Does.StartWith("Thanks for your order " + result.Order!.Id));
}
```
```python
def test_confirmation_goes_to_the_customer_after_the_order_is_saved():
    # Claim: the confirmation is sent to the customer, and it names the order.
    # Arrange
    notifier = FakeNotifier()
    orders = OrderService(FakeGateway(), StockTableInventory(), FakeRepository(), notifier, FakeClock())

    # Act
    result = orders.place_order("alice.carter@example.invalid", [OrderLine("WIDGET", 9, 1250)])

    # Assert
    assert len(notifier.sent) == 1
    recipient, message = notifier.sent[0]
    assert recipient == "alice.carter@example.invalid"
    assert message.startswith("Thanks for your order " + result.order.id)
```
~~~

Run the tests in the runner. Both pass when the order service does what its claims say, and each failure message names the claim it broke.

> **Aside: one claim per test.** Each test here checks one thing a customer relies on. When a test fails, the test's name says which promise was broken, and you do not have to read the whole test to find out.

> **Common mistake.** Writing a test that asserts the exact text of the whole confirmation. Then any change to the wording breaks the test, although the customer's promise has not changed. Check the part that matters, as this test does.

---
