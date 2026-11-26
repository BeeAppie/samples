namespace BeeAppieSamples;

public static partial class SampleFeatures
{
    public static SampleFeature Leaderboards(ISampleUi ui) => new("Engage", "🏆", "Leaderboards and achievements", "Scores, rankings, unlocks",
        "Scores come from your app's code: this submits a random score to \"high-score\", unlocks \"First score\" and moves \"Five games\" along " +
        "(all created by Setup › Add the sample's content to Test, in the dashboard).",
        "Features/Leaderboards.cs",
        [
            new SampleAction("Submit a random score", SampleKind.Primary, PlayGameAsync),
            new SampleAction("Remove my lowest score", SampleKind.Plain, RemoveLowestScoreAsync),
            // The ready-made screens: every leaderboard, one by key, and the achievements.
            .. ui.HasScreens
                ? new SampleItem[]
                {
                    new SampleScreenButton("Leaderboards", SampleScreen.Rankings),
                    new SampleScreenButton("High score leaderboard", SampleScreen.HighScore),
                    new SampleScreenButton("Achievements", SampleScreen.Achievements)
                }
                : []
        ]);

    /// <summary>By key, not id, so the same code works with the test and live app keys (all created by Setup › Add the sample's content to Test, in the dashboard).</summary>
    public static async Task<string> PlayGameAsync()
    {
        // One achievement unlocked at once, one with progress towards a goal, and the score: all kept on the device at once
        // (also offline) and sent in batches with the time each happened. The ready-made UI shows "Achievement unlocked".
        var achievements = BeeAppie.Achievements;
        achievements.Unlock("first-score");
        achievements.Increment("five-games");
        var score = Random.Shared.Next(1, 1000);
        BeeAppie.Leaderboards.SubmitScore("high-score", score);
        var lines = new List<string>();
        // Only to show the position here: a game would just submit and move on.
        if (await BeeAppie.Leaderboards.SendNowAsync() && (await BeeAppie.Client.GetMyEntriesAsync("high-score")).OrderBy(e => e.Position).FirstOrDefault() is { } best)
            lines.Add($"Scored {score}: your best is {best.Score}, position {best.Position}");
        else
            lines.Add($"Scored {score}: kept on the device, sent once BeeAppie can be reached ({BeeAppie.Leaderboards.PendingScores} waiting)");
        if (achievements.Get("five-games") is { Unlocked: false, Goal: > 1 } games)
            lines.Add($"{games.Name}: {games.Progress} of {games.Goal}");
        if (achievements.PendingWrites > 0)
            lines.Add($"{achievements.PendingWrites} achievement change(s) to send");
        return string.Join("\n", lines);
    }

    public static async Task<string> RemoveLowestScoreAsync()
    {
        var lowest = (await BeeAppie.Client.GetMyEntriesAsync("high-score")).OrderBy(e => e.Score).FirstOrDefault();
        if (lowest == null)
            return "No score to remove";
        await BeeAppie.Client.DeleteEntryAsync("high-score", lowest.Id);
        return $"Removed the score {lowest.Score}";
    }
}
