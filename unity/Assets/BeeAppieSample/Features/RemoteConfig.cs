#nullable enable
using System.Linq;
using System.Threading.Tasks;
using BeeAppie.Unity;

namespace BeeAppieSample
{
    public static partial class SampleFeatures
    {
        public static SampleFeature RemoteConfig() => new SampleFeature("Measure", "Remote config and entitlements", "Values, flags and unlocks from the dashboard",
            "Values and flags change from the dashboard without a new release. Entitlements unlock paid features: store purchases, or grants made in the dashboard.",
            "Features/RemoteConfig.cs",
            new SampleViewItem(SampleView.Config),
            new SampleAction("Refresh the config now", SampleKind.Primary, RefreshConfigAsync),
            new SampleAction("Check my entitlements", SampleKind.Plain, EntitlementsAsync));

        /// <summary>The seeded parameters, each with the value to use until the first fetch.</summary>
        public static string ConfigSummary(BeeAppie.Unity.RemoteConfig config) =>
            $"welcome_message: \"{config.GetString("welcome_message", "Welcome!")}\"\n" +
            $"new_shop (on for half of the players): {OnOff(config.IsEnabled("new_shop"))}\nmax_lives: {config.GetLong("max_lives", 3)}";

        public static async Task<string> RefreshConfigAsync()
        {
            var config = await BeeAppieSdk.RefreshConfigAsync();
            return $"Config refreshed: welcome_message = \"{config.GetString("welcome_message", "Welcome!")}\"";
        }

        /// <summary>Entitlements are granted in the dashboard (Users › a player) or come from store purchases.</summary>
        public static async Task<string> EntitlementsAsync()
        {
            var entitlements = await BeeAppieSdk.RefreshEntitlementsAsync();
            return entitlements.Active.Count == 0
                ? "No entitlements: grant \"premium\" to this player in the dashboard, then check again"
                : $"premium: {BeeAppieSdk.HasEntitlement("premium")}; active: {string.Join(", ", entitlements.Active.Select(e => e.Key))}";
        }
    }
}
