# Reviewing a Class Against the Checklist

This class sends invoices, and it works. The output is correct, so a quick look might pass it. Read it before you run it, and count the places where it relies on something it does not show in its constructor.

~~~examples readonly
```csharp
public sealed class InvoiceMailer
{
    private readonly SmtpMailer _mailer;

    public InvoiceMailer()
    {
        _mailer = new SmtpMailer();
        Console.WriteLine("Connected");
    }

    public void Send(string customer, int invoice) =>
        _mailer.Send(customer, $"Invoice {invoice} from {AppSettings.SenderName}");
}
```
```python
class InvoiceMailer:
    def __init__(self):
        self._mailer = SmtpMailer()
        print("Connected")

    def send(self, customer, invoice):
        self._mailer.send(customer, f"Invoice {invoice} from {SENDER_NAME}")
```
~~~

### What the class hides

The constructor takes no parts, so a reader sees nothing that the class needs. The real needs are hidden in three places.

* The constructor calls `new SmtpMailer()`. The class chooses its own concrete mailer, so no caller can give it a different one. This breaks the rule from chapter 2 about passing parts in.
* The constructor writes `Connected`. Building the object does work, so a test that only wants an object also gets that output. This breaks the rule that construction should only store its parts.
* The `Send` method reads `AppSettings.SenderName`, a global. Any code can change that value, and a test cannot give the class another sender name without changing the global. This is the hidden input that chapter 7 moved into the container.

### Run it

Press Run in the runner. The output shows what the class does, and it is correct:

~~~text
Connected
Sent to alice: Invoice 42 from Shop
~~~

The Python output is the same.

> **Aside: correct output is not a passing review.** The output above is right, and the class still hides three needs. A review asks whether the class can be changed, tested, and reused, not only whether it runs once.

> **Common mistake.** Judging a class by its output alone. A class with hidden inputs can produce the right result on the day it is written, and then fail on the day someone changes a global, adds a second caller, or tries to test it.

---
