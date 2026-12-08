from orderapp import (
    CardPaymentGateway,
    ConsoleNotifier,
    FileOrderRepository,
    OrderLine,
    OrderService,
    PaymentResult,
    StockTableInventory,
    SystemClock,
)

# Builds its own order service, and makes its own choice of parts.
class CheckoutPage:
    def __init__(self):
        self._orders = OrderService(
            CardPaymentGateway(),
            StockTableInventory(),
            FileOrderRepository(),
            ConsoleNotifier(),
            SystemClock(),
        )

    def buy(self, email):
        result = self._orders.place_order(email, [OrderLine("WIDGET", 2, 1250)])
        return "Order placed." if result.succeeded else result.failure_reason

# Builds a second order service, with a different payment gateway and order repository.
class AdminPage:
    def __init__(self):
        self._orders = OrderService(
            RecordingGateway(),
            StockTableInventory(),
            MemoryOrderRepository(),
            ConsoleNotifier(),
            SystemClock(),
        )

    def buy(self, email):
        result = self._orders.place_order(email, [OrderLine("WIDGET", 2, 1250)])
        return "Order placed." if result.succeeded else result.failure_reason

# A payment gateway that approves each charge without touching a card.
class RecordingGateway:
    def charge(self, customer_email, amount_cents):
        return PaymentResult(approved=True, reference="REC-1")

# An order repository that keeps orders in a list, and writes nothing to a file.
class MemoryOrderRepository:
    def __init__(self):
        self.orders = []

    def save(self, order):
        self.orders.append(order)
        print("Order kept in memory.")

checkout = CheckoutPage()
admin = AdminPage()

print("Checkout: " + checkout.buy("alice.carter@example.invalid"))
print("Admin: " + admin.buy("alice.carter@example.invalid"))
