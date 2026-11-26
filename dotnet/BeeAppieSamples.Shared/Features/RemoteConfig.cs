namespace BeeAppieSamples;

public static partial class SampleFeatures
{
    public static SampleFeature RemoteConfig() => new("Measure", "🎛️", "Remote config and entitlements", "Values, flags and unlocks from the dashboard",
        "Values and flags change from the dashboard without a new release. Entitlements unlock paid features: store purchases, or grants made in the dashboard.",
        "Features/RemoteConfig.cs",
        [
            // New values arrive at start, when the user changes and when the app returns to the foreground (ConfigChanged).
            new SampleViewItem(SampleView.Config),
            new SampleAction("Refresh the config now", SampleKind.Primary, async () =>
            {
                await BeeAppie.RefreshConfigAsync();
                return "Config refreshed";
            }),
            new SampleAction("Check my entitlements", SampleKind.Plain, EntitlementsAsync)
        ]);

    /// <summary>Entitlements are granted in the dashboard (Users › a user) or come from store purchases.</summary>
    public static async Task<string> EntitlementsAsync()
    {
        var entitlements = await BeeAppie.RefreshEntitlementsAsync();
        return entitlements.Active.Count == 0
            ? "No entitlements: grant \"premium\" to this user in the dashboard, then check again"
            : $"premium: {BeeAppie.HasEntitlement("premium")}; active: {string.Join(", ", entitlements.Active.Select(e => e.Key))}";
    }
}
