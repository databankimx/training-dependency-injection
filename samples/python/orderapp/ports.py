"""The interfaces the order service depends on.

In Python these are protocols. A protocol lists what something can do, and any class
with those methods fits, with no inheritance needed.
"""

from datetime import datetime
from typing import Protocol

from .models import Order, PaymentResult


class PaymentGateway(Protocol):
    """Charges a customer's card."""

    def charge(self, customer_email: str, amount_cents: int) -> PaymentResult:
        """Charge the customer an amount, in cents, and return whether it was approved."""
        ...


class Inventory(Protocol):
    """Reserves stock for an order."""

    def try_reserve(self, sku: str, quantity: int) -> bool:
        """Reserve a quantity of one product. Return False if there is not enough."""
        ...


class OrderRepository(Protocol):
    """Keeps placed orders."""

    def save(self, order: Order) -> None:
        """Save an order that has been placed."""
        ...


class Notifier(Protocol):
    """Sends a message to a customer."""

    def send(self, recipient: str, message: str) -> None:
        """Send a message to an address."""
        ...


class Clock(Protocol):
    """Tells the time. Keeping the clock behind a protocol lets a test choose the time."""

    def utc_now(self) -> datetime:
        """Return the current time, in UTC."""
        ...
