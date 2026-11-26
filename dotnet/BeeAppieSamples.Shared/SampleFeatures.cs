using BeeAppie.Contracts;
using BeeAppie.Core;

namespace BeeAppieSamples;

/// <summary>
/// What the .NET samples' buttons do: each feature as an app would call it, returning a line for the sample's results. Each
/// feature is in its own file in Features/, with what its page shows (SampleCatalog.cs); here, what the home pages show.
/// </summary>
public static partial class SampleFeatures
{
    private static BeeAppieSdk BeeAppie => BeeAppieSdk.Instance;

    /// <summary>Who the user is and what they allowed, for the top of the sample.</summary>
    public static string Status()
    {
        // No user until one is needed (consent, sign-in, chat…): not a connection problem by itself.
        if (BeeAppie.CurrentUser is not { } user)
            return "No user yet: allow analytics, sign in or open a screen";
        var who = user.IsAnonymous ? "anonymous" : "signed in as " + string.Join(", ", user.Identities.Select(i => i.Subject));
        var consent = BeeAppie.Consent;
        return $"{user.Username} · {who}\nAnalytics {OnOff(consent.EventPermission)} · Sessions {OnOff(consent.SessionPermission)} · " +
               $"Crash reports {OnOff(consent.IssuesPermission)}";
    }

    /// <summary>The app's status from the dashboard (App status), or null when there is nothing to say.</summary>
    public static string? AppStatus(RemoteConfig config) => config.Status switch
    {
        { MaintenanceMessage.Length: > 0 } status => $"Maintenance: {status.MaintenanceMessage}",
        { UpdateRequired: true } status => $"Please update to version {status.MinimumVersion} to keep using the app.",
        { UpdateAvailable: true } status => $"Version {status.LatestVersion} is available.",
        _ => null
    };

    /// <summary>Suspended from the dashboard (Users): nothing works for the user until it ends, so the app says why.</summary>
    public static string? Suspension(UserSuspensionDto? suspension) => suspension == null
        ? null
        : (suspension.Until is { } until ? $"Suspended until {until.LocalDateTime:g}." : "Banned.") +
          (string.IsNullOrEmpty(suspension.Reason) ? "" : $" {suspension.Reason}");

    /// <summary>The parameters the sample content adds (Setup › Add the sample's content to Test), each with the value to use until the first fetch.</summary>
    public static string ConfigSummary(RemoteConfig config) =>
        $"welcome_message: {config.GetString("welcome_message", "Welcome!")}\n" +
        $"new_shop (on for half of the users): {(config.IsEnabled("new_shop") ? "on" : "off")}\n" +
        $"max_lives: {config.GetLong("max_lives", 3)}";

    private static string OnOff(bool value) => value ? "on" : "off";
}
