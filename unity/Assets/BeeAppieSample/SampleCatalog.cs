#nullable enable
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BeeAppie.Unity;
using UnityEngine;

namespace BeeAppieSample
{
    // Not part of BeeAppie: the feature list the sample shows. Each feature is described once, with its SDK calls, in
    // Features/; SampleApp only draws the home page and the feature pages.

    public enum SampleKind { Primary, Plain, Danger }

    /// <summary>Views the sample draws itself on a feature page.</summary>
    public enum SampleView
    {
        /// <summary>Who the player is and what they allowed (<see cref="SampleFeatures.Status"/>).</summary>
        Status,
        /// <summary>The test player's name, for signing in (<see cref="ISampleUi.Player"/>).</summary>
        PlayerName,
        /// <summary>The remote config's values (<see cref="SampleFeatures.ConfigSummary"/>), kept up to date.</summary>
        Config,
        /// <summary>The UI package's promo card.</summary>
        PromoCard,
        /// <summary>Every result of the session (<see cref="SampleLog"/>).</summary>
        Activity
    }

    public abstract class SampleItem
    {
    }

    /// <summary>A button: its result, or what went wrong, shows under the buttons.</summary>
    public sealed class SampleAction : SampleItem
    {
        public SampleAction(string title, SampleKind kind, Func<Task<string>> run) => (Title, Kind, Run) = (title, kind, run);
        public string Title { get; }
        public SampleKind Kind { get; }
        public Func<Task<string>> Run { get; }
    }

    /// <summary>A button whose work writes several results as it goes (the self test).</summary>
    public sealed class SampleLiveAction : SampleItem
    {
        public SampleLiveAction(string title, SampleKind kind, Func<Action<string>, Task> run) => (Title, Kind, Run) = (title, kind, run);
        public string Title { get; }
        public SampleKind Kind { get; }
        public Func<Action<string>, Task> Run { get; }
    }

    /// <summary>A button that throws on purpose: not caught, or the exception would be a failed button.</summary>
    public sealed class SampleUnguarded : SampleItem
    {
        public SampleUnguarded(string title, Action run) => (Title, Run) = (title, run);
        public string Title { get; }
        public Action Run { get; }
    }

    public sealed class SampleViewItem : SampleItem
    {
        public SampleViewItem(SampleView view) => View = view;
        public SampleView View { get; }
    }

    /// <summary>A feature of the home page, with what its page holds.</summary>
    public sealed class SampleFeature
    {
        /// <param name="line">The line under the title on the home page.</param>
        /// <param name="about">What the feature does, at the top of its page.</param>
        /// <param name="file">Its code, under Assets/BeeAppieSample/ (none for Activity).</param>
        public SampleFeature(string group, string title, string line, string about, string? file, params SampleItem[] items) =>
            (Group, Title, Line, About, File, Items) = (group, title, line, about, file, items);

        public string Group { get; }
        public string Title { get; }
        public string Line { get; }
        public string About { get; }
        public string? File { get; }
        public IReadOnlyList<SampleItem> Items { get; }
    }

    /// <summary>What only the sample's own UI can do.</summary>
    public interface ISampleUi
    {
        /// <summary>The test player's name, as typed on the Account page.</summary>
        string Player { get; }

        /// <summary>A local development build's test sign-in secret; null in the public samples (<see cref="SampleSignIn"/>).</summary>
        string? SignInSecret { get; }

        /// <summary>The game as it looks now, as a JPEG.</summary>
        Task<byte[]?> ScreenshotAsync();

        Task<bool> ConfirmAsync(string title, string message, string confirm);
    }

    public static class SampleCatalog
    {
        /// <summary>Every feature, by group: the same groups, names and order in every BeeAppie sample.</summary>
        public static IReadOnlyList<SampleFeature> All(ISampleUi ui) => new[]
        {
            SampleFeatures.Account(ui), SampleFeatures.Privacy(ui), SampleFeatures.UserData(),
            SampleFeatures.Analytics(), SampleFeatures.RemoteConfig(), SampleFeatures.RemoteContent(),
            SampleFeatures.Leaderboards(), SampleFeatures.Polls(), SampleFeatures.Surveys(), SampleFeatures.Push(), SampleFeatures.Promos(),
            SampleFeatures.Support(ui),
            SampleFeatures.SelfTest(ui),
            new SampleFeature("Tools", "Activity", "Everything the sample did this session",
                "Every result of this session, newest first, whichever page it came from.", null, new SampleViewItem(SampleView.Activity))
        };

        /// <summary>
        /// Runs one button: waits for BeeAppie to start, then returns its result or what went wrong, for the page (and
        /// <see cref="SampleLog"/>, with the time).
        /// </summary>
        public static async Task<string> RunAsync(SampleAction action)
        {
            try
            {
                // Started, not "has a player": there is none until one is needed, and the features that need one create it.
                if (!await BeeAppieSdk.EnsureStartedAsync())
                    return SampleLocal.NotConnected;
                return await action.Run();
            }
            catch (Exception e)
            {
                return $"{action.Title} failed: {e.Message}";
            }
        }
    }

    /// <summary>Every result of the session, newest first, for the Activity page and the console ([BeeAppieSample]).</summary>
    public static class SampleLog
    {
        private static readonly List<string> Lines = new List<string>();

        /// <summary>A line was added (on the main thread: Unity runs the sample's awaits there).</summary>
        public static event Action<string>? Added;

        public static IReadOnlyList<string> All => Lines.ToArray();

        /// <summary>Adds a result with the time; returns the line, or "" for an empty result (nothing to say).</summary>
        public static string Add(string message)
        {
            if (string.IsNullOrEmpty(message))
                return "";
            Debug.Log($"[BeeAppieSample] {message}");
            var line = $"{DateTime.Now:HH:mm:ss} {message}";
            Lines.Insert(0, line);
            if (Lines.Count > 200)
                Lines.RemoveAt(Lines.Count - 1);
            Added?.Invoke(line);
            return line;
        }
    }
}
