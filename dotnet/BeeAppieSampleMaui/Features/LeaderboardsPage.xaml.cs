using BeeAppie.Core;
using BeeAppie.Maui;

namespace BeeAppieSampleMaui;

public partial class LeaderboardsPage : FeaturePage
{
    public LeaderboardsPage() => InitializeComponent();

    private async void OnSubmitScore(object? sender, EventArgs e) => await Run(null, async () =>
    {
        // Achievements by key: one unlocked at once, one with progress towards a goal, and the score. All kept on the device at
        // once (also offline) and sent in batches with the time each happened; the ready-made UI shows "Achievement unlocked".
        var achievements = BeeAppieSdk.Instance.Achievements;
        achievements.Unlock("first-score");
        achievements.Increment("five-games");

        // The leaderboard's key, not its id, so the same code works with the test and live app keys.
        var leaderboards = BeeAppieSdk.Instance.Leaderboards;
        var score = Random.Shared.Next(1, 1000);
        leaderboards.SubmitScore("high-score", score);
        // Only to show the position here: a game would just submit and move on.
        if (await leaderboards.SendNowAsync() &&
            (await BeeAppieSdk.Instance.Client.GetMyEntriesAsync("high-score")).OrderBy(entry => entry.Position).FirstOrDefault() is { } best)
            Log($"Scored {score}: your best is {best.Score}, position {best.Position}");
        else
            Log($"Scored {score}: kept on the device, sent once BeeAppie can be reached ({leaderboards.PendingScores} waiting)");
        if (achievements.Get("five-games") is { Unlocked: false, Goal: > 1 } games)
            Log($"{games.Name}: {games.Progress} of {games.Goal}");
    });

    private async void OnRemoveScore(object? sender, EventArgs e) => await Run(null, async () =>
    {
        var lowest = (await BeeAppieSdk.Instance.Client.GetMyEntriesAsync("high-score")).OrderBy(entry => entry.Score).FirstOrDefault();
        if (lowest == null)
        {
            Log("No score to remove");
            return;
        }
        await BeeAppieSdk.Instance.Client.DeleteEntryAsync("high-score", lowest.Id);
        Log($"Removed the score {lowest.Score}");
    });

    // The ready-made pages: every leaderboard, one by key, and the achievements.
    private async void OnOpenRankings(object? sender, EventArgs e) => await Run(null, () => Navigation.PushAsync(PageFactory.GetRankingsPage()));
    private async void OnOpenHighScore(object? sender, EventArgs e) => await Run(null, () => Navigation.PushAsync(PageFactory.GetLeaderboardPage("high-score")));
    private async void OnOpenAchievements(object? sender, EventArgs e) => await Run(null, () => Navigation.PushAsync(PageFactory.GetAchievementsPage()));
}
