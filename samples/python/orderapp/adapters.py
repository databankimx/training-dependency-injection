"""The production versions of the order application's parts.

Each class here fits one of the protocols in ports.py. Each one is simple on purpose, so
the tutorial can show what the parts do without a real payment service or database.
"""

from datetime import datetime, timezone

from .models import Order, PaymentResult


class CardPaymentGateway:
    """A payment gateway that prints each charge and approves it. A real one would call a payment service."""

    def charge(self, customer_email: str, amount_cents: int) -> PaymentResult:
        """Print the charge and approve it."""
        print(f"Charging {amount_cents} cents to {customer_email} on the live card service.")
        return PaymentResult(approved=True, reference="LIVE-1")


class StockTableInventory:
    """Keeps stock in a table in memory. It starts with ten of each product."""

    def __init__(self) -> None:
        self._stock = {"WIDGET": 10}

    def try_reserve(self, sku: str, quantity: int) -> bool:
        """Reserve a quantity of one product, if there is enough."""
        if self._stock.get(sku, 0) < quantity:
            return False
        self._stock[sku] -= quantity
        return True


class FileOrderRepository:
    """Saves each order as a line in orders.txt, in the folder the application runs from."""

    def save(self, order: Order) -> None:
        """Append the order to orders.txt."""
        with open("orders.txt", "a", encoding="utf-8") as file:
            file.write(f"{order.customer_email} {order.total_cents}\n")
        print("Order saved to orders.txt.")


class ConsoleNotifier:
    """Sends each message by printing a note to the console."""

    def send(self, recipient: str, message: str) -> None:
        """Print a note that the confirmation was sent. The message itself is not printed, to keep the output short."""
        print(f"Sending a confirmation to {recipient}.")


class SystemClock:
    """Reads the time from the computer's clock."""

    def utc_now(self) -> datetime:
        """Return the current time, in UTC, from the computer's clock."""
        return datetime.now(timezone.utc)
