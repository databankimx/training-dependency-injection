"""The data the order application works with."""

from dataclasses import dataclass
from datetime import datetime


@dataclass(frozen=True)
class OrderLine:
    """One line on an order: a stock keeping unit (SKU), a quantity, and a unit price in cents."""

    sku: str
    quantity: int
    unit_price_cents: int


@dataclass(frozen=True)
class Order:
    """A placed order, with the time it was placed."""

    id: str
    customer_email: str
    lines: tuple[OrderLine, ...]
    placed_at: datetime

    @property
    def total_cents(self) -> int:
        """The total of all lines, in cents. Tax is not part of this sample."""
        return sum(line.quantity * line.unit_price_cents for line in self.lines)


@dataclass(frozen=True)
class PaymentResult:
    """The answer from a payment gateway: whether the charge was approved, and a reference for it."""

    approved: bool
    reference: str


@dataclass(frozen=True)
class PlaceOrderResult:
    """The outcome of placing an order. Either the order was placed, or the reason it was not."""

    succeeded: bool
    order: Order | None = None
    failure_reason: str | None = None

    @classmethod
    def success(cls, order: Order) -> "PlaceOrderResult":
        """Create a result for an order that was placed."""
        return cls(succeeded=True, order=order)

    @classmethod
    def failure(cls, reason: str) -> "PlaceOrderResult":
        """Create a result for an order that was not placed."""
        return cls(succeeded=False, failure_reason=reason)
