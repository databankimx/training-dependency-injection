from orderapp import (
    CardPaymentGateway,
    ConsoleNotifier,
    FileOrderRepository,
    OrderLine,
    OrderService,
    StockTableInventory,
    SystemClock,
)


# The locator: a shared place for registrations, which any class can reach.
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


# The page that asks the locator. Its constructor is empty, and the need is hidden in buy.
class CheckoutPage:
    def buy(self, email: str, line: OrderLine):
        return ServiceLocator.get(OrderService).place_order(email, [line])


# The composition root registers one order service in the locator, at startup.
ServiceLocator.register(OrderService, OrderService(
    CardPaymentGateway(),
    StockTableInventory(),
    FileOrderRepository(),
    ConsoleNotifier(),
    SystemClock(),
))

# The checkout page asks the locator for what it needs. Its constructor says nothing about that.
page = CheckoutPage()
result = page.buy("alice.carter@example.invalid", OrderLine("WIDGET", 2, 1250))
print("Bought: " + ("Order placed." if result.succeeded else result.failure_reason))
