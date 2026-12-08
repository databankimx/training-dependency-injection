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


# The level is set here, once. Debug messages are below it, so they are not written.
logging.basicConfig(level=logging.INFO, format="%(levelname)s %(message)s", stream=sys.stdout)
log = logging.getLogger("orders")

orders = OrderService(
    LoggingPaymentGateway(CardPaymentGateway(), log),
    StockTableInventory(),
    FileOrderRepository(),
    ConsoleNotifier(),
    SystemClock(),
)

customer = "alice.carter@example.invalid"

# A Debug message. The minimum level drops it.
log.debug("Starting the order run for %s", customer)

# A success is written at Info, with the total as a named value.
first = orders.place_order(customer, [OrderLine("WIDGET", 9, 1250)])
if first.succeeded:
    log.info("Order placed for %s: %d cents", customer, first.order.total_cents)

# A refusal is written at Warning. The program handled it correctly, so it is not an error.
second = orders.place_order(customer, [OrderLine("WIDGET", 2, 1250)])
if not second.succeeded:
    log.warning("Order refused: %s", second.failure_reason)
