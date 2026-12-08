namespace OrderApp.Models;

/// <summary>
/// A placed order, with the time it was placed.
/// </summary>
public sealed record Order(
    string Id,
    string CustomerEmail,
    IReadOnlyList<OrderLine> Lines,
    DateTimeOffset PlacedAt)
{
    /// <summary>
    /// Gets the total of all lines, in cents. Tax is not part of this sample.
    /// </summary>
    public long TotalCents => Lines.Sum(line => line.Quantity * line.UnitPriceCents);
}
