namespace BeeAppieSamples;

public static partial class SampleFeatures
{
    public static SampleFeature Account(ISampleUi ui) => new("Users", "👤", "Account", "Sign in, link accounts, user properties",
        "Users start anonymous on each device. Sign in with the same player name on another device: both share scores, chats and votes." +
        (SampleSignIn.Available ? "" : " " + SampleSignIn.HowTo),
        "Features/Account.cs",
        [
            new SampleViewItem(SampleView.Status),
            new SampleViewItem(SampleView.PlayerName),
            new SampleAction("Sign in as this test player", SampleKind.Primary, () => SignInAsync(ui.Player)),
            new SampleAction("Sign out", SampleKind.Plain, SignOutAsync),
            new SampleAction("Link the player above as a second account", SampleKind.Plain, () => LinkAsync(ui.Player)),
            new SampleAction("Unlink the newest account", SampleKind.Plain, UnlinkNewestAsync),
            new SampleAction("Set user properties (plan, level)", SampleKind.Plain, SetPropertiesAsync)
        ]);

    /// <summary>In a real app: the id token from your login SDK, or a token from your backend.</summary>
    public static async Task<string> SignInAsync(string player)
    {
        var result = await BeeAppie.SignInAsync(SampleSignIn.TokenFor(player));
        return result.Merged ? $"Signed in as {player}: this device's data was merged into the account" : $"Signed in as {player}";
    }

    public static async Task<string> SignOutAsync()
    {
        if (BeeAppie.CurrentUser?.IsAnonymous != false)
            return "Not signed in";
        await BeeAppie.SignOutAsync();
        return "Signed out: continuing as a new anonymous user";
    }

    /// <summary>A second account (e.g. Apple and Google) for the same user, so either signs in to the same data.</summary>
    public static async Task<string> LinkAsync(string player)
    {
        var user = await BeeAppie.Client.LinkIdentityAsync(SampleSignIn.TokenFor(player));
        return $"Linked: {user.Identities.Count} account(s) now sign in to this user";
    }

    public static async Task<string> UnlinkNewestAsync()
    {
        // The last account cannot be unlinked while signed in (sign out instead).
        if (BeeAppie.CurrentUser?.Identities.OrderByDescending(i => i.CreatedAt).FirstOrDefault() is not { } newest)
            return "No account linked";
        await BeeAppie.Client.UnlinkIdentityAsync(newest.Id);
        return $"Unlinked {newest.Subject}";
    }

    /// <summary>Describe the user, to target announcements and push in the dashboard (e.g. plan = gold).</summary>
    public static async Task<string> SetPropertiesAsync()
    {
        var level = Random.Shared.Next(1, 50);
        await BeeAppie.SetUserPropertiesAsync(new Dictionary<string, object?> { ["plan"] = "gold", ["level"] = level });
        return $"User properties saved: plan = gold, level = {level}";
    }
}
