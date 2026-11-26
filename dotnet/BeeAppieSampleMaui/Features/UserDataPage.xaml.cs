using BeeAppieSamples;

namespace BeeAppieSampleMaui;

public partial class UserDataPage : FeaturePage
{
    public UserDataPage() => InitializeComponent();

    // The same calls as in the Avalonia and Uno samples: BeeAppieSamples.Shared/SampleFeatures.cs (UserDataAsync).
    private async void OnUserData(object? sender, EventArgs e) => await Run(null, async () => Log(await SampleFeatures.UserDataAsync()));
}
