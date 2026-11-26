#nullable enable
using System.Threading.Tasks;
using BeeAppie.Unity;

namespace BeeAppieSample
{
    public static partial class SampleFeatures
    {
        public static SampleFeature Push() => new SampleFeature("Engage", "Push notifications", "Token, opt-out",
            "Pass the token from Firebase Messaging or Unity's Mobile Notifications to BeeAppieSdk.SetPushToken: support replies are then pushed " +
            "automatically, and you send your own from the dashboard.",
            "Features/Push.cs",
            new SampleAction("Turn notifications off / on", SampleKind.Primary, TogglePushAsync));

        /// <summary>Turns BeeAppie's notifications on this device off, or on again: saved on the device and the server.</summary>
        public static async Task<string> TogglePushAsync()
        {
            await BeeAppieSdk.SetPushNotificationsEnabledAsync(!BeeAppieSdk.PushNotificationsEnabled);
            return BeeAppieSdk.PushNotificationsEnabled ? "Notifications turned on" : "Notifications turned off";
        }
    }
}
