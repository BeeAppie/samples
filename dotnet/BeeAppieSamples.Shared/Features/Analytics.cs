namespace BeeAppieSamples;

public static partial class SampleFeatures
{
    public static SampleFeature Analytics() => new("Measure", "📈", "Analytics and errors", "Events, handled errors, crashes, freezes",
        "Events are sent together, every 30 seconds or when the app goes to the background. Screens and steps form the trail shown with each error. " +
        "A crash is sent on the next launch; run without the debugger.",
        "Features/Analytics.cs",
        [
            new SampleAction("Track an event", SampleKind.Primary, () => Task.FromResult(TrackEvent())),
            new SampleAction("Report a handled error (with a trail)", SampleKind.Plain, () => Task.FromResult(ReportHandledError())),
            new SampleAction("Send queued events and reports now", SampleKind.Plain, FlushAsync),
            new SampleUnguarded("Crash the app (sent on next launch)", Crash),
            new SampleUnguarded("Freeze the app for a minute", Freeze)
        ]);

    /// <summary>Events are sent together (every 30 seconds, or when the app goes to the background).</summary>
    public static string TrackEvent()
    {
        BeeAppie.TrackEvent("sample_button_tapped", new Dictionary<string, string> { ["screen"] = "analytics" });
        return "Event queued: it is sent with the next batch";
    }

    /// <summary>Steps of your own join the trail of screens and events shown with the error in the dashboard.</summary>
    public static string ReportHandledError()
    {
        BeeAppie.AddBreadcrumb("Opened the checkout");
        BeeAppie.AddBreadcrumb("Tapped Pay");
        try
        {
            throw new InvalidOperationException("Something went wrong in the sample");
        }
        catch (Exception e)
        {
            BeeAppie.ReportException(e, new Dictionary<string, string> { ["cart_items"] = "3" });
        }
        return "Error reported, with a trail";
    }

    public static async Task<string> FlushAsync()
    {
        await BeeAppie.FlushAsync();
        return "Queued events and reports sent";
    }

    /// <summary>An exception nothing catches: the app ends, and the next launch sends the report.</summary>
    public static void Crash()
    {
        BeeAppie.AddBreadcrumb("About to crash on purpose");
        throw new InvalidOperationException("Sample crash");
    }

    /// <summary>
    /// Long enough for Android's "not responding" dialog: for a .NET app that comes some 25 s after the first ignored tap. Close
    /// the app from the dialog and the next launch sends the ANR; on iOS devices MetricKit reports the hang about a day later.
    /// </summary>
    public static void Freeze()
    {
        BeeAppie.AddBreadcrumb("Froze the main thread on purpose");
        Thread.Sleep(TimeSpan.FromSeconds(60));
    }
}
