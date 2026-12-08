import itertools

# A counter that the whole program shares, so every ticket gets the next number.
_numbers = itertools.count(1)

# A ticket takes the next number from the shared counter.
class Ticket:
    def __init__(self):
        self.number = next(_numbers)

# A scope is one unit of work, such as one order. It gets one ticket when it is made.
class Scope:
    def __init__(self):
        self.ticket = Ticket()

# A singleton that holds a scoped object. The scope is captive: it lives as long as the storefront.
class CaptiveStorefront:
    def __init__(self, scope):
        self._scope = scope

    def buy(self, order):
        print(f"{order} is on ticket {self._scope.ticket.number}.")

# A singleton that holds nothing short-lived. Each call receives the scope for its own order.
class Storefront:
    def buy(self, scope, order):
        print(f"{order} is on ticket {scope.ticket.number}.")

# A storefront that lives for the whole program. It is given one scope when it is made, and keeps it.
print("Captive storefront:")
captive = CaptiveStorefront(Scope())
captive.buy("first order")
captive.buy("second order")

# A storefront that keeps no scope. Each order brings the scope it belongs to.
print("Storefront with a scope per order:")
store = Storefront()
store.buy(Scope(), "first order")
store.buy(Scope(), "second order")
