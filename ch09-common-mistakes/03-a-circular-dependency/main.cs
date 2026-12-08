#:package Microsoft.Extensions.DependencyInjection@10.0.0

using System;
using Microsoft.Extensions.DependencyInjection;

// Each class needs the other before it can be built. The container refuses to build either one.
var services = new ServiceCollection();
services.AddTransient<Pricing>();
services.AddTransient<Discounts>();

try
{
    services.BuildServiceProvider().GetRequiredService<Pricing>();
    Console.WriteLine("Built pricing.");
}
catch (InvalidOperationException)
{
    Console.WriteLine("Refused: the container found a circular dependency.");
}

// Pricing needs Discounts before it can be built.
public sealed class Pricing
{
    private readonly Discounts _discounts;

    public Pricing(Discounts discounts) => _discounts = discounts;

    public long PriceCents(long baseCents) => baseCents - _discounts.DiscountCents(baseCents);
}

// Discounts needs Pricing before it can be built. Each waits for the other.
public sealed class Discounts
{
    private readonly Pricing _pricing;

    public Discounts(Pricing pricing) => _pricing = pricing;

    public long DiscountCents(long baseCents) => baseCents / 10;
}
