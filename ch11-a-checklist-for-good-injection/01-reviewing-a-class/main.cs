// Before: a class that breaks several of the rules from earlier chapters. Read it, then run it.

using System;

var mailer = new InvoiceMailer();
mailer.Send("alice", 42);

public static class AppSettings
{
    public static string SenderName = "Shop";
}

public sealed class SmtpMailer
{
    public void Send(string to, string body) => Console.WriteLine($"Sent to {to}: {body}");
}

public sealed class InvoiceMailer
{
    private readonly SmtpMailer _mailer;

    public InvoiceMailer()
    {
        _mailer = new SmtpMailer();
        Console.WriteLine("Connected");
    }

    public void Send(string customer, int invoice) =>
        _mailer.Send(customer, $"Invoice {invoice} from {AppSettings.SenderName}");
}
