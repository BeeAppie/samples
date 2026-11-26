#nullable enable
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BeeAppie.Unity;

namespace BeeAppieSample
{
    public static partial class SampleFeatures
    {
        public static SampleFeature Analytics() => new SampleFeature("Measure", "Analytics and errors", "Events, handled errors, exceptions",
            "Events are sent together, every 30 seconds or when the game is paused. Scenes, screens and steps form the trail shown with each error.",
            "Features/Analytics.cs",
            new SampleAction("Track an event", SampleKind.Primary, () => Task.FromResult(TrackEvent())),
            new SampleAction("Report a handled error (with a trail)", SampleKind.Plain, () => Task.FromResult(ReportHandledError())),
            new SampleAction("Send queued events and reports now", SampleKind.Plain, FlushAsync),
            new SampleUnguarded("Throw an exception nothing catches", Throw));

        /// <summary>Events are sent together (every 30 seconds, or when the game is paused).</summary>
        public static string TrackEvent()
        {
            BeeAppieSdk.TrackEvent("sample_button_tapped", new Dictionary<string, string> { ["screen"] = "analytics" });
            return "Event queued: it is sent with the next batch";
        }

        /// <summary>Steps of your own join the trail of scenes and events shown with the error in the dashboard.</summary>
        public static string ReportHandledError()
        {
            BeeAppieSdk.AddBreadcrumb("Opened the shop");
            BeeAppieSdk.AddBreadcrumb("Tapped Buy");
            try
            {
                throw new InvalidOperationException("Something went wrong in the sample");
            }
            catch (Exception e)
            {
                BeeAppieSdk.ReportException(e, new Dictionary<string, string> { ["cart_items"] = "3" });
            }
            return "Error reported, with a trail";
        }

        public static async Task<string> FlushAsync()
        {
            await BeeAppieSdk.FlushAsync();
            return "Queued events and reports sent";
        }

        /// <summary>Unity logs an exception nothing caught and carries on; BeeAppie reports it with the next batch.</summary>
        public static void Throw()
        {
            SampleLog.Add("Thrown: Unity logs it and carries on, and BeeAppie reports it with the next batch");
            BeeAppieSdk.AddBreadcrumb("About to throw on purpose");
            throw new InvalidOperationException("Sample exception nothing caught");
        }
    }
}
