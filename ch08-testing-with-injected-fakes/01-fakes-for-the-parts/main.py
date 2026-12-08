from datetime import datetime, timezone

from orderapp import Order, OrderLine, OrderService, PaymentResult, StockTableInventory


# A clock that always says the same time.
class FakeClock:
    def utc_now(self) -> datetime:
        return datetime(2026, 12, 1, 9, 0, 0, tzinfo=timezone.utc)


# A payment gateway that records each charge, and approves or declines as it was told.
class FakeGateway:
    def __init__(self, approve: bool = True) -> None:
        self._approve = approve
        self.charges: list[tuple[str, int]] = []

    def charge(self, customer_email: str, amount_cents: int) -> PaymentResult:
        self.charges.append((customer_email, amount_cents))
        return PaymentResult(approved=self._approve, reference="FAKE-1" if self._approve else "DECLINED")


# A repository that keeps each saved order in a list.
class FakeRepository:
    def __init__(self) -> None:
        self.saved: list[Order] = []

    def save(self, order: Order) -> None:
        self.saved.append(order)


# A notifier that records each message it was asked to send.
class FakeNotifier:
    def __init__(self) -> None:
        self.sent: list[tuple[str, str]] = []

    def send(self, recipient: str, message: str) -> None:
        self.sent.append((recipient, message))


# The order service, with fakes for the parts that would touch the outside world.
clock = FakeClock()
gateway = FakeGateway()
repository = FakeRepository()
notifier = FakeNotifier()
orders = OrderService(gateway, StockTableInventory(), repository, notifier, clock)

# Place one order, then read what each fake recorded.
result = orders.place_order("alice.carter@example.invalid", [OrderLine("WIDGET", 2, 1250)])
print("Placed: " + str(result.succeeded))
print("Charged: " + str(gateway.charges[0][1]) + " cents")
print("Saved: " + str(len(repository.saved)) + " order(s)")
print("Placed at: " + result.order.placed_at.strftime("%Y-%m-%d %H:%M:%S"))
print("Confirmation sent to: " + notifier.sent[0][0])
