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

# A payment gateway that declines every charge. It has the same method as the real one.
class DecliningGateway:
    def charge(self, customer_email, amount_cents):
        return PaymentResult(approved=False, reference="DECLINED-1")

service = OrderService(
    DecliningGateway(),
    StockTableInventory(),
    FileOrderRepository(),
    ConsoleNotifier(),
    SystemClock(),
)

result = service.place_order("alice.carter@example.invalid", [OrderLine("WIDGET", 2, 1250)])
print("Order placed." if result.succeeded else result.failure_reason)
