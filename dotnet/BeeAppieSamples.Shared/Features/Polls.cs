namespace BeeAppieSamples;

public static partial class SampleFeatures
{
    /// <summary>Only the ready-made screens: without them (the SDK alone), the client API has GetPollsAsync, VoteAsync and the rest.</summary>
    public static SampleFeature Polls(ISampleUi ui) => new("Engage", "🗳️", "Polls and announcements", "Votes and news from your team",
        "Ready-made screens for what your team posts in the dashboard: polls the users vote in, and news and announcements.",
        "Features/Polls.cs",
        ui.HasScreens
            ? [new SampleScreenButton("Polls", SampleScreen.Polls, SampleKind.Primary), new SampleScreenButton("Announcements", SampleScreen.Announcements)]
            : []);
}
