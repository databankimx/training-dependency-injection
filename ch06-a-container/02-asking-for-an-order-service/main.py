import inspect
from typing import get_type_hints

from orderapp import (
    CardPaymentGateway,
    Clock,
    ConsoleNotifier,
    FileOrderRepository,
    Inventory,
    Notifier,
    OrderLine,
    OrderRepository,
    OrderService,
    PaymentGateway,
    StockTableInventory,
    SystemClock,
)

# A small container. Each registration maps a contract to a class, with a lifetime.
# To build a class, it reads the constructor's parameters and builds each one the same way.
class MiniContainer:
    def __init__(self):
        self._registrations = {}
        self._singletons = {}

    def add_transient(self, contract, implementation=None):
        self._registrations[contract] = (implementation or contract, "transient")

    def add_singleton(self, contract, implementation=None):
        self._registrations[contract] = (implementation or contract, "singleton")

    def count(self):
        return len(self._registrations)

    def resolve(self, contract):
        implementation, lifetime = self._registrations[contract]
        if lifetime == "singleton":
            if contract not in self._singletons:
                self._singletons[contract] = self._build(implementation)
            return self._singletons[contract]
        return self._build(implementation)

    def _build(self, implementation):
        parameters = inspect.signature(implementation).parameters
        if not parameters:
            return implementation()
        hints = get_type_hints(implementation.__init__)
        arguments = {name: self.resolve(hints[name]) for name in parameters}
        return implementation(**arguments)

container = MiniContainer()
container.add_transient(PaymentGateway, CardPaymentGateway)
container.add_singleton(Inventory, StockTableInventory)
container.add_singleton(OrderRepository, FileOrderRepository)
container.add_transient(Notifier, ConsoleNotifier)
container.add_singleton(Clock, SystemClock)
container.add_transient(OrderService)

# Ask the container for an order service. It builds the whole graph of parts behind it.
orders = container.resolve(OrderService)

# The first order takes nine widgets, which leaves one in the shared stock table.
first = orders.place_order("alice.carter@example.invalid", [OrderLine("WIDGET", 9, 1250)])
print("First order: " + ("Order placed." if first.succeeded else first.failure_reason))

# The second order asks for two widgets. The stock table is a singleton, so it still holds only one.
second = orders.place_order("alice.carter@example.invalid", [OrderLine("WIDGET", 2, 1250)])
print("Second order: " + ("Order placed." if second.succeeded else second.failure_reason))
