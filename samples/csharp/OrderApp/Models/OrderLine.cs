namespace OrderApp.Models;

/// <summary>
/// One line on an order: a stock keeping unit (SKU), a quantity, and a unit price in cents.
/// </summary>
public sealed record OrderLine(string Sku, int Quantity, long UnitPriceCents);
