import inspect
from dataclasses import dataclass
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


# The small container from the last chapter, with one addition: add_instance.
class MiniContainer:
    def __init__(self):
        self._registrations = {}
        self._singletons = {}

    def add_transient(self, contract, implementation=None):
        self._registrations[contract] = (implementation or contract, "transient")

    def add_singleton(self, contract, implementation=None):
        self._registrations[contract] = (implementation or contract, "singleton")

    def add_instance(self, contract, instance):
        # Register a value that already exists. Every time it is asked for, the container returns it.
        self._registrations[contract] = (lambda: instance, "singleton")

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


# Register everything for one store, and ask the container for the order service.
def build_order_service(starting_widgets: int) -> OrderService:
    container = MiniContainer()
    container.add_instance(StoreOptions, StoreOptions(starting_stock={"WIDGET": starting_widgets}))
    container.add_singleton(Inventory, ConfiguredInventory)
    container.add_singleton(OrderRepository, FileOrderRepository)
    container.add_transient(PaymentGateway, CardPaymentGateway)
    container.add_transient(Notifier, ConsoleNotifier)
    container.add_singleton(Clock, SystemClock)
    container.add_transient(OrderService)
    return container.resolve(OrderService)


# Two stores, built from the same registrations. Only the setting differs.
ten_widgets = build_order_service(10)
four_widgets = build_order_service(4)

# The first order takes nine widgets from a store that has ten.
first = ten_widgets.place_order("alice.carter@example.invalid", [OrderLine("WIDGET", 9, 1250)])
print("Ten in stock, nine ordered: " + ("Order placed." if first.succeeded else first.failure_reason))

# The same order against a store that has four is refused before any charge.
second = four_widgets.place_order("alice.carter@example.invalid", [OrderLine("WIDGET", 9, 1250)])
print("Four in stock, nine ordered: " + ("Order placed." if second.succeeded else second.failure_reason))
