#nullable enable
using System;
using System.Linq;
using System.Threading.Tasks;
using BeeAppie.Unity;
using Newtonsoft.Json.Linq;

namespace BeeAppieSample
{
    public static partial class SampleFeatures
    {
        public static SampleFeature RemoteContent() => new SampleFeature("Measure", "Remote content", "Lists your team edits in the dashboard",
            "Lists your team writes in the dashboard (Remote content) and the game downloads when it asks: everything the first time, then only what changed.",
            "Features/RemoteContent.cs",
            new SampleAction("Get the tips", SampleKind.Primary, () => RemoteContentAsync()),
            new SampleAction("Check again now", SampleKind.Plain, () => RemoteContentAsync(forceRefresh: true)));

        /// <summary>The remote content collection the sample reads: create and publish it under Remote content in the dashboard.</summary>
        public const string ContentName = "tips";

        /// <summary>Downloads the "tips" collection (or uses the device copy, offline or within 5 minutes of the last check).</summary>
        public static async Task<string> RemoteContentAsync(bool forceRefresh = false)
        {
            // Raw JSON (JToken) here; a game would pass its own [Serializable] class.
            var tips = await BeeAppieSdk.Content.GetAsync(ContentName, TimeSpan.FromSeconds(5), forceRefresh);
            if (tips.Items.Count == 0)
                return tips.IsUpToDate ? "\"tips\" has no items: add some under Remote content, then publish"
                    : "No tips on the device yet (offline, or \"tips\" not published in the dashboard)";
            var texts = tips.Items.Select(i => i.Value.Type == JTokenType.String ? (string?)i.Value
                : i.Value is JObject item && item["text"] is JValue text ? (string?)text : i.Value.ToString(Newtonsoft.Json.Formatting.None));
            return $"{tips.Items.Count} tips, version {tips.Version} ({(tips.IsUpToDate ? "checked with BeeAppie" : "the copy on the device")}): " +
                   string.Join(" · ", texts) +
                   // NextAt: an item scheduled in the dashboard (Available from) arrives then; BeeAppie doesn't send it, or say what it is, before.
                   (tips.NextAt is { } next ? $" Next tip due {next.ToLocalTime():g}." : "");
        }
    }
}
