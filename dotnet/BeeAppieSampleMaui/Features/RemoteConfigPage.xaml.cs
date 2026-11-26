using BeeAppie.Core;
using BeeAppieSamples;

namespace BeeAppieSampleMaui;

public partial class RemoteConfigPage : FeaturePage
{
    public RemoteConfigPage()
    {
        InitializeComponent();
        ShowConfig(BeeAppieSdk.Instance.Config);
    }

    // New values arrive at start, when the user changes and when the app returns to the foreground.
    protected override void OnAppearing()
    {
        base.OnAppearing();
        BeeAppieSdk.Instance.ConfigChanged += OnConfigChanged;
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        BeeAppieSdk.Instance.ConfigChanged -= OnConfigChanged;
    }

    private void OnConfigChanged(object? sender, RemoteConfig config) => MainThread.BeginInvokeOnMainThread(() => ShowConfig(config));

    /// <summary>The parameters the sample content adds (Setup › Add the sample's content to Test), each with the value to use until the first fetch.</summary>
    private void ShowConfig(RemoteConfig config) =>
        ConfigLabel.Text = $"welcome_message: {config.GetString("welcome_message", "Welcome!")}\n" +
                           $"new_shop (on for half of the users): {(config.IsEnabled("new_shop") ? "on" : "off")}\n" +
                           $"max_lives: {config.GetLong("max_lives", 3)}";

    private async void OnRefreshConfig(object? sender, EventArgs e) => await Run(null, async () =>
    {
        ShowConfig(await BeeAppieSdk.Instance.RefreshConfigAsync());
        Log("Config refreshed");
    });

    // The same calls as in the Avalonia and Uno samples: BeeAppieSamples.Shared/SampleFeatures.cs (EntitlementsAsync).
    private async void OnEntitlements(object? sender, EventArgs e) => await Run(null, async () => Log(await SampleFeatures.EntitlementsAsync()));
}
