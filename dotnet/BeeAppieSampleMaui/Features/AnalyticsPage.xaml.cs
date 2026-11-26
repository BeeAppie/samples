using BeeAppie.Core;

namespace BeeAppieSampleMaui;

public partial class AnalyticsPage : FeaturePage
{
    public AnalyticsPage() => InitializeComponent();

    private void OnTrackEvent(object? sender, EventArgs e)
    {
        BeeAppieSdk.Instance.TrackEvent("sample_button_tapped", new Dictionary<string, string> { ["screen"] = "analytics" });
        Log("Event queued: it is sent with the next batch");
    }

    private void OnReportError(object? sender, EventArgs e)
    {
        // Steps of your own join the trail of screens and events shown with the error in the dashboard.
        BeeAppieSdk.Instance.AddBreadcrumb("Opened the checkout");
        BeeAppieSdk.Instance.AddBreadcrumb("Tapped Pay");
        try
        {
            throw new InvalidOperationException("Something went wrong in the sample");
        }
        catch (Exception ex)
        {
            BeeAppieSdk.Instance.ReportException(ex, new Dictionary<string, string> { ["cart_items"] = "3" });
            Log("Error reported");
        }
    }

    private async void OnFlush(object? sender, EventArgs e) => await Run("Sent", () => BeeAppieSdk.Instance.FlushAsync());

    // Nothing to set up: UseBeeAppie catches the crash, and it is sent when the app starts again.
    private void OnCrash(object? sender, EventArgs e) => throw new InvalidOperationException("Sample crash");

    private void OnFreeze(object? sender, EventArgs e)
    {
        BeeAppieSdk.Instance.AddBreadcrumb("Froze the main thread on purpose");
        // Long enough for Android to show its "not responding" dialog: for a .NET app that comes some 25 s after the first
        // ignored tap (it unwinds every thread first), and goes away by itself if the app recovers before it is closed.
        Thread.Sleep(TimeSpan.FromSeconds(60));
        Log("Unfrozen");
    }
}
