import logging
import sys

from orderapp import (
    CardPaymentGateway,
    FileOrderRepository,
    OrderLine,
    OrderService,
    StockTableInventory,
    SystemClock,
)


# A notifier that always fails, as a mail server that does not answer would.
class BrokenNotifier:
    def send(self, recipient: str, message: str) -> None:
        raise RuntimeError("The mail server did not answer.")


# A notifier decorator that logs a failed send at Error, and keeps the order.
class LoggingNotifier:
    def __init__(self, inner, log: logging.Logger) -> None:
        self._inner = inner
        self._log = log

    def send(self, recipient: str, message: str) -> None:
        try:
            self._inner.send(recipient, message)
        except Exception as error:
            self._log.error("Could not send the confirmation to %s: %s", recipient, error)


# The composition root configures logging once.
logging.basicConfig(level=logging.INFO, format="%(levelname)s %(message)s", stream=sys.stdout)
log = logging.getLogger("orders")

# The notifier fails. The decorator logs the failure and keeps the order, which is saved and charged.
orders = OrderService(
    CardPaymentGateway(),
    StockTableInventory(),
    FileOrderRepository(),
    LoggingNotifier(BrokenNotifier(), log),
    SystemClock(),
)

result = orders.place_order("alice.carter@example.invalid", [OrderLine("WIDGET", 2, 1250)])
log.info("Order result: %s", result.succeeded)
