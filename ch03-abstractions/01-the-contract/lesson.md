# The Contract

In the last chapter, the order service took its parts through its constructor, and you swapped one of them. The swap worked because the service does not ask for a payment gateway by its class name. It asks for anything that can do a payment gateway's job. The list of what something can do is called a contract. In C# the contract is an interface. In Python it is a protocol.

This step reads two of the contracts from the order application. Nothing runs here. You are reading the shape that the parts must have.

### The payment gateway contract

The interface names one method, `Charge`. It lists the inputs, a customer's email and an amount in cents, and the output, a `PaymentResult`. It does not say how the charge is made.

~~~examples readonly
```csharp
public interface IPaymentGateway
{
    PaymentResult Charge(string customerEmail, long amountCents);
}
```
```python
class PaymentGateway(Protocol):
    def charge(self, customer_email: str, amount_cents: int) -> PaymentResult: ...
```
~~~

The real gateway fits this list. So does the declining gateway from the last chapter, and so would any gateway you write later. The protocol does the same job in Python. A class does not have to name the protocol to fit it. Any class with a `charge` method that takes these arguments and returns a `PaymentResult` fits. A type checker such as mypy can check that for you, but the program itself does not require the class to say so.

### The clock contract

The clock is the second contract. In C# it is a property, and in Python it is a method. The difference is only in how each language is written. Both say the same thing: ask me for the current time in UTC, and I will answer.

~~~examples readonly
```csharp
public interface IClock
{
    DateTimeOffset UtcNow { get; }
}
```
```python
class Clock(Protocol):
    def utc_now(self) -> datetime: ...
```
~~~

The clock is the dependency whose answer changes every time you ask it. That makes it the easiest one to replace. A demo or a test that needs the same time every run does not need the real clock. It needs any class that can answer the question.

### What fitting a contract looks like

A class fits a contract when it has the members the contract lists, with the same parameters and return types. In C# the class says so after a colon, and the compiler checks the members. In Python the class only needs the method. Here is a class that fits the clock's contract. It always reports the same time.

~~~examples readonly
```csharp
internal sealed class FixedClock : IClock
{
    public DateTimeOffset UtcNow => new DateTimeOffset(2026, 12, 1, 9, 0, 0, TimeSpan.Zero);
}
```
```python
class FixedClock:
    def utc_now(self):
        return datetime(2026, 12, 1, 9, 0, 0, tzinfo=timezone.utc)
```
~~~

The next step runs this class inside the order service, so you can see the order use it.

> **Aside: a contract is a promise about shape, not about behavior.** An interface says that a method exists and what it takes and returns. It says nothing about whether the method is fast, correct, or honest. A class can fit the shape and still be a poor choice. That is why the contract is only half of the decision.

> **Common mistake.** Thinking an interface or protocol is an extra layer you add for its own sake. It exists so that the service can name what it needs without naming a class. If the service only ever uses one class, the interface adds little. It starts paying off when a second class can take the same place.

---
