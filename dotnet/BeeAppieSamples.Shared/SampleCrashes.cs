using BeeAppie.Core;

namespace BeeAppieSamples;

/// <summary>
/// Crashes of different shapes, to check what a crash report says about each (and that a Release build's line numbers are
/// right): <c>-p:BeeAppieCrash=&lt;kind&gt;</c>, <c>dotnet run crash &lt;kind&gt;</c> in the desktop sample, or the launch
/// intent's "crash" extra in the MAUI sample on Android (which adds "ui", on the main thread). The app ends; the next launch
/// sends the report.
/// </summary>
public static class SampleCrashes
{
    public static readonly string[] Kinds = ["null", "inner", "async", "aggregate", "static", "linq", "deep", "overflow"];

    public static void Crash(BeeAppieSdk beeAppie, string kind)
    {
        beeAppie.AddBreadcrumb($"About to crash on purpose: {kind}");
        switch (kind)
        {
            case "inner":
                Background(Orders.Import);
                break;
            case "async":
                // async void: the exception is rethrown on the thread pool, past every caller.
                Orders.SyncInBackground();
                break;
            case "aggregate":
                Background(Orders.SendAll);
                break;
            case "static":
                Background(() => _ = Prices.Euro);
                break;
            case "linq":
                Background(() => Orders.Totals(["12.50", "3", "free"]));
                break;
            case "deep":
                Background(() => Orders.Walk(40));
                break;
            case "overflow":
                // .NET ends the process at once: no handler runs, so no report is expected.
                Background(() => Orders.Forever(0));
                break;
            default:
                Background(() => Cart.Checkout(null));
                break;
        }
    }

    private static void Background(Action action) => new Thread(() => action()).Start();
}

internal static class Orders
{
    /// <summary>An exception with an inner one: the report shows both stacks.</summary>
    public static void Import()
    {
        try
        {
            ParseQuantity("two");
        }
        catch (FormatException e)
        {
            throw new InvalidOperationException("The order file could not be imported.", e);
        }
    }

    private static int ParseQuantity(string text) => int.Parse(text);

    public static async void SyncInBackground()
    {
        await Task.Delay(10);
        await UploadAsync();
    }

    private static async Task UploadAsync()
    {
        await Task.Yield();
        throw new HttpRequestException("The server refused the orders.");
    }

    /// <summary>Two tasks failing at once: an AggregateException with two inner exceptions.</summary>
    public static void SendAll() =>
        Task.WaitAll(Task.Run(() => Send(1)), Task.Run(() => Send(2)));

    private static void Send(int order) => throw new TimeoutException($"Order {order} timed out.");

    /// <summary>The failure is inside a .NET library (LINQ, decimal parsing), called from the app's lambda.</summary>
    public static decimal Totals(string[] prices) =>
        prices.Select(p => decimal.Parse(p, System.Globalization.CultureInfo.InvariantCulture)).Sum();

    public static void Walk(int depth)
    {
        if (depth == 0)
            throw new ArgumentOutOfRangeException(nameof(depth), "Walked too far.");
        Walk(depth - 1);
    }

    public static int Forever(int n) => Forever(n + 1) + 1;
}

internal static class Prices
{
    /// <summary>Its static constructor fails: a TypeInitializationException around the real one.</summary>
    public static readonly decimal Euro = LoadRate("EUR");

    private static decimal LoadRate(string currency) => throw new KeyNotFoundException($"No rate for {currency}.");
}
