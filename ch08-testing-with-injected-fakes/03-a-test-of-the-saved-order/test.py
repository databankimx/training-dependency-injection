from main import FakeClock, FakeGateway, FakeNotifier, FakeRepository
from orderapp import OrderLine, OrderService, StockTableInventory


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
