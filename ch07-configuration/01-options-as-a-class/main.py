from dataclasses import dataclass

from orderapp import (
    CardPaymentGateway,
    ConsoleNotifier,
    FileOrderRepository,
    OrderLine,
    OrderService,
    SystemClock,
)


# The settings class holds values and nothing else.
@dataclass(frozen=True)
class StoreOptions:
    starting_stock: dict[str, int]


# The stock table takes its starting stock from the options it is given.
class ConfiguredInventory:
    def __init__(self, options: StoreOptions) -> None:
        self._stock = dict(options.starting_stock)

    def try_reserve(self, sku: str, quantity: int) -> bool:
        available = self._stock.get(sku, 0)
        if available < quantity:
            return False
        self._stock[sku] = available - quantity
        return True


# The settings live in one place. Here the store starts with ten widgets.
settings = StoreOptions(starting_stock={"WIDGET": 10})

# Build the parts by hand. The settings go to the one part that needs them.
orders = OrderService(
    CardPaymentGateway(),
    ConfiguredInventory(settings),
    FileOrderRepository(),
    ConsoleNotifier(),
    SystemClock(),
)

# The first order takes nine widgets, which leaves one in the stock table.
first = orders.place_order("alice.carter@example.invalid", [OrderLine("WIDGET", 9, 1250)])
print("First order: " + ("Order placed." if first.succeeded else first.failure_reason))

# The second order asks for two widgets, and only one is left.
second = orders.place_order("alice.carter@example.invalid", [OrderLine("WIDGET", 2, 1250)])
print("Second order: " + ("Order placed." if second.succeeded else second.failure_reason))
