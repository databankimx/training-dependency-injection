from datetime import datetime, timezone

from orderapp import (
    CardPaymentGateway,
    ConsoleNotifier,
    FileOrderRepository,
    OrderLine,
    OrderService,
    StockTableInventory,
)

# A clock that always reports the same time. It has the same method as the real clock.
class FixedClock:
    def __init__(self, now):
        self._now = now

    def utc_now(self):
        return self._now

clock = FixedClock(datetime(2026, 12, 1, 9, 0, 0, tzinfo=timezone.utc))
service = OrderService(
    CardPaymentGateway(),
    StockTableInventory(),
    FileOrderRepository(),
    ConsoleNotifier(),
    clock,
)

result = service.place_order("alice.carter@example.invalid", [OrderLine("WIDGET", 2, 1250)])
if result.succeeded:
    print(f"Order placed at {result.order.placed_at.strftime('%Y-%m-%d %H:%M:%S')}.")
else:
    print(result.failure_reason)
