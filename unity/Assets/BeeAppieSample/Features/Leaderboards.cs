#nullable enable
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BeeAppie.Unity;

namespace BeeAppieSample
{
    public static partial class SampleFeatures
    {
        public static SampleFeature Leaderboards() => new SampleFeature("Engage", "Leaderboards and achievements", "Scores, rankings, unlocks",
            "Scores come from your game's code: this submits a random score to \"high-score\", unlocks \"First score\" and moves \"Five games\" along " +
            "(all created by Setup › Add the sample's content to Test, in the dashboard).",
            "Features/Leaderboards.cs",
            new SampleAction("Submit a random score", SampleKind.Primary, PlayGameAsync),
            new SampleAction("Show the top 5", SampleKind.Plain, TopScoresAsync),
            new SampleAction("Show my achievements", SampleKind.Plain, AchievementsAsync),
            new SampleAction("Remove my lowest score", SampleKind.Plain, RemoveLowestScoreAsync));

        /// <summary>By key, not id, so the same code works with the test and live app keys.</summary>
        public static async Task<string> PlayGameAsync()
        {
            // Achievements and the score: on the device at once (also offline) and sent in batches with the time each happened.
            // The UI package shows "Achievement unlocked" by itself.
            var achievements = BeeAppieSdk.Achievements;
            achievements.Unlock("first-score");
            achievements.Increment("five-games");
            var score = UnityEngine.Random.Range(1, 1000);
            var leaderboards = BeeAppieSdk.Leaderboards;
            leaderboards.SubmitScore("high-score", score);
            var lines = new List<string>();
            // Only to show the position here: a game would just submit and move on.
            if (await leaderboards.SendNowAsync() && (await BeeAppieSdk.Client.GetMyEntriesAsync("high-score")).OrderBy(e => e.Position).FirstOrDefault() is { } best)
                lines.Add($"Scored {score}: your best is {best.Score}, position {best.Position}");
            else
                lines.Add($"Scored {score}: kept on the device, sent once BeeAppie can be reached ({leaderboards.PendingScores} waiting)");
            if (achievements.Get("five-games") is { Unlocked: false, Goal: > 1 } games)
                lines.Add($"{games.Name}: {games.Progress} of {games.Goal}");
            if (achievements.PendingWrites > 0)
                lines.Add($"{achievements.PendingWrites} achievement change(s) to send");
            return string.Join("\n", lines);
        }

        public static async Task<string> TopScoresAsync()
        {
            var top = await BeeAppieSdk.Client.GetTopEntriesAsync("high-score", 5);
            return top.Count == 0 ? "No scores yet" : "Top 5:\n" + string.Join("\n", top.Select(e => $"  {e.Position}. {e.Username} {e.Score}"));
        }

        public static async Task<string> AchievementsAsync()
        {
            // The copy on the device, refreshed first (it shows what the device has when BeeAppie can't be reached).
            await BeeAppieSdk.Achievements.RefreshAsync();
            var all = BeeAppieSdk.Achievements.Current;
            return all.Count == 0 ? "No achievements" : "Achievements:\n" + string.Join("\n",
                all.Select(a => $"  {a.Name}: {(a.Progress >= a.Goal ? "unlocked" : $"{a.Progress} of {a.Goal}")} ({a.Points} points)"));
        }

        public static async Task<string> RemoveLowestScoreAsync()
        {
            var lowest = (await BeeAppieSdk.Client.GetMyEntriesAsync("high-score")).OrderBy(e => e.Score).FirstOrDefault();
            if (lowest == null)
                return "No score to remove";
            await BeeAppieSdk.Client.DeleteEntryAsync("high-score", lowest.Id);
            return $"Removed the score {lowest.Score}";
        }
    }
}
