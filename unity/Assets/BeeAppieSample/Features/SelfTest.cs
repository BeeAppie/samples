#nullable enable
using System;
using System.Threading.Tasks;
using BeeAppie.Unity;

namespace BeeAppieSample
{
    public static partial class SampleFeatures
    {
        public static SampleFeature SelfTest(ISampleUi ui) => new SampleFeature("Tools", "Self test", "Try every feature at once, check the connection",
            "Every feature without a screen, in turn: the results say which worked. Or just check that the game reaches BeeAppie.",
            "Features/SelfTest.cs",
            new SampleLiveAction("Run the self test", SampleKind.Primary, write => SelfTestAsync(ui.SignInSecret, write)),
            new SampleAction("Check the connection to BeeAppie", SampleKind.Plain, CheckConnectionAsync));

        public static async Task<string> CheckConnectionAsync()
        {
            var status = await BeeAppieSdk.Client.GetStatusAsync();
            return $"BeeAppie {status.Version}, server clock {status.ServerTime.LocalDateTime:T}";
        }

        /// <summary>
        /// Every feature without a screen, in turn: one line each, OK or what went wrong. A step that needs something set up in the
        /// dashboard first (the sample's content, sign-in) says what, as SETUP, without failing.
        /// </summary>
        public static async Task SelfTestAsync(string? secret, Action<string> write)
        {
            var steps = new (string Name, Func<Task<string>> Run)[]
            {
                ("Connection", CheckConnectionAsync),
                ("Consent", AllowEverythingAsync),
                ("Event", () => Task.FromResult(TrackEvent())),
                ("Handled error", () => Task.FromResult(ReportHandledError())),
                ("Send queue", FlushAsync),
                ("Player properties", SetPropertiesAsync),
                ("Score and achievements", PlayGameAsync),
                ("Leaderboard", TopScoresAsync),
                ("Achievements", () => NeedsContent(AchievementsAsync, "No achievements", "the app has no achievements")),
                ("Remote config", async () =>
                {
                    var config = await BeeAppieSdk.RefreshConfigAsync();
                    if (config.GetString("welcome_message", null) == null)
                        throw new SampleSetupNeeded("the app has no welcome_message value. " + SampleSetupNeeded.AddContent);
                    return $"welcome_message = \"{config.GetString("welcome_message", null)}\"";
                }),
                ("Entitlements", EntitlementsAsync),
                ("Sign in", () => SignInAsync("unity-self-test", secret)),
                ("User data", UserDataAsync),
                ("Remote content", () => RemoteContentAsync()),
                ("Feedback", SendFeedbackAsync),
                ("Conversation", () => ReportProblemAsync(null)),
                ("Close conversation", CloseLatestAsync),
                ("Real-time chat", RealTimeChatAsync),
                ("Poll", () => NeedsContent(VoteAsync, "No open polls", "the app has no open poll")),
                ("Announcements", () => NeedsContent(AnnouncementsAsync, "No announcements", "the app has no announcement")),
                ("Sign out", SignOutAsync)
            };
            write("Self test…");
            if (SampleKey.InUse is { } keyInUse)
                write($"KEY  {keyInUse}");
            var failed = 0;
            foreach (var (name, run) in steps)
            {
                try
                {
                    write($"OK {name}: {(await run()).Replace("\n", " · ")}");
                }
                catch (SampleSetupNeeded e)
                {
                    write($"SETUP {name}: {e.Message}");
                }
                catch (BeeAppieApiException e) when (e.Code == "not_found")
                {
                    write($"SETUP {name}: {e.Message} {SampleSetupNeeded.AddContent}");
                }
                catch (Exception e)
                {
                    failed++;
                    write($"FAILED {name}: {e.Message}");
                }
            }
            write(failed == 0 ? "Self test done" : $"Self test done: {failed} failed");
        }

        /// <summary>The step's answer, or SETUP when it says the content "Add the sample's content to Test" makes is missing.</summary>
        private static async Task<string> NeedsContent(Func<Task<string>> step, string nothing, string why)
        {
            var result = await step();
            return result == nothing ? throw new SampleSetupNeeded($"{why}. {SampleSetupNeeded.AddContent}") : result;
        }
    }
}
