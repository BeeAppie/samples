using BeeAppie.Contracts;
using BeeAppie.Core;
using BeeAppie.Maui;
using BeeAppieSamples;

namespace BeeAppieSampleMaui;

public partial class MainPage : ContentPage
{
    /// <summary>Every feature, by group: the same groups, names and order in every BeeAppie sample.</summary>
    private static readonly (string Group, (string Icon, string Title, string About, Func<Page> Open)[] Features)[] Groups =
    [
        ("Users", [
            ("👤", "Account", "Sign in, link accounts, user properties", () => new AccountPage()),
            ("🔒", "Privacy", "Consent, download or delete my data", () => new PrivacyPage()),
            ("💾", "User data", "Private settings and saves, synced", () => new UserDataPage()),
        ]),
        ("Measure", [
            ("📈", "Analytics and errors", "Events, handled errors, crashes, freezes", () => new AnalyticsPage()),
            ("🎛️", "Remote config and entitlements", "Values, flags and unlocks from the dashboard", () => new RemoteConfigPage()),
            ("📰", "Remote content", "Lists your team edits in the dashboard", () => new RemoteContentPage()),
        ]),
        ("Engage", [
            ("🏆", "Leaderboards and achievements", "Scores, rankings, unlocks", () => new LeaderboardsPage()),
            ("🗳️", "Polls and announcements", "Votes and news from your team", () => new PollsPage()),
            ("⭐", "Feature surveys", "One question, inline or over the screen", () => new SurveysPage()),
            ("🔔", "Push notifications", "Permission, opt-out, opening the right page", () => new PushPage()),
            ("📣", "Promos", "Your other apps: card, fullscreen, banner", () => new PromosPage()),
        ]),
        ("Support", [
            ("💬", "Support and feedback", "Chat with your team, feedback, screenshots", () => new SupportPage()),
        ]),
        ("Tools", [
            ("🧪", "Self test", "Try every feature at once, check the connection", () => new SelfTestPage()),
            ("📜", "Activity", "Everything the sample did this session", () => new ActivityPage()),
        ]),
    ];

    /// <summary>The sample's colors and styles (Resources/Styles), which a page's own Resources don't include.</summary>
    private static ResourceDictionary AppResources => Application.Current!.Resources;

    public MainPage()
    {
        InitializeComponent();
        foreach (var (group, features) in Groups)
        {
            FeatureList.Add(new Label { Text = group.ToUpperInvariant(), Style = (Style)AppResources["GroupTitle"] });
            var rows = new VerticalStackLayout();
            for (var i = 0; i < features.Length; i++)
            {
                if (i > 0) rows.Add(new BoxView { HeightRequest = 1, Color = (Color)AppResources["CardBorder"], Margin = new Thickness(56, 0, 0, 0) });
                rows.Add(FeatureRow(features[i]));
            }
            FeatureList.Add(new Border { Style = (Style)AppResources["Card"], Padding = new Thickness(0), Content = rows });
        }

        KeyLabel.Text = SampleKey.InUse;
        ChangeKeyButton.Text = SampleKey.Change;
        ChangeKeyButton.IsVisible = SampleKey.CanChange;

        var beeAppie = BeeAppieSdk.Instance;
        beeAppie.UserChanged += (_, _) => MainThread.BeginInvokeOnMainThread(UpdateStatus);
        // Suspended from the dashboard: say until when and why, instead of failing silently.
        beeAppie.Suspended += (_, suspension) => MainThread.BeginInvokeOnMainThread(() => ShowSuspension(suspension));
        // New values arrive at start, when the user changes and when the app returns to the foreground.
        beeAppie.ConfigChanged += (_, config) => MainThread.BeginInvokeOnMainThread(() => ShowConfig(config));
        // A tapped notification: open what it is about.
        beeAppie.PushNotificationOpened += (_, push) => MainThread.BeginInvokeOnMainThread(async () =>
        {
            if (push.ConversationId != null)
                await Navigation.PushAsync(await PageFactory.GetConversationPageAsync(push.ConversationId));
            else if (push.CommunicationId != null)
                await Navigation.PushAsync(PageFactory.GetCommunicationsPage());
            SampleLog.Add("Opened from a notification");
        });
    }

    /// <summary>Forgets the pasted key: the sample asks for one at the next launch.</summary>
    private void OnChangeKey(object? sender, EventArgs e)
    {
        SampleKey.Forget();
        KeyLabel.Text = SampleKey.Forgotten;
        ChangeKeyButton.IsVisible = false;
    }

    /// <summary>A tappable row: icon, name and a line about the feature; opens its page.</summary>
    private View FeatureRow((string Icon, string Title, string About, Func<Page> Open) feature)
    {
        var row = new Grid
        {
            ColumnDefinitions = { new(new GridLength(40)), new(GridLength.Star), new(GridLength.Auto) },
            ColumnSpacing = 12,
            Padding = new Thickness(12, 10),
            BackgroundColor = Colors.Transparent
        };
        row.Add(new Border
        {
            WidthRequest = 36, HeightRequest = 36, StrokeThickness = 0, StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = 8 },
            BackgroundColor = (Color)AppResources["Secondary"], VerticalOptions = LayoutOptions.Center,
            Content = new Label { Text = feature.Icon, FontSize = 18, HorizontalOptions = LayoutOptions.Center, VerticalOptions = LayoutOptions.Center }
        });
        row.Add(new VerticalStackLayout
        {
            VerticalOptions = LayoutOptions.Center,
            Children =
            {
                new Label { Text = feature.Title, FontSize = 15, FontFamily = "OpenSansSemibold", TextColor = (Color)AppResources["Ink"] },
                new Label { Text = feature.About, FontSize = 12, TextColor = (Color)AppResources["Muted"] }
            }
        }, 1);
        row.Add(new Label { Text = "›", FontSize = 22, TextColor = (Color)AppResources["Muted"], VerticalOptions = LayoutOptions.Center }, 2);
        var tap = new TapGestureRecognizer();
        tap.Tapped += async (_, _) => await Navigation.PushAsync(feature.Open());
        row.GestureRecognizers.Add(tap);
        SemanticProperties.SetDescription(row, $"{feature.Title}: {feature.About}");
        return row;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        // The screen goes into the trail sent with errors and crashes.
        BeeAppieSdk.Instance.Screen("Home");
        // UseBeeAppie starts BeeAppie in the background; wait briefly for the user to be ready.
        for (var i = 0; i < 20 && !BeeAppieSdk.Instance.IsInitialized; i++)
            await Task.Delay(250);
        UpdateStatus();
        ShowConfig(BeeAppieSdk.Instance.Config);
        ShowSuspension(BeeAppieSdk.Instance.Suspension);
        if (CrashOnLaunch is { } kind)
        {
            CrashOnLaunch = null;
            Crash(kind);
            return;
        }
        // Built with -p:BeeAppieSelfTest=true (BeeAppieSamples.Shared/Samples.props): every feature without a page, once.
        if (SampleSettings.SelfTest && !_selfTested)
        {
            _selfTested = true;
            await SampleSelfTest.RunAsync(BeeAppieSdk.Instance, "maui", line =>
            {
                System.Diagnostics.Trace.WriteLine($"[BeeAppieSample] {line}");
                SampleLog.Add(line);
            });
            if (SampleSettings.Crash)
                Crash(SampleSettings.CrashKind);
        }
    }

    private bool _selfTested;

    /// <summary>The crash the launch asked for: on Android the intent's "crash" extra, elsewhere the "--crash" argument.</summary>
    public static string? CrashOnLaunch { get; set; }

    /// <summary>"ui" throws on the main thread, as a button's handler does; the other kinds are in SampleCrashes.</summary>
    private static void Crash(string kind)
    {
        if (kind == "ui")
            MainThread.BeginInvokeOnMainThread(() => throw new InvalidOperationException("Sample crash"));
        else
            SampleCrashes.Crash(BeeAppieSdk.Instance, kind);
    }

    private void ShowSuspension(UserSuspensionDto? suspension)
    {
        SuspendedBanner.IsVisible = suspension != null;
        SuspendedLabel.Text = SampleFeatures.Suspension(suspension);
    }

    private void UpdateStatus() => StatusLabel.Text = SampleFeatures.Status();

    private void ShowConfig(RemoteConfig config)
    {
        WelcomeLabel.Text = config.GetString("welcome_message", "Welcome!");
        // The app's status, set in the dashboard (App status).
        var message = SampleFeatures.AppStatus(config);
        StatusBanner.IsVisible = message != null;
        StatusBannerLabel.Text = message;
    }
}
