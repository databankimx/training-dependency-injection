namespace OrderApp.Models;

/// <summary>
/// The answer from a payment gateway: whether the charge was approved, and a reference for it.
/// </summary>
public sealed record PaymentResult(bool Approved, string Reference);
