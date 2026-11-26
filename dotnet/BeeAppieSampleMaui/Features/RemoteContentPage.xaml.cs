using BeeAppieSamples;

namespace BeeAppieSampleMaui;

public partial class RemoteContentPage : FeaturePage
{
    public RemoteContentPage() => InitializeComponent();

    // The same calls as in the Avalonia and Uno samples: BeeAppieSamples.Shared/SampleFeatures.cs (RemoteContentAsync).
    private async void OnRemoteContent(object? sender, EventArgs e) => await Run(null, async () => Log(await SampleFeatures.RemoteContentAsync()));
    private async void OnRemoteContentRefresh(object? sender, EventArgs e) => await Run(null, async () => Log(await SampleFeatures.RemoteContentAsync(forceRefresh: true)));
}
