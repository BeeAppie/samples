#nullable enable
using System.Linq;
using BeeAppie.Unity;

namespace BeeAppieSample
{
    /// <summary>
    /// What the sample's buttons do: each feature as a game would call it, returning a line for the page's results. One file
    /// per feature in Features/, the same features in the same groups as the other platforms' samples. Keys (high-score,
    /// first-score, five-games, premium…) are those Setup › Add the sample's content to Test creates in the dashboard.
    /// </summary>
    public static partial class SampleFeatures
    {
        /// <summary>Who the player is and what they allowed, for the top of the sample.</summary>
        public static string Status()
        {
            // No user until one is needed (consent, sign-in, chat…): not a connection problem by itself.
            if (BeeAppieSdk.CurrentUser is not { } user)
                return "No player yet: allow analytics, sign in or play";
            var who = user.IsAnonymous ? "anonymous" : "signed in as " + string.Join(", ", user.Identities.Select(i => i.Subject));
            var consent = BeeAppieSdk.Consent;
            return $"{user.Username} · {who}\nAnalytics {OnOff(consent.EventPermission)} · Sessions {OnOff(consent.SessionPermission)} · " +
                   $"Error reports {OnOff(consent.IssuesPermission)}";
        }

        /// <summary>The app's status from the dashboard (App status), or null when there is nothing to say.</summary>
        public static string? AppStatus(BeeAppie.Unity.RemoteConfig config) =>
            !string.IsNullOrEmpty(config.Status.MaintenanceMessage) ? $"Maintenance: {config.Status.MaintenanceMessage}"
            : config.Status.UpdateRequired ? $"Please update to version {config.Status.MinimumVersion} to keep playing."
            : config.Status.UpdateAvailable ? $"Version {config.Status.LatestVersion} is available."
            : null;

        /// <summary>Suspended from the dashboard (Users): nothing works for the player until it ends, so the game says why.</summary>
        public static string? Suspension() => BeeAppieSdk.Suspension is not { } s
            ? null
            : (s.Until is { } until ? $"Suspended until {until.LocalDateTime:g}." : "Banned.") + (string.IsNullOrEmpty(s.Reason) ? "" : $" {s.Reason}");

        private static string OnOff(bool value) => value ? "on" : "off";
    }
}
