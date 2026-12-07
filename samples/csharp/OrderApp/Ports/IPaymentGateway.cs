using OrderApp.Models;

namespace OrderApp.Ports;

/// <summary>
/// Charges a customer's card. The order service depends on this list of abilities, not on any one gateway.
/// </summary>
public interface IPaymentGateway
{
    /// <summary>
    /// Charges the customer an amount, in cents.
    /// </summary>
    /// <param name="customerEmail">The customer being charged.</param>
    /// <param name="amountCents">The amount to charge, in cents.</param>
    /// <returns>Whether the charge was approved, and its reference.</returns>
    PaymentResult Charge(string customerEmail, long amountCents);
}
