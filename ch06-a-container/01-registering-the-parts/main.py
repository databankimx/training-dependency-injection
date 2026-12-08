import inspect
from typing import get_type_hints

from orderapp import (
    CardPaymentGateway,
    Clock,
    ConsoleNotifier,
    FileOrderRepository,
    Inventory,
    Notifier,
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

# Each registration says: when someone asks for this contract, build this class, with this lifetime.
container = MiniContainer()
container.add_transient(PaymentGateway, CardPaymentGateway)
container.add_singleton(Inventory, StockTableInventory)
container.add_singleton(OrderRepository, FileOrderRepository)
container.add_transient(Notifier, ConsoleNotifier)
container.add_singleton(Clock, SystemClock)
container.add_transient(OrderService)

print(f"Registered {container.count()} services.")
