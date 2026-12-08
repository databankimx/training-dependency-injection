# The Locator Hides the Need

The last step's page worked, because the program registered an order service before it used the page. This step shows what happens when that registration is missing. Nothing fails when the page is built, because its constructor asks for nothing. The failure appears only when someone clicks Buy, and it can appear in a different part of the program from the one that forgot the registration.

Then the step shows the fix. The page takes its order service through its constructor, so the composition root must supply one before the page can exist. The mistake is caught where the page is built, not where it is used.

The whole program is in the Source tab, in C# and in Python. The lesson breaks the code into pieces.

### The page with the locator, once more

This is the page from the last step, renamed so both versions can sit in one program. Its constructor is still empty.

~~~examples readonly
```csharp
public sealed class LocatorCheckoutPage
{
    public PlaceOrderResult Buy(string email, OrderLine line) =>
        Locator.Get<OrderService>().PlaceOrder(email, new[] { line });
}
```
```python
class LocatorCheckoutPage:
    def buy(self, email: str, line: OrderLine):
        return ServiceLocator.get(OrderService).place_order(email, [line])
```
~~~

### Using it with nothing registered

The program creates the page and asks it to buy. The page builds without complaint. The buy fails, and the error names the missing service. The error is the first sign of the hidden need.

~~~examples readonly
```csharp
var locatorPage = new LocatorCheckoutPage();
try
{
    locatorPage.Buy("alice.carter@example.invalid", new OrderLine("WIDGET", 2, 1250));
}
catch (InvalidOperationException error)
{
    Console.WriteLine("Before: " + error.Message);
}
```
```python
try:
    LocatorCheckoutPage().buy("alice.carter@example.invalid", OrderLine("WIDGET", 2, 1250))
except LookupError as error:
    print("Before: " + str(error))
```
~~~

### The page with a constructor

The fixed page names its need in its constructor. A page cannot be created without an order service, so the problem shows up where the page is built, in the composition root, and not later when someone clicks Buy.

~~~examples readonly
```csharp
public sealed class CheckoutPage
{
    private readonly OrderService _orders;

    public CheckoutPage(OrderService orders) => _orders = orders;

    public PlaceOrderResult Buy(string email, OrderLine line) =>
        _orders.PlaceOrder(email, new[] { line });
}
```
```python
class CheckoutPage:
    def __init__(self, orders: OrderService) -> None:
        self._orders = orders

    def buy(self, email: str, line: OrderLine):
        return self._orders.place_order(email, [line])
```
~~~

### Building the parts and buying

The composition root builds the order service from the library's real parts, passes it to the page, and buys two widgets.

~~~examples readonly
```csharp
var orders = new OrderService(
    new CardPaymentGateway(),
    new StockTableInventory(),
    new FileOrderRepository(),
    new ConsoleNotifier(),
    new SystemClock());
var page = new CheckoutPage(orders);
var result = page.Buy("alice.carter@example.invalid", new OrderLine("WIDGET", 2, 1250));
Console.WriteLine("After: " + (result.Succeeded ? "Order placed." : result.FailureReason));
```
```python
orders = OrderService(
    CardPaymentGateway(),
    StockTableInventory(),
    FileOrderRepository(),
    ConsoleNotifier(),
    SystemClock(),
)
page = CheckoutPage(orders)
result = page.buy("alice.carter@example.invalid", OrderLine("WIDGET", 2, 1250))
print("After: " + ("Order placed." if result.succeeded else result.failure_reason))
```
~~~

Run the whole program from the Source tab. The first line shows the locator's failure. The rest is the order placed through the constructor:

~~~text
Before: No service is registered for OrderService.
Charging 2500 cents to alice.carter@example.invalid on the live card service.
Order saved to orders.txt.
Sending a confirmation to alice.carter@example.invalid.
After: Order placed.
~~~

> **Aside: the same need, in two places.** The locator version needs an order service, and so does the constructor version. The difference is when the need is seen. A constructor shows it to the reader, to the compiler, and to the composition root. A locator shows it only when the code runs.

> **Common mistake.** Adding a parameter for the locator's service, but keeping the locator call in the method too. The class then takes the service twice, once from each route, and the two can disagree. Choose one route, and use the constructor.

---
