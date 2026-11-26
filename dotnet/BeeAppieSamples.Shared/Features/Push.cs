namespace BeeAppieSamples;

public static partial class SampleFeatures
{
    public static SampleFeature Push(ISampleUi ui) => new("Engage", "🔔", "Push notifications", "Permission, opt-out, opening the right page",
        "Replies in support chat are pushed automatically; send your own from the dashboard. A token needs the app's google-services.json " +
        "on Android, and the Push Notifications capability on iOS.",
        "Features/Push.cs",
        ui.HasPush
            ?
            [
                // Asked here rather than at launch, as an app would at a good moment.
                new SampleAction("Allow notifications", SampleKind.Primary, async () =>
                    await ui.RequestPushPermissionAsync() ? "Notifications allowed" : "Notifications not allowed"),
                new SampleAction("Turn notifications off / on", SampleKind.Plain, TogglePushAsync)
            ]
            : []);

    /// <summary>
    /// Turns BeeAppie's notifications on this device off, or on again: saved on the device and the server, the token kept.
    /// The Profile and privacy screen has the same switch.
    /// </summary>
    public static async Task<string> TogglePushAsync()
    {
        var allowed = await BeeAppie.SetPushNotificationsEnabledAsync(!BeeAppie.PushNotificationsEnabled);
        return !BeeAppie.PushNotificationsEnabled ? "Notifications turned off"
            : allowed ? "Notifications turned on"
            : $"Notifications on, but the phone blocks them ({BeeAppie.PushPermission})";
    }
}
