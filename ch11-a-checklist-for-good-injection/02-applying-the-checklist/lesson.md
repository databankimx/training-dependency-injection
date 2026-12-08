# Applying the Checklist

Now change the class from the last step, one rule at a time, and check each change against the checklist. The behaviour must stay the same, so the real run prints the same two lines as before.

### Each rule, and its change

* **Parts through the constructor.** The class asks for an `IMailer`, an interface it owns, instead of building an `SmtpMailer` itself. The composition root chooses the real mailer, and a test can choose a fake.
* **No global settings.** The sender name arrives as a constructor parameter. The global `AppSettings` class is gone, so the class's behaviour is visible in its signature.
* **Construction only stores.** The constructor copies its two parts into fields and does nothing else. The line that prints `Connected` moves to the composition root, which is the one place that connects.

~~~examples readonly
```csharp
public interface IMailer
{
    void Send(string to, string body);
}

// The constructor only stores its parts. Nothing is read, connected, or written here.
public sealed class InvoiceMailer
{
    private readonly IMailer _mailer;
    private readonly string _senderName;

    public InvoiceMailer(IMailer mailer, string senderName)
    {
        _mailer = mailer;
        _senderName = senderName;
    }

    public void Send(string customer, int invoice) =>
        _mailer.Send(customer, $"Invoice {invoice} from {_senderName}");
}
```
```python
class Mailer(Protocol):
    def send(self, to: str, body: str) -> None: ...


class InvoiceMailer:
    def __init__(self, mailer: Mailer, sender_name: str) -> None:
        self._mailer = mailer
        self._sender_name = sender_name

    def send(self, customer: str, invoice: int) -> None:
        self._mailer.send(customer, f"Invoice {invoice} from {self._sender_name}")
```
~~~

### The composition root

The program builds the parts in one place. The real run uses the real mailer, and the test uses a fake built the same way.

~~~examples readonly
```csharp
Console.WriteLine("Connected");
var mailer = new InvoiceMailer(new SmtpMailer(), "Shop");
mailer.Send("alice", 42);

var fake = new FakeMailer();
new InvoiceMailer(fake, "Test Shop").Send("bob", 7);
Console.WriteLine($"Test sees {fake.Sent.Count} message(s): {fake.Sent[0]}");
```
```python
print("Connected")
mailer = InvoiceMailer(SmtpMailer(), "Shop")
mailer.send("alice", 42)

fake = FakeMailer()
InvoiceMailer(fake, "Test Shop").send("bob", 7)
print(f"Test sees {len(fake.sent)} message(s): {fake.sent[0]}")
```
~~~

The fake records each message in a list. The test checks the list, not the console, so the test does not depend on what the real mailer prints.

### Run it

Press Run in the runner. The output has the same two lines as before, followed by the result of the test:

~~~text
Connected
Sent to alice: Invoice 42 from Shop
Test sees 1 message(s): bob: Invoice 7 from Test Shop
~~~

The Python output is the same.

> **Aside: the test ran without a change to the class.** The class did not know it was being tested. The only change was the constructor, which now takes the mailer it needs.

> **Common mistake.** Adding an interface for every class to satisfy the checklist. Give an abstraction to a part that has a second implementation, or that you need to replace in a test. A class with one implementation and no reason to replace it does not need an interface.

---
