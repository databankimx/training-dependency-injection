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

# Transient: a new ticket every time one is asked for.
print("Transient: " + " ".join(str(Ticket().number) for _ in range(3)))

# Singleton: one ticket, made once, shared by the whole program.
shared = Ticket()
print("Singleton: " + " ".join(str(shared.number) for _ in range(3)))

# Scoped: one ticket per scope. Each scope shares its ticket, and the next scope gets a new one.
first = Scope()
print("Scoped, first scope: " + " ".join(str(first.ticket.number) for _ in range(2)))
second = Scope()
print("Scoped, second scope: " + " ".join(str(second.ticket.number) for _ in range(2)))
