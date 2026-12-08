from main import FakeClock, FakeGateway, FakeNotifier, FakeRepository
from orderapp import OrderLine, OrderService, StockTableInventory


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
