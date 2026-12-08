// After: the same invoice mailer, changed until it passes the checklist. The output of the real run is the same as before.

using System;
using System.Collections.Generic;

// Composition root: the one place that builds the parts, and the one place that connects.
Console.WriteLine("Connected");
var mailer = new InvoiceMailer(new SmtpMailer(), "Shop");
mailer.Send("alice", 42);

// A test of the same class, with a fake in place of the real mailer.
var fake = new FakeMailer();
new InvoiceMailer(fake, "Test Shop").Send("bob", 7);
Console.WriteLine($"Test sees {fake.Sent.Count} message(s): {fake.Sent[0]}");

public interface IMailer
{
    void Send(string to, string body);
}

public sealed class SmtpMailer : IMailer
{
    public void Send(string to, string body) => Console.WriteLine($"Sent to {to}: {body}");
}

// The constructor only stores its parts. Nothing is read, connected, or written here.
public sealed class InvoiceMailer
{
    private readonly IMailer _mailer;
    private readonly string _senderName;

    public InvoiceMailer(IMailer mailer, string senderName)
    {
        _mailer = mailer;
        _senderName = senderName;
    }

    public void Send(string customer, int invoice) =>
        _mailer.Send(customer, $"Invoice {invoice} from {_senderName}");
}

// A fake mailer records what it was asked to send, so a test can check it.
public sealed class FakeMailer : IMailer
{
    public readonly List<string> Sent = new();

    public void Send(string to, string body) => Sent.Add($"{to}: {body}");
}
