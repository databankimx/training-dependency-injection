#:project ../../samples/csharp/OrderApp/OrderApp.csproj
#:package Microsoft.Extensions.Options@10.0.0

using System;
using System.Collections.Generic;
using Microsoft.Extensions.Options;

// Good settings: the constructor accepts them.
var good = new StoreOptions { StartingStock = { ["WIDGET"] = 10 } };
_ = new ConfiguredInventory(Options.Create(good));
Console.WriteLine("Good settings accepted.");

// Bad settings: the constructor refuses them before the stock table exists.
var bad = new StoreOptions { StartingStock = { ["WIDGET"] = -1 } };
try
{
    _ = new ConfiguredInventory(Options.Create(bad));
    Console.WriteLine("Bad settings accepted.");
}
catch (InvalidOperationException error)
{
    Console.WriteLine("Refused: " + error.Message);
}

// The settings class holds values and nothing else.
public sealed class StoreOptions
{
    public Dictionary<string, int> StartingStock { get; set; } = new();
}

// The stock table checks its starting stock before it copies it.
public sealed class ConfiguredInventory
{
    private readonly Dictionary<string, int> _stock;

    public ConfiguredInventory(IOptions<StoreOptions> options)
    {
        foreach (var (sku, count) in options.Value.StartingStock)
        {
            if (count < 0)
            {
                throw new InvalidOperationException($"Starting stock for {sku} cannot be negative.");
            }
        }

        _stock = new Dictionary<string, int>(options.Value.StartingStock);
    }
}
