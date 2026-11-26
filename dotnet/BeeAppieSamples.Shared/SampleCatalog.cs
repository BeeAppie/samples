using BeeAppie.Contracts;
using BeeAppie.Core;

namespace BeeAppieSamples;

// Not part of BeeAppie: the feature list the Avalonia, Uno, WPF, .NET for Android and .NET for iOS samples show. Each feature is
// described once, with its SDK calls, in Features/; each sample only draws the home page and the feature pages.

public enum SampleKind { Primary, Plain, Danger }

/// <summary>BeeAppie's ready-made screens, which come with the UI packages (Avalonia, Uno, WPF; MAUI has its own sample).</summary>
public enum SampleScreen { Profile, Rankings, HighScore, Achievements, Support, Feedback, Polls, Announcements }

/// <summary>Views a sample draws itself on a feature page.</summary>
public enum SampleView
{
    /// <summary>Who the user is and what they allowed (<see cref="SampleFeatures.Status"/>).</summary>
    Status,
    /// <summary>The test player's name, for signing in (<see cref="ISampleUi.Player"/>).</summary>
    PlayerName,
    /// <summary>The remote config's values (<see cref="SampleFeatures.ConfigSummary"/>), kept up to date.</summary>
    Config,
    /// <summary>The UI package's inline survey view, asking <see cref="SampleFeatures.InlineSurveyKey"/>.</summary>
    InlineSurvey,
    /// <summary>The UI package's promo card.</summary>
    PromoCard,
    /// <summary>Every result of the session (<see cref="SampleLog"/>).</summary>
    Activity
}

public abstract record SampleItem;

/// <summary>A button: its result, or what went wrong, shows under the buttons.</summary>
public sealed record SampleAction(string Title, SampleKind Kind, Func<Task<string>> Run) : SampleItem;

/// <summary>A button whose work writes several results as it goes (the self test).</summary>
public sealed record SampleLiveAction(string Title, SampleKind Kind, Func<Action<string>, Task> Run) : SampleItem;

/// <summary>A button that crashes or freezes the app on purpose: not caught, or the crash would be a failed button.</summary>
public sealed record SampleUnguarded(string Title, Action Run) : SampleItem;

/// <summary>A button opening one of BeeAppie's ready-made screens.</summary>
public sealed record SampleScreenButton(string Title, SampleScreen Screen, SampleKind Kind = SampleKind.Plain) : SampleItem;

public sealed record SampleViewItem(SampleView View) : SampleItem;

/// <summary>A feature of the home page, with what its page holds.</summary>
/// <param name="Line">The line under the title on the home page.</param>
/// <param name="About">What the feature does, at the top of its page.</param>
/// <param name="File">Its code, under BeeAppieSamples.Shared/ (none for Activity).</param>
public sealed record SampleFeature(string Group, string Icon, string Title, string Line, string About, string? File, IReadOnlyList<SampleItem> Items);

/// <summary>What only the sample's own UI can do: its screens and dialogs.</summary>
public interface ISampleUi
{
    /// <summary>The sample's platform, as the self test reports it (e.g. "avalonia").</summary>
    string Platform { get; }

    /// <summary>The test player's name, as typed on the Account page.</summary>
    string Player { get; }

    /// <summary>Whether the sample has BeeAppie's ready-made screens (Avalonia, Uno, WPF), or only the SDK (.NET for Android and iOS).</summary>
    bool HasScreens { get; }

    /// <summary>Whether the sample sets up push notifications.</summary>
    bool HasPush { get; }

    Task OpenAsync(SampleScreen screen);
    Task OpenConversationAsync(string conversationId);
    Task<bool> AskConsentAsync();
    Task<SurveyResult> ShowSurveyCardAsync(string surveyKey);
    Task<bool> ShowFullscreenPromoAsync();
    Task<bool> RequestPushPermissionAsync();
    Task<bool> ConfirmAsync(string title, string message, string confirm);
}

public static class SampleCatalog
{
    /// <summary>Every feature, by group: the same groups, names and order in every BeeAppie sample.</summary>
    public static IReadOnlyList<SampleFeature> All(ISampleUi ui) => new[]
        {
            SampleFeatures.Account(ui), SampleFeatures.Privacy(ui), SampleFeatures.UserData(),
            SampleFeatures.Analytics(), SampleFeatures.RemoteConfig(), SampleFeatures.RemoteContent(),
            SampleFeatures.Leaderboards(ui), SampleFeatures.Polls(ui), SampleFeatures.Surveys(ui), SampleFeatures.Push(ui), SampleFeatures.Promos(ui),
            SampleFeatures.Support(ui),
            SampleFeatures.SelfTest(ui),
            new SampleFeature("Tools", "📜", "Activity", "Everything the sample did this session",
                "Every result of this session, newest first, whichever page it came from.", null, [new SampleViewItem(SampleView.Activity)])
        }
        // A feature the sample can't show (e.g. promos without the UI package) has no page.
        .Where(f => f.Items.Count > 0)
        .ToArray();

    /// <summary>
    /// Runs one button: waits for BeeAppie to start, then returns its result or what went wrong, for the page (and
    /// <see cref="SampleLog"/>, with the time).
    /// </summary>
    public static async Task<string> RunAsync(SampleAction action)
    {
        try
        {
            // Started, not "has a user": there is none until one is needed, and the features that need one create it.
            if (!await BeeAppieSdk.Instance.EnsureStartedAsync())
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
    private static readonly List<string> Lines = [];

    /// <summary>A line was added (on the thread that added it).</summary>
    public static event Action<string>? Added;

    public static IReadOnlyList<string> All
    {
        get
        {
            lock (Lines)
                return Lines.ToArray();
        }
    }

    /// <summary>Adds a result with the time; returns the line, or "" for an empty result (nothing to say).</summary>
    public static string Add(string message)
    {
        if (string.IsNullOrEmpty(message))
            return "";
        Console.WriteLine($"[BeeAppieSample] {message}");
        var line = $"{DateTime.Now:HH:mm:ss} {message}";
        lock (Lines)
            Lines.Insert(0, line);
        Added?.Invoke(line);
        return line;
    }
}
