namespace BeeAppieSamples;

public static partial class SampleFeatures
{
    public static SampleFeature SelfTest(ISampleUi ui) => new("Tools", "🧪", "Self test", "Try every feature at once, check the connection",
        "Every feature without a screen, in turn: the results say which worked. Or just check that the app reaches BeeAppie.",
        "SampleSelfTest.cs",
        [
            new SampleLiveAction("Run the self test", SampleKind.Primary, write => SampleSelfTest.RunAsync(BeeAppie, ui.Platform, write)),
            new SampleAction("Check the connection to BeeAppie", SampleKind.Plain, CheckConnectionAsync)
        ]);

    public static async Task<string> CheckConnectionAsync()
    {
        var status = await BeeAppie.Client.GetStatusAsync();
        return $"BeeAppie {status.Version}, server clock {status.ServerTime.LocalDateTime:T}";
    }
}
