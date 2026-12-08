import logging
import sys

from orderapp import (
    CardPaymentGateway,
    ConsoleNotifier,
    FileOrderRepository,
    OrderLine,
    OrderService,
    StockTableInventory,
    SystemClock,
)


# A payment gateway that logs before and after the real one.
class LoggingPaymentGateway:
    def __init__(self, inner, log: logging.Logger) -> None:
        self._inner = inner
        self._log = log

    def charge(self, customer_email: str, amount_cents: int):
        self._log.info("Charging %d cents to %s", amount_cents, customer_email)
        result = self._inner.charge(customer_email, amount_cents)
        self._log.info("Charge approved: %s", result.approved)
        return result


# The composition root configures logging once: the level, the format, and where the messages go.
logging.basicConfig(level=logging.INFO, format="%(levelname)s %(message)s", stream=sys.stdout)
log = logging.getLogger("orders")

# The order service receives a gateway that logs. It does not know the decorator exists.
orders = OrderService(
    LoggingPaymentGateway(CardPaymentGateway(), log),
    StockTableInventory(),
    FileOrderRepository(),
    ConsoleNotifier(),
    SystemClock(),
)

result = orders.place_order("alice.carter@example.invalid", [OrderLine("WIDGET", 2, 1250)])
log.info("Order result: %s", result.succeeded)
