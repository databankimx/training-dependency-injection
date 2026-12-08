from datetime import datetime, timezone
import uuid

from orderapp import Order, OrderLine, PaymentResult, PlaceOrderResult

class CardPaymentGateway:
    def charge(self, customer_email, amount_cents):
        print(f"Charging {amount_cents} cents to {customer_email} on the live card service.")
        return PaymentResult(approved=True, reference="LIVE-1")

class StockTableInventory:
    def __init__(self):
        self._stock = {"WIDGET": 10}

    def try_reserve(self, sku, quantity):
        if self._stock.get(sku, 0) < quantity:
            return False
        self._stock[sku] -= quantity
        return True

class FileOrderRepository:
    def save(self, order):
        with open("orders.txt", "a", encoding="utf-8") as file:
            file.write(f"{order.customer_email} {order.total_cents}\n")
        print("Order saved to orders.txt.")

class ConsoleNotifier:
    def send(self, recipient, message):
        print(f"Sending a confirmation to {recipient}.")

class SystemClock:
    def utc_now(self):
        return datetime.now(timezone.utc)

class HardCodedOrderService:
    def __init__(self):
        self._payments = CardPaymentGateway()
        self._inventory = StockTableInventory()
        self._orders = FileOrderRepository()
        self._notifier = ConsoleNotifier()
        self._clock = SystemClock()

    def place_order(self, customer_email, lines):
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

# A test of the order service. It places an order and checks that the order succeeded.
service = HardCodedOrderService()
result = service.place_order("test@example.invalid", [OrderLine("WIDGET", 2, 1250)])

print("PASS" if result.succeeded else "FAIL")
