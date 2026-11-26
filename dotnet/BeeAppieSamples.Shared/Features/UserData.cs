using System.Text.Json;

namespace BeeAppieSamples;

public static partial class SampleFeatures
{
    public static SampleFeature UserData() => new("Users", "💾", "User data", "Private settings and saves, synced",
        "Private JSON per user, kept on the device and synced, e.g. settings or saved games. Needs a signed-in user and the app's \"User data\" switch.",
        "Features/UserData.cs",
        [new SampleAction("Save a setting (counts launches)", SampleKind.Primary, UserDataAsync)]);

    /// <summary>Private JSON per user, kept on the device and synced: needs a signed-in user and the app's "User data" switch.</summary>
    public static async Task<string> UserDataAsync()
    {
        var launches = BeeAppie.UserData.Get("settings", "sample") is { } saved && saved.TryGetProperty("launches", out var n) ? n.GetInt32() : 0;
        // Written out rather than serialized: trimmed and AOT-compiled apps have no reflection-based JSON.
        BeeAppie.UserData.Put("settings", "sample", JsonDocument.Parse($$"""{"theme":"dark","launches":{{launches + 1}}}""").RootElement);
        var sent = await BeeAppie.UserData.RefreshAsync();
        return $"settings/sample: launches = {launches + 1}, " +
               (sent ? "stored on BeeAppie" : $"{BeeAppie.UserData.PendingWrites} write(s) waiting (signed in? \"User data\" on?)");
    }
}
