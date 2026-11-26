using BeeAppie.Contracts;

namespace BeeAppieSamples;

public static partial class SampleFeatures
{
    public static SampleFeature Privacy(ISampleUi ui) => new("Users", "🔒", "Privacy", "Consent, download or delete my data",
        "Nothing is collected until the user allows it." + (ui.HasScreens ? " The profile screen lets them change their mind." : ""),
        "Features/Privacy.cs",
        [
            new SampleViewItem(SampleView.Status),
            .. ui.HasScreens
                ? new SampleItem[]
                {
                    // The ready-made consent screen, if the user hasn't answered yet.
                    new SampleAction("Ask for consent (if not answered)", SampleKind.Primary, async () =>
                        await ui.AskConsentAsync() ? "Consent answered" : "Consent already answered (change it in Profile and privacy)"),
                    new SampleAction("Allow analytics, sessions and crash reports", SampleKind.Plain, AllowEverythingAsync),
                    // The ready-made profile screen: name, photo, and the consent switches.
                    new SampleScreenButton("Profile and privacy", SampleScreen.Profile)
                }
                : [new SampleAction("Allow analytics, sessions and crash reports", SampleKind.Primary, AllowEverythingAsync)],
            new SampleAction("Download my data", SampleKind.Plain, ExportAsync),
            new SampleAction("Erase my analytics (keep the account)", SampleKind.Plain, EraseAnalyticsAsync),
            new SampleAction("Delete my data", SampleKind.Danger, async () =>
                await ui.ConfirmAsync("Delete my data", "Everything BeeAppie stores about you is deleted, on the server and on this device.", "Delete")
                    ? await DeleteUserAsync()
                    : "")
        ]);

    public static async Task<string> AllowEverythingAsync()
    {
        await BeeAppie.SetConsentAsync(new ConsentDto { EventPermission = true, SessionPermission = true, IssuesPermission = true });
        return "Analytics, sessions and crash reports allowed";
    }

    /// <summary>A ZIP of everything BeeAppie stores about the user, in the app's cache folder: share it, or save it.</summary>
    public static async Task<string> ExportAsync()
    {
        var path = await BeeAppie.ExportUserDataAsync();
        return $"Your data: {Path.GetFileName(path)} ({new FileInfo(path).Length / 1024.0:0.#} KB)";
    }

    public static async Task<string> EraseAnalyticsAsync()
    {
        await BeeAppie.Client.DeleteMyEventsAsync();
        await BeeAppie.Client.DeleteMySessionsAsync();
        await BeeAppie.Client.DeleteMyIssuesAsync();
        return "Events, sessions and error reports erased; the account stays";
    }

    /// <summary>Everything BeeAppie stores about the user, on the server and on this device. Ask first in a real app.</summary>
    public static async Task<string> DeleteUserAsync()
    {
        await BeeAppie.DeleteUserAsync();
        return "Deleted: continuing as a new anonymous user";
    }
}
