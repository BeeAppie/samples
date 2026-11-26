using BeeAppie.Core;
using BeeAppieSamples;

namespace BeeAppieSampleMaui;

public partial class SelfTestPage : FeaturePage
{
    public SelfTestPage() => InitializeComponent();

    // BeeAppieSamples.Shared/SampleSelfTest.cs: the same test the .NET samples run when built with -p:BeeAppieSelfTest=true.
    private async void OnSelfTest(object? sender, EventArgs e) => await Run(null, () =>
        SampleSelfTest.RunAsync(BeeAppieSdk.Instance, "maui", line => MainThread.BeginInvokeOnMainThread(() => Log(line))));

    private async void OnCheckConnection(object? sender, EventArgs e) => await Run(null, async () =>
    {
        var status = await BeeAppieSdk.Instance.Client.GetStatusAsync();
        Log($"BeeAppie {status.Version}, server clock {status.ServerTime.LocalDateTime:T}");
    });
}
