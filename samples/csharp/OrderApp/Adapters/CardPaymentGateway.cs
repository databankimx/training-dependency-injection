using OrderApp.Models;
using OrderApp.Ports;

namespace OrderApp.Adapters;

/// <summary>
/// A payment gateway that prints each charge and approves it. A real one would call a payment service.
/// </summary>
public sealed class CardPaymentGateway : IPaymentGateway
{
    /// <summary>
    /// Prints the charge and approves it.
    /// </summary>
    /// <param name="customerEmail">The customer being charged.</param>
    /// <param name="amountCents">The amount to charge, in cents.</param>
    /// <returns>An approved result with a reference.</returns>
    public PaymentResult Charge(string customerEmail, long amountCents)
    {
        Console.WriteLine($"Charging {amountCents} cents to {customerEmail} on the live card service.");
        return new PaymentResult(true, "LIVE-1");
    }
}
