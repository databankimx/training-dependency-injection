from dataclasses import dataclass


# The settings class holds values and nothing else.
@dataclass(frozen=True)
class StoreOptions:
    starting_stock: dict[str, int]


# The stock table checks its starting stock before it copies it.
class ConfiguredInventory:
    def __init__(self, options: StoreOptions) -> None:
        for sku, count in options.starting_stock.items():
            if count < 0:
                raise ValueError(f"Starting stock for {sku} cannot be negative.")
        self._stock = dict(options.starting_stock)


# Good settings: the constructor accepts them.
good = StoreOptions(starting_stock={"WIDGET": 10})
ConfiguredInventory(good)
print("Good settings accepted.")

# Bad settings: the constructor refuses them before the stock table exists.
bad = StoreOptions(starting_stock={"WIDGET": -1})
try:
    ConfiguredInventory(bad)
    print("Bad settings accepted.")
except ValueError as error:
    print("Refused: " + str(error))
