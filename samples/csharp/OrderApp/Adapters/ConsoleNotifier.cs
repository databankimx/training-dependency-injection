using OrderApp.Ports;

namespace OrderApp.Adapters;

/// <summary>
/// Sends each message by printing it to the console.
/// </summary>
public sealed class ConsoleNotifier : INotifier
{
    /// <summary>
    /// Prints a note that the confirmation was sent.
    /// </summary>
    /// <param name="recipient">The address the message is for.</param>
    /// <param name="message">The text of the message. It is not printed, to keep the output short.</param>
    public void Send(string recipient, string message)
    {
        Console.WriteLine($"Sending a confirmation to {recipient}.");
    }
}
