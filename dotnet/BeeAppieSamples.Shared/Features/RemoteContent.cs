using System.Text.Json;

namespace BeeAppieSamples;

public static partial class SampleFeatures
{
    public static SampleFeature RemoteContent() => new("Measure", "📰", "Remote content", "Lists your team edits in the dashboard",
        ContentAbout, "Features/RemoteContent.cs",
        [
            new SampleAction("Get the tips", SampleKind.Primary, () => RemoteContentAsync()),
            new SampleAction("Check again now", SampleKind.Plain, () => RemoteContentAsync(forceRefresh: true))
        ]);

    /// <summary>The remote content collection the sample reads: create and publish it under Remote content in the dashboard.</summary>
    public const string ContentName = "tips";

    public const string ContentAbout =
        "Lists your team writes in the dashboard (Remote content) and the app downloads when it asks: everything the first time, then only what changed.";

    /// <summary>Downloads the "tips" collection (or uses the device copy, offline or within 5 minutes of the last check).</summary>
    public static async Task<string> RemoteContentAsync(bool forceRefresh = false)
    {
        // JsonElement keeps the sample free of reflection-based JSON (trimmed and AOT-compiled apps); an app would pass its own type.
        var tips = await BeeAppie.Content.GetAsync(ContentName, global::BeeAppie.Client.BeeAppieJsonContext.Default.JsonElement,
            timeout: TimeSpan.FromSeconds(5), forceRefresh: forceRefresh);
        if (tips.Items.Count == 0)
            return tips.IsUpToDate ? "\"tips\" has no items: add some under Remote content, then publish"
                : "No tips on the device yet (offline, or \"tips\" not published in the dashboard)";
        var texts = tips.Items.Select(i => i.Value.ValueKind == JsonValueKind.String ? i.Value.GetString()
            : i.Value.ValueKind == JsonValueKind.Object && i.Value.TryGetProperty("text", out var text) ? text.GetString() : i.Value.GetRawText());
        // NextAt: an item scheduled in the dashboard (Available from) arrives then; BeeAppie doesn't send it, or say what it is, before.
        var next = tips.NextAt is { } at ? $" Next tip due {at.ToLocalTime():g}." : "";
        return $"{tips.Items.Count} tips, version {tips.Version} ({(tips.IsUpToDate ? "checked with BeeAppie" : "the copy on the device")}): " +
               string.Join(" · ", texts) + next;
    }
}
