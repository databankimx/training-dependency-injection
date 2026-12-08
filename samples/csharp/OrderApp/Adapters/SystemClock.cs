using OrderApp.Ports;

namespace OrderApp.Adapters;

/// <summary>
/// Reads the time from the computer's clock.
/// </summary>
public sealed class SystemClock : IClock
{
    /// <summary>
    /// Gets the current time, in UTC, from the computer's clock.
    /// </summary>
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}
