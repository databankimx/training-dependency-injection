namespace OrderApp.Ports;

/// <summary>
/// Sends a message to a customer.
/// </summary>
public interface INotifier
{
    /// <summary>
    /// Sends a message.
    /// </summary>
    /// <param name="recipient">The address to send to.</param>
    /// <param name="message">The text of the message.</param>
    void Send(string recipient, string message);
}
