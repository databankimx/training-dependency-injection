# A Gateway That Records

The payment gateway contract says what a gateway must be able to do: take a charge and answer whether it was approved. Nothing in the contract says the gateway has to talk to a card service. In this step you write a gateway that does not charge anyone. It records each charge in a list, approves it, and leaves the list for the program to read.

The whole program is in the Source tab, in C# and in Python, and you can run it there. The lesson breaks the code into pieces.

### The recording gateway

The class has a list of charges, and each call to `Charge` adds one line to it. It has the same method as the real gateway, with the same parameters and the same return type, so it fits the same slot.

~~~examples readonly
```csharp
internal sealed class RecordingGateway : IPaymentGateway
{
    public List<string> Charges { get; } = new();

    public PaymentResult Charge(string customerEmail, long amountCents)
    {
        Charges.Add($"{customerEmail} {amountCents} cents");
        return new PaymentResult(true, "REC-1");
    }
}
```
```python
class RecordingGateway:
    def __init__(self):
        self.charges = []

    def charge(self, customer_email, amount_cents):
        self.charges.append(f"{customer_email} {amount_cents} cents")
        return PaymentResult(approved=True, reference="REC-1")
```
~~~

The C# class says it implements `IPaymentGateway`, so the compiler checks its shape. The Python class names nothing. It has the method, so it fits. This is the same difference you saw between an interface and a protocol in the last step.

### Giving the service the recording gateway

The gateway is created first and kept in a variable, so the program can read its list afterward. The service receives it in the first position, where the payment gateway goes.

~~~examples readonly
```csharp
var gateway = new RecordingGateway();
var service = new OrderService(
    gateway,
    new StockTableInventory(),
    new FileOrderRepository(),
    new ConsoleNotifier(),
    new SystemClock());
```
```python
gateway = RecordingGateway()
service = OrderService(
    gateway,
    StockTableInventory(),
    FileOrderRepository(),
    ConsoleNotifier(),
    SystemClock(),
)
```
~~~

### Placing the order and reading the record

The order is placed as before. Then the program reads the list the gateway kept, and prints each charge.

~~~examples readonly
```csharp
var result = service.PlaceOrder(
    "alice.carter@example.invalid",
    new[] { new OrderLine("WIDGET", 2, 1250) });

Console.WriteLine(result.Succeeded ? "Order placed." : result.FailureReason);

foreach (var charge in gateway.Charges)
{
    Console.WriteLine($"Recorded charge: {charge}");
}
```
```python
result = service.place_order("alice.carter@example.invalid", [OrderLine("WIDGET", 2, 1250)])
print("Order placed." if result.succeeded else result.failure_reason)

for charge in gateway.charges:
    print(f"Recorded charge: {charge}")
```
~~~

Run the whole program from the Source tab, and the output lists the charge the gateway recorded:

~~~text
Order saved to orders.txt.
Sending a confirmation to alice.carter@example.invalid.
Order placed.
Recorded charge: alice.carter@example.invalid 2500 cents
~~~

No card was charged, and no "Charging" line was printed, because the recording gateway never reaches a card service. The service still ran every step in the same order, and it still took the charge's approval as its answer.

## What changed, and what did not

The service is the same class it was in the last two steps. It asked the gateway for a charge, received an approval, and went on. It did not learn that this gateway keeps a list. The only new code is the gateway, and the one line that passes it in.

> **Aside: a fitting class can do more than the contract asks.** The contract asks for a charge and an answer. The recording gateway does both, and it also keeps a record. The service never reads that record, so it does not matter to the service. The program reads it, because the program kept the variable.

> **Common mistake.** Making the service depend on `RecordingGateway` by name, so that it no longer accepts any other gateway. The service should ask for the contract, and the program that creates the service decides which class fills it.

---
