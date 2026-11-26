#nullable enable
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BeeAppie.Unity;

namespace BeeAppieSample
{
    public static partial class SampleFeatures
    {
        public static SampleFeature Account(ISampleUi ui) => new SampleFeature("Users", "Account", "Sign in, link accounts, player properties",
            "Players start anonymous on each device. Sign in with the same player name on another device: both share scores, chats and votes." +
            (SampleSettings.Local ? "" : " " + SampleSignIn.HowTo),
            "Features/Account.cs",
            new SampleViewItem(SampleView.Status),
            new SampleViewItem(SampleView.PlayerName),
            new SampleAction("Sign in as this test player", SampleKind.Primary, () => SignInAsync(ui.Player, ui.SignInSecret)),
            new SampleAction("Sign out", SampleKind.Plain, SignOutAsync),
            new SampleAction("Link the player above as a second account", SampleKind.Plain, () => LinkAsync(ui.Player, ui.SignInSecret)),
            new SampleAction("Unlink the newest account", SampleKind.Plain, UnlinkNewestAsync),
            new SampleAction("Set player properties (plan, level)", SampleKind.Plain, SetPropertiesAsync));

        /// <summary>In a real game: the id token from your login SDK, or a token from your backend.</summary>
        public static async Task<string> SignInAsync(string player, string? secret)
        {
            var result = await BeeAppieSdk.SignInAsync(SampleSignIn.TokenFor(player, secret));
            return result.Merged ? $"Signed in as {player}: this device's data was merged into the account" : $"Signed in as {player}";
        }

        public static async Task<string> SignOutAsync()
        {
            if (BeeAppieSdk.CurrentUser?.IsAnonymous != false)
                return "Not signed in";
            var result = await BeeAppieSdk.SignOutAsync();
            return $"Signed out, now {result.User.Username}";
        }

        /// <summary>A second account (e.g. Apple and Google) for the same player, so either signs in to the same data.</summary>
        public static async Task<string> LinkAsync(string player, string? secret)
        {
            var user = await BeeAppieSdk.Client.LinkIdentityAsync(SampleSignIn.TokenFor(player, secret));
            return $"Linked: {user.Identities.Count} account(s) now sign in to this player";
        }

        public static async Task<string> UnlinkNewestAsync()
        {
            // The last account cannot be unlinked while signed in (sign out instead).
            if (BeeAppieSdk.CurrentUser?.Identities.LastOrDefault() is not { } newest)
                return "No account linked";
            await BeeAppieSdk.Client.UnlinkIdentityAsync(newest.Id);
            return $"Unlinked {newest.Subject}";
        }

        /// <summary>Describe the player, to target announcements and push in the dashboard (e.g. plan = gold).</summary>
        public static async Task<string> SetPropertiesAsync()
        {
            var level = UnityEngine.Random.Range(1, 50);
            await BeeAppieSdk.SetUserPropertiesAsync(new Dictionary<string, object?> { ["plan"] = "gold", ["level"] = level });
            return $"Player properties saved: plan = gold, level = {level}";
        }
    }
}
