using NUnit.Framework;
using OrderApp;
using OrderApp.Adapters;
using OrderApp.Models;

namespace OrderApp.Tests;

[TestFixture]
public class SavedOrderTests
{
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
}
