"""Checks the order service against hand-written fakes for each of its dependencies."""

from datetime import datetime, timezone

import pytest

from orderapp import (
    Order,
    OrderLine,
    OrderService,
    PaymentResult,
)


class FakeGateway:
    """Records each charge. Approves every charge unless told to decline."""

    def __init__(self, approve: bool = True) -> None:
        self.approve = approve
        self.charges: list[tuple[str, int]] = []

    def charge(self, customer_email: str, amount_cents: int) -> PaymentResult:
        self.charges.append((customer_email, amount_cents))
        return PaymentResult(approved=self.approve, reference="REF-1")


class FakeInventory:
    """Reserves stock up to a fixed level for each product."""

    def __init__(self, stock: dict[str, int]) -> None:
        self.stock = dict(stock)

    def try_reserve(self, sku: str, quantity: int) -> bool:
        if self.stock.get(sku, 0) < quantity:
            return False
        self.stock[sku] -= quantity
        return True


class FakeRepository:
    """Keeps saved orders in a list."""

    def __init__(self) -> None:
        self.saved: list[Order] = []

    def save(self, order: Order) -> None:
        self.saved.append(order)


class FakeNotifier:
    """Records each message sent."""

    def __init__(self) -> None:
        self.sent: list[tuple[str, str]] = []

    def send(self, recipient: str, message: str) -> None:
        self.sent.append((recipient, message))


class FixedClock:
    """Always returns the same time."""

    def __init__(self, now: datetime) -> None:
        self._now = now

    def utc_now(self) -> datetime:
        return self._now


MOMENT = datetime(2026, 12, 7, 15, 0, tzinfo=timezone.utc)


def build_service(
    gateway: FakeGateway | None = None,
    inventory: FakeInventory | None = None,
    repository: FakeRepository | None = None,
    notifier: FakeNotifier | None = None,
) -> tuple[OrderService, FakeGateway, FakeRepository, FakeNotifier]:
    """Build a service with fakes. Each test overrides only the fake it cares about."""
    gateway = gateway or FakeGateway()
    inventory = inventory or FakeInventory({"WIDGET": 10})
    repository = repository or FakeRepository()
    notifier = notifier or FakeNotifier()
    service = OrderService(gateway, inventory, repository, notifier, FixedClock(MOMENT))
    return service, gateway, repository, notifier


def test_an_order_with_no_lines_is_refused() -> None:
    service, gateway, repository, _ = build_service()

    result = service.place_order("alice@example.invalid", [])

    assert result.succeeded is False
    assert gateway.charges == []
    assert repository.saved == []


def test_a_declined_payment_places_no_order() -> None:
    service, _, repository, notifier = build_service(gateway=FakeGateway(approve=False))

    result = service.place_order("alice@example.invalid", [OrderLine("WIDGET", 2, 1250)])

    assert result.succeeded is False
    assert repository.saved == []
    assert notifier.sent == []


def test_stock_that_is_not_available_refuses_the_order() -> None:
    service, gateway, _, _ = build_service(inventory=FakeInventory({"WIDGET": 1}))

    result = service.place_order("alice@example.invalid", [OrderLine("WIDGET", 2, 1250)])

    assert result.succeeded is False
    assert gateway.charges == []


def test_a_placed_order_is_charged_for_its_total() -> None:
    service, gateway, _, _ = build_service()

    service.place_order("alice@example.invalid", [OrderLine("WIDGET", 2, 1250)])

    assert gateway.charges == [("alice@example.invalid", 2500)]


def test_a_placed_order_is_saved_with_the_time_from_the_clock() -> None:
    service, _, repository, _ = build_service()

    result = service.place_order("alice@example.invalid", [OrderLine("WIDGET", 2, 1250)])

    assert result.succeeded is True
    assert repository.saved == [result.order]
    assert result.order.placed_at == MOMENT


def test_a_placed_order_sends_one_confirmation_to_the_customer() -> None:
    service, _, _, notifier = build_service()

    result = service.place_order("alice@example.invalid", [OrderLine("WIDGET", 2, 1250)])

    assert len(notifier.sent) == 1
    recipient, message = notifier.sent[0]
    assert recipient == "alice@example.invalid"
    assert result.order.id in message


def test_a_blank_customer_email_is_an_error() -> None:
    service, _, _, _ = build_service()

    with pytest.raises(ValueError):
        service.place_order("   ", [OrderLine("WIDGET", 1, 1250)])
