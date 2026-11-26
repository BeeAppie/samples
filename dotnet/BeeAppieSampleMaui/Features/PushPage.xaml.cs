using BeeAppie.Maui;
using BeeAppieSamples;

namespace BeeAppieSampleMaui;

public partial class PushPage : FeaturePage
{
    public PushPage() => InitializeComponent();

    // UseBeeAppiePush in MauiProgram sets push up; the sample asks for the permission here, as an app would at a good moment.
    // A tapped notification opens its page: see PushNotificationOpened in MainPage.xaml.cs.
    private async void OnAllowNotifications(object? sender, EventArgs e) => await Run(null, async () =>
        Log(await BeeAppiePush.RequestPermissionAsync() ? "Notifications allowed" : "Notifications not allowed"));

    // The same calls as in the Avalonia and Uno samples: BeeAppieSamples.Shared/SampleFeatures.cs (TogglePushAsync).
    private async void OnTogglePush(object? sender, EventArgs e) => await Run(null, async () => Log(await SampleFeatures.TogglePushAsync()));
}
