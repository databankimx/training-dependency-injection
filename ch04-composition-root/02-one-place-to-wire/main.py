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

# The composition root: the one place that builds the order service and chooses its parts.
# The caller chooses the payment gateway and the order repository, because those are the parts that differ.
def create_order_service(payments, orders):
    return OrderService(
        payments,
        StockTableInventory(),
        orders,
        ConsoleNotifier(),
        SystemClock(),
    )

# Receives its order service. It does not build one.
class CheckoutPage:
    def __init__(self, orders):
        self._orders = orders

    def buy(self, email):
        result = self._orders.place_order(email, [OrderLine("WIDGET", 2, 1250)])
        return "Order placed." if result.succeeded else result.failure_reason

# Receives its order service. It does not build one.
class AdminPage:
    def __init__(self, orders):
        self._orders = orders

    def buy(self, email):
        result = self._orders.place_order(email, [OrderLine("WIDGET", 2, 1250)])
        return "Order placed." if result.succeeded else result.failure_reason

checkout = CheckoutPage(create_order_service(CardPaymentGateway(), FileOrderRepository()))
admin = AdminPage(create_order_service(RecordingGateway(), MemoryOrderRepository()))

print("Checkout: " + checkout.buy("alice.carter@example.invalid"))
print("Admin: " + admin.buy("alice.carter@example.invalid"))
