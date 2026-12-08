# Before: a class that breaks several of the rules from earlier chapters. Read it, then run it.

SENDER_NAME = "Shop"  # a global setting that any code can change


class SmtpMailer:
    def send(self, to, body):
        print(f"Sent to {to}: {body}")


class InvoiceMailer:
    def __init__(self):
        self._mailer = SmtpMailer()  # picks its own concrete mailer
        print("Connected")           # work done in the constructor

    def send(self, customer, invoice):
        self._mailer.send(customer, f"Invoice {invoice} from {SENDER_NAME}")  # reads the global


mailer = InvoiceMailer()
mailer.send("alice", 42)
