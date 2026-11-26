#nullable enable
using System.IO;
using System.Threading.Tasks;
using BeeAppie.Unity;

namespace BeeAppieSample
{
    public static partial class SampleFeatures
    {
        public static SampleFeature Privacy(ISampleUi ui) => new SampleFeature("Users", "Privacy", "Consent, download or delete my data",
            "Nothing is collected until the player allows it. Ask on a privacy screen of your own and pass what they chose.",
            "Features/Privacy.cs",
            new SampleViewItem(SampleView.Status),
            new SampleAction("Allow analytics, sessions and error reports", SampleKind.Primary, AllowEverythingAsync),
            new SampleAction("Download my data", SampleKind.Plain, ExportAsync),
            new SampleAction("Erase my analytics (keep the account)", SampleKind.Plain, EraseAnalyticsAsync),
            new SampleAction("Delete my data", SampleKind.Danger, async () =>
                await ui.ConfirmAsync("Delete my data", "Everything BeeAppie stores about you is deleted, on the server and on this device.", "Delete")
                    ? await DeleteUserAsync()
                    : ""));

        public static async Task<string> AllowEverythingAsync()
        {
            await BeeAppieSdk.SetConsentAsync(new Consent { EventPermission = true, SessionPermission = true, IssuesPermission = true });
            return "Analytics, sessions and error reports allowed";
        }

        /// <summary>A ZIP of everything BeeAppie stores about the player, in the game's data folder.</summary>
        public static async Task<string> ExportAsync()
        {
            var path = await BeeAppieSdk.ExportUserDataAsync();
            return $"Your data: {Path.GetFileName(path)} ({new FileInfo(path).Length / 1024.0:0.#} KB)";
        }

        public static async Task<string> EraseAnalyticsAsync()
        {
            await BeeAppieSdk.Client.DeleteMyEventsAsync();
            await BeeAppieSdk.Client.DeleteMySessionsAsync();
            await BeeAppieSdk.Client.DeleteMyIssuesAsync();
            return "Events, sessions and error reports erased; the account stays";
        }

        /// <summary>Everything BeeAppie stores about the player, on the server and on this device. Ask first in a real game.</summary>
        public static async Task<string> DeleteUserAsync()
        {
            await BeeAppieSdk.DeleteUserAsync();
            return "Deleted: continuing as a new anonymous player";
        }
    }
}
