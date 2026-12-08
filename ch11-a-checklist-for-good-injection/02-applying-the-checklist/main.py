# After: the same invoice mailer, changed until it passes the checklist. The output of the real run is the same as before.

from typing import Protocol


class Mailer(Protocol):
    def send(self, to: str, body: str) -> None: ...


class SmtpMailer:
    def send(self, to: str, body: str) -> None:
        print(f"Sent to {to}: {body}")


# The constructor only stores its parts. Nothing is read, connected, or written here.
class InvoiceMailer:
    def __init__(self, mailer: Mailer, sender_name: str) -> None:
        self._mailer = mailer
        self._sender_name = sender_name

    def send(self, customer: str, invoice: int) -> None:
        self._mailer.send(customer, f"Invoice {invoice} from {self._sender_name}")


# A fake mailer records what it was asked to send, so a test can check it.
class FakeMailer:
    def __init__(self) -> None:
        self.sent: list[str] = []

    def send(self, to: str, body: str) -> None:
        self.sent.append(f"{to}: {body}")


# Composition root: the one place that builds the parts, and the one place that connects.
print("Connected")
mailer = InvoiceMailer(SmtpMailer(), "Shop")
mailer.send("alice", 42)

# A test of the same class, with a fake in place of the real mailer.
fake = FakeMailer()
InvoiceMailer(fake, "Test Shop").send("bob", 7)
print(f"Test sees {len(fake.sent)} message(s): {fake.sent[0]}")
