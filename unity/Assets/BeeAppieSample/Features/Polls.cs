#nullable enable
using System.Linq;
using System.Threading.Tasks;
using BeeAppie.Unity;

namespace BeeAppieSample
{
    public static partial class SampleFeatures
    {
        public static SampleFeature Polls() => new SampleFeature("Engage", "Polls and announcements", "Votes and news from your team",
            "What your team posts in the dashboard: polls the players vote in, and news and announcements. Unity has no ready-made screens for " +
            "these: draw them in your game from these calls.",
            "Features/Polls.cs",
            new SampleAction("Vote in an open poll", SampleKind.Primary, VoteAsync),
            new SampleAction("Show the announcements", SampleKind.Plain, AnnouncementsAsync));

        /// <summary>Votes for the first option of the first open poll not voted yet, and shows its results.</summary>
        public static async Task<string> VoteAsync()
        {
            var polls = await BeeAppieSdk.Client.GetPollsAsync();
            var poll = polls.FirstOrDefault(p => !p.HasVoted && p.Options.Any(o => !o.IsOther));
            if (poll == null)
                return polls.Count == 0 ? "No open polls" : $"Already voted in all {polls.Count} poll(s)";
            var option = poll.Options.First(o => !o.IsOther);
            await BeeAppieSdk.Client.VoteAsync(poll.Id, new[] { new PollChoice { OptionId = option.Id } });
            var results = await BeeAppieSdk.Client.GetPollResultsAsync(poll.Id);
            return $"Voted \"{option.Text}\" in \"{poll.Title}\":\n" +
                   string.Join("\n", results.Options.Select(o => $"  {o.Text}: {o.VoteCount}"));
        }

        public static async Task<string> AnnouncementsAsync()
        {
            var all = await BeeAppieSdk.Client.GetCommunicationsAsync();
            if (all.Count == 0)
                return "No announcements";
            // Counted in the dashboard's view statistics.
            foreach (var unread in all.Where(c => !BeeAppieSdk.IsCommunicationRead(c)))
                await BeeAppieSdk.MarkCommunicationViewedAsync(unread.Id);
            return "Announcements:\n" + string.Join("\n", all.Select(c => $"  {c.Title}"));
        }
    }
}
