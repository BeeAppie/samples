using System.Text.Json;
using BeeAppie.Client;
using BeeAppie.Contracts;
using BeeAppie.Core;

namespace BeeAppieSamples;

/// <summary>
/// Every feature without a page, in turn, as an app would use them; a failure is written and the rest still run. A step that
/// needs something set up in the dashboard first (the sample's content, the User data switch) says what, as SETUP, without
/// failing. Returns how many failed (the desktop sample's exit code, for scripts).
/// </summary>
public static class SampleSelfTest
{
    public static async Task<int> RunAsync(BeeAppieSdk beeAppie, string platform, Action<string> write)
    {
        var failed = 0;
        async Task Step(string title, Func<Task<string>> work)
        {
            try
            {
                write($"OK   {title}: {await work()}");
            }
            catch (SetupNeeded e)
            {
                write($"SETUP {title}: {e.Message}");
            }
            catch (BeeAppieApiException e) when (e.Code == ErrorCodes.NotFound)
            {
                write($"SETUP {title}: {e.Message} {AddContent}");
            }
            catch (Exception e)
            {
                failed++;
                write($"FAIL {title}: {e.GetType().Name}: {e.Message}");
            }
        }

        write("Self test started");
        if (SampleKey.InUse is { } keyInUse)
            write($"KEY  {keyInUse}");
        // A new install has no user until a feature needs one (consent, a score…), and its session starts in the background.
        await Step("Start", async () => $"{await beeAppie.EnsureStartedAsync()}, user {beeAppie.Client.CurrentUser?.Id ?? "none yet (made when a feature needs one)"}");
        await Step("Consent", async () =>
        {
            await beeAppie.SetConsentAsync(new ConsentDto { EventPermission = true, IssuesPermission = true, SessionPermission = true });
            return $"user {beeAppie.Client.CurrentUser?.Id ?? "none yet"}, session {beeAppie.CurrentSessionId ?? "starting in the background"}";
        });
        // No Screen() here: the screen the user is on goes with errors, and groups freezes .NET cannot name.
        await Step("Event", () =>
        {
            beeAppie.TrackEvent("self_test", new Dictionary<string, string> { ["platform"] = platform });
            return Task.FromResult("tracked");
        });
        await Step("Sign in", async () =>
        {
            if (!SampleSignIn.Available)
                throw new SetupNeeded(SampleSignIn.HowTo);
            var result = await beeAppie.SignInAsync(SampleSignIn.TokenFor("sample-player-1"));
            var me = await beeAppie.Client.UpdateMeAsync(new UpdateUserRequest { Username = $"{platform}-player" });
            return $"{result.User.Id} (merged: {result.Merged}), username {me.Username}";
        });
        await Step("User properties", async () =>
        {
            await beeAppie.SetUserPropertiesAsync(new Dictionary<string, object?> { ["plan"] = "gold", ["level"] = 7, ["beta"] = true });
            return "set";
        });
        await Step("User data", async () =>
        {
            // Needs a signed-in user and the app's "User data" switch; nothing here throws, so the result says whether it arrived.
            var launches = beeAppie.UserData.Get("settings", "sample") is { } saved && saved.TryGetProperty("launches", out var n) ? n.GetInt32() : 0;
            // Written out rather than serialized: trimmed and AOT-compiled apps have no reflection-based JSON.
            beeAppie.UserData.Put("settings", "sample", JsonDocument.Parse($$"""{"theme":"dark","launches":{{launches + 1}}}""").RootElement);
            var sent = await beeAppie.UserData.RefreshAsync();
            if (!sent && beeAppie.CurrentUser?.IsAnonymous != false)
                throw new SetupNeeded("user data is kept for signed-in users only (see Sign in)");
            return $"launches {launches + 1}, {(sent ? "stored on BeeAppie" : $"{beeAppie.UserData.PendingWrites} write(s) waiting (is User data on? A paid plan's switch, in the app's settings)")}";
        });
        await Step("Entitlements", async () =>
        {
            var entitlements = await beeAppie.RefreshEntitlementsAsync();
            return entitlements.Active.Count == 0
                ? "none (grant \"premium\" to this user in the dashboard, then run again)"
                : $"premium={beeAppie.HasEntitlement("premium")}, active: {string.Join(", ", entitlements.Active.Select(e => e.Key))}";
        });
        await Step("Remote config", async () =>
        {
            var config = await beeAppie.RefreshConfigAsync();
            if (config.GetString("welcome_message") == null)
                throw new SetupNeeded("the app has no welcome_message value. " + AddContent);
            return $"welcome_message={config.GetString("welcome_message")}, new_shop={config.IsEnabled("new_shop")}, max_lives={config.GetLong("max_lives")}";
        });
        await Step("Leaderboard", async () =>
        {
            var entry = await beeAppie.Client.SubmitScoreAsync("high-score", Random.Shared.Next(100, 5000));
            var top = await beeAppie.Client.GetTopEntriesAsync("high-score", 3);
            return $"scored {entry.Score}, position {entry.Position}; top {string.Join(", ", top.Select(e => e.Score))}";
        });
        await Step("Achievements", async () =>
        {
            // Queued: applied to the copy on the device at once, whatever the network; then sent with their times.
            var achievements = beeAppie.Achievements;
            achievements.Unlock("first-score");
            achievements.Increment("five-games");
            if (!achievements.IsUnlocked("first-score") && achievements.FetchedAt != null)
                throw new InvalidOperationException("the unlock is not in the copy on the device");
            if (!await achievements.RefreshAsync())
                throw new InvalidOperationException($"not sent: {achievements.PendingWrites} waiting");
            if (achievements.Current.Count == 0)
                throw new SetupNeeded("the app has no achievements. " + AddContent);
            if (achievements.PendingWrites > 0)
                throw new InvalidOperationException($"{achievements.PendingWrites} still waiting (consent mode?)");
            return string.Join(", ", achievements.Current.Select(a => $"{a.Key}={a.Progress}{(a.Unlocked ? " ✓" : "")}"));
        });
        await Step("Polls", async () =>
        {
            var polls = await beeAppie.Client.GetPollsAsync();
            if (polls.Count == 0)
                throw new SetupNeeded("the app has no open poll. " + AddContent);
            if (polls.FirstOrDefault(p => !p.HasVoted && p.Options.Count > 0) is not { } poll)
                return $"{polls.Count} poll(s), all voted";
            await beeAppie.Client.VoteAsync(poll.Id, [new SelectedPollOption { OptionId = poll.Options[0].Id }]);
            return $"voted in {poll.Title}: {(await beeAppie.Client.GetPollResultsAsync(poll.Id)).TotalVotes} vote(s)";
        });
        await Step("Announcements", async () =>
        {
            var items = await beeAppie.Client.GetCommunicationsAsync();
            if (items.Count == 0)
                throw new SetupNeeded("the app has no announcement. " + AddContent);
            if (items.FirstOrDefault() is { } first)
            {
                await beeAppie.Client.MarkCommunicationViewedAsync(first.Id);
                await beeAppie.Client.MarkCommunicationAcknowledgedAsync(first.Id);
            }
            return $"{items.Count}, first read and acknowledged";
        });
        await Step("Feedback", async () =>
            $"conversation {(await beeAppie.Client.SubmitFeedbackAsync(FeedbackCategory.Idea, $"Sent from the {platform} sample", 5)).Id}");
        await Step("Chat in real time", async () =>
        {
            var chat = await beeAppie.GetChatAsync();
            var conversation = await beeAppie.Client.CreateConversationAsync($"{platform} real time");
            await chat.JoinConversationAsync(conversation.Id);
            var received = new TaskCompletionSource<string>();
            chat.MessageReceived += message => received.TrySetResult(message.Text ?? "");
            await beeAppie.Client.SendMessageAsync(conversation.Id, $"Live from {platform}");
            return $"received \"{await received.Task.WaitAsync(TimeSpan.FromSeconds(10))}\" over the live connection";
        });
        await Step("Handled error", () =>
        {
            beeAppie.AddBreadcrumb("About to check out an empty cart");
            try
            {
                Cart.Checkout(new Cart(0));
            }
            catch (InvalidOperationException e)
            {
                beeAppie.ReportException(e, new Dictionary<string, string> { ["screen"] = "cart" });
            }
            return Task.FromResult("reported");
        });
        await Step("Export my data", async () => $"{new FileInfo(await beeAppie.ExportUserDataAsync()).Length} bytes");
        await Step("Flush", async () =>
        {
            await beeAppie.FlushAsync();
            return "sent";
        });
        write(failed == 0 ? "Self test finished: everything OK" : $"Self test finished: {failed} failed");
        return failed;
    }

    private const string AddContent =
        "In the dashboard: your app's settings › Setup › \"Add the sample's content to Test\" (or create it yourself).";

    /// <summary>A step that needs something set up first: said as SETUP, not counted as failed.</summary>
    private sealed class SetupNeeded(string message) : Exception(message);

    /// <summary>An exception nothing catches (the build's <see cref="SampleSettings.CrashKind"/>): the app ends, and the next launch sends the report.</summary>
    public static void Crash(BeeAppieSdk beeAppie) => SampleCrashes.Crash(beeAppie, SampleSettings.CrashKind);
}

internal sealed record Cart(int Items)
{
    public static void Checkout(Cart? cart)
    {
        if (cart!.Items == 0)
            throw new InvalidOperationException("The cart is empty.");
    }
}
