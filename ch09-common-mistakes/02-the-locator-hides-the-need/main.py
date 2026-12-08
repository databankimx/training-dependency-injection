from orderapp import (
    CardPaymentGateway,
    ConsoleNotifier,
    FileOrderRepository,
    OrderLine,
    OrderService,
    StockTableInventory,
    SystemClock,
)


# The locator, as in the last step.
class ServiceLocator:
    _services: dict = {}

    @classmethod
    def register(cls, contract, service) -> None:
        cls._services[contract] = service

    @classmethod
    def get(cls, contract):
        if contract not in cls._services:
            raise LookupError(f"No service is registered for {contract.__name__}.")
        return cls._services[contract]


# The page with a hidden need. Its constructor is empty.
class LocatorCheckoutPage:
    def buy(self, email: str, line: OrderLine):
        return ServiceLocator.get(OrderService).place_order(email, [line])


# The page with a visible need. It cannot be created without an order service.
class CheckoutPage:
    def __init__(self, orders: OrderService) -> None:
        self._orders = orders

    def buy(self, email: str, line: OrderLine):
        return self._orders.place_order(email, [line])


# Nothing is registered in the locator. The page builds without complaint, and the buy fails.
try:
    LocatorCheckoutPage().buy("alice.carter@example.invalid", OrderLine("WIDGET", 2, 1250))
except LookupError as error:
    print("Before: " + str(error))

# The fix: the composition root builds the order service and passes it to the page.
orders = OrderService(
    CardPaymentGateway(),
    StockTableInventory(),
    FileOrderRepository(),
    ConsoleNotifier(),
    SystemClock(),
)
page = CheckoutPage(orders)
result = page.buy("alice.carter@example.invalid", OrderLine("WIDGET", 2, 1250))
print("After: " + ("Order placed." if result.succeeded else result.failure_reason))
