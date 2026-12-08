"""The order service. It receives everything it needs through its constructor and creates none of it."""

import uuid

from .models import Order, OrderLine, PlaceOrderResult
from .ports import Clock, Inventory, Notifier, OrderRepository, PaymentGateway


class OrderService:
    """Places orders.

    Stock reserved before a later line fails is not released in this version. A later
    chapter is the place to add that, if the application needs it.
    """

    def __init__(
        self,
        payments: PaymentGateway,
        inventory: Inventory,
        orders: OrderRepository,
        notifier: Notifier,
        clock: Clock,
    ) -> None:
        """Create an order service from the five things it depends on."""
        self._payments = payments
        self._inventory = inventory
        self._orders = orders
        self._notifier = notifier
        self._clock = clock

    def place_order(self, customer_email: str, lines: list[OrderLine] | tuple[OrderLine, ...]) -> PlaceOrderResult:
        """Place an order: reserve the stock, charge the customer, save the order, and send a confirmation."""
        if not customer_email or not customer_email.strip():
            raise ValueError("customer_email must not be blank")

        if len(lines) == 0:
            return PlaceOrderResult.failure("An order needs at least one line.")

        for line in lines:
            if not self._inventory.try_reserve(line.sku, line.quantity):
                return PlaceOrderResult.failure(f"Not enough stock for {line.sku}.")

        total_cents = sum(line.quantity * line.unit_price_cents for line in lines)
        payment = self._payments.charge(customer_email, total_cents)
        if not payment.approved:
            return PlaceOrderResult.failure("The payment was declined.")

        order = Order(
            id=uuid.uuid4().hex,
            customer_email=customer_email,
            lines=tuple(lines),
            placed_at=self._clock.utc_now(),
        )

        self._orders.save(order)
        self._notifier.send(customer_email, f"Thanks for your order {order.id}.")

        return PlaceOrderResult.success(order)
