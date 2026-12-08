import inspect
from typing import get_type_hints


# A small container, as in chapter 6, with transient registrations only. It has no check for cycles.
class MiniContainer:
    def __init__(self):
        self._registrations = {}

    def add_transient(self, contract, implementation=None):
        self._registrations[contract] = implementation or contract

    def resolve(self, contract):
        return self._build(self._registrations[contract])

    def _build(self, implementation):
        parameters = inspect.signature(implementation).parameters
        if not parameters:
            return implementation()
        hints = get_type_hints(implementation.__init__)
        arguments = {name: self.resolve(hints[name]) for name in parameters}
        return implementation(**arguments)


# Pricing needs Discounts before it can be built.
class Pricing:
    def __init__(self, discounts: "Discounts") -> None:
        self._discounts = discounts

    def price_cents(self, base_cents: int) -> int:
        return base_cents - self._discounts.discount_cents(base_cents)


# Discounts needs Pricing before it can be built. Each waits for the other.
class Discounts:
    def __init__(self, pricing: "Pricing") -> None:
        self._pricing = pricing

    def discount_cents(self, base_cents: int) -> int:
        return base_cents // 10


container = MiniContainer()
container.add_transient(Pricing)
container.add_transient(Discounts)

try:
    container.resolve(Pricing)
    print("Built pricing.")
except RecursionError:
    print("Refused: the small container kept asking for the same class until Python stopped it.")
