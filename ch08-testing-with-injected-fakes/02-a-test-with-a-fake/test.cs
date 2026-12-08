using NUnit.Framework;
using OrderApp;
using OrderApp.Adapters;
using OrderApp.Models;

namespace OrderApp.Tests;

[TestFixture]
public class RefusedAndDeclinedOrderTests
{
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
}
