#nullable enable
using System.Threading.Tasks;
using BeeAppie.Unity;
using Newtonsoft.Json.Linq;

namespace BeeAppieSample
{
    public static partial class SampleFeatures
    {
        public static SampleFeature UserData() => new SampleFeature("Users", "User data", "Private settings and saves, synced",
            "Private JSON per player, kept on the device and synced, e.g. settings or saved games. Needs a signed-in player and the app's \"User data\" switch.",
            "Features/UserData.cs",
            new SampleAction("Save a setting (counts launches)", SampleKind.Primary, UserDataAsync));

        /// <summary>Private JSON per player, kept on the device and synced: needs a signed-in player and the app's "User data" switch.</summary>
        public static async Task<string> UserDataAsync()
        {
            var launches = BeeAppieSdk.UserData.Get("settings", "sample")?.Value<int?>("launches") ?? 0;
            BeeAppieSdk.UserData.Put("settings", "sample", new JObject { ["theme"] = "dark", ["launches"] = launches + 1 });
            var sent = await BeeAppieSdk.UserData.RefreshAsync();
            return $"settings/sample: launches = {launches + 1}, " +
                   (sent ? "stored on BeeAppie" : $"{BeeAppieSdk.UserData.PendingWrites} write(s) waiting (signed in? \"User data\" on?)");
        }
    }
}
