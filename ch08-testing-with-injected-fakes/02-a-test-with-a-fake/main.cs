using System;
using System.Collections.Generic;
using OrderApp.Models;
using OrderApp.Ports;

// The fakes for the tests. This file holds no program: the tests in test.cs are the program here.

// A clock that always says the same time.
public sealed class FakeClock : IClock
{
    public DateTimeOffset UtcNow { get; } = new DateTimeOffset(2026, 12, 1, 9, 0, 0, TimeSpan.Zero);
}

// A payment gateway that records each charge, and approves or declines as it was told.
public sealed class FakeGateway : IPaymentGateway
{
    private readonly bool _approve;

    public FakeGateway(bool approve = true) => _approve = approve;

    public List<(string Email, long Cents)> Charges { get; } = new();

    public PaymentResult Charge(string customerEmail, long amountCents)
    {
        Charges.Add((customerEmail, amountCents));
        return new PaymentResult(_approve, _approve ? "FAKE-1" : "DECLINED");
    }
}

// A repository that keeps each saved order in a list.
public sealed class FakeRepository : IOrderRepository
{
    public List<Order> Saved { get; } = new();

    public void Save(Order order) => Saved.Add(order);
}

// A notifier that records each message it was asked to send.
public sealed class FakeNotifier : INotifier
{
    public List<(string Recipient, string Message)> Sent { get; } = new();

    public void Send(string recipient, string message) => Sent.Add((recipient, message));
}
