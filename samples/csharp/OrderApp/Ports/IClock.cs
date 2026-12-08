namespace OrderApp.Ports;

/// <summary>
/// Tells the time. Keeping the clock behind an interface lets a test choose the time.
/// </summary>
public interface IClock
{
    /// <summary>
    /// Gets the current time, in UTC.
    /// </summary>
    DateTimeOffset UtcNow { get; }
}
