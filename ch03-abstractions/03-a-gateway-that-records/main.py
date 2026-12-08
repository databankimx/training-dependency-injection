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

# A payment gateway that records each charge and approves it, without touching a card.
class RecordingGateway:
    def __init__(self):
        self.charges = []

    def charge(self, customer_email, amount_cents):
        self.charges.append(f"{customer_email} {amount_cents} cents")
        return PaymentResult(approved=True, reference="REC-1")

gateway = RecordingGateway()
service = OrderService(
    gateway,
    StockTableInventory(),
    FileOrderRepository(),
    ConsoleNotifier(),
    SystemClock(),
)

result = service.place_order("alice.carter@example.invalid", [OrderLine("WIDGET", 2, 1250)])
print("Order placed." if result.succeeded else result.failure_reason)

for charge in gateway.charges:
    print(f"Recorded charge: {charge}")
