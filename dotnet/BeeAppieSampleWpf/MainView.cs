using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using BeeAppie.Contracts;
using BeeAppie.Core;
using BeeAppie.WpfUI;
using BeeAppieSamples;
using static BeeAppieSampleWpf.SampleViews;

namespace BeeAppieSampleWpf;

/// <summary>
/// The home page: who the user is, then every feature by group (BeeAppieSamples.Shared/SampleCatalog.cs). A feature opens
/// its page (FeaturePageView); its SDK calls are in BeeAppieSamples.Shared/Features/, BeeAppie's ready-made screens
/// (BeeAppie.Wpf.UI) open from here, over the window.
/// </summary>
public sealed class MainView : UserControl, ISampleUi
{
    private readonly TextBlock _status = Text(null, 13, Muted);
    private readonly TextBlock _welcome = Text(null, 16, Ink, bold: true);
    private readonly TextBlock _appStatus = Text(null, 13, Parse("#5C3D00"));
    private readonly TextBlock _suspension = Text(null, 13, Parse("#7A1A14"));
    private readonly ContentControl _page = new();
    private readonly DockPanel _home;

    public MainView()
    {
        var beeAppie = BeeAppieSdk.Instance;
        // BeeAppie's events can arrive off the UI thread (e.g. a config fetched in the background).
        beeAppie.UserChanged += (_, _) => Dispatcher.BeginInvoke(ShowStatus);
        beeAppie.ConfigChanged += (_, config) => Dispatcher.BeginInvoke(() => ShowConfig(config));
        beeAppie.Suspended += (_, _) => Dispatcher.BeginInvoke(ShowStatus);

        var header = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Margin = new Thickness(4, 8, 0, 4),
            Children =
            {
                Logo(),
                new StackPanel
                {
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(12, 0, 0, 0),
                    Children = { Text("BeeAppie", 22, Ink, bold: true), Text("WPF sample", 13, Muted) }
                }
            }
        };
        var list = Stack(12, header, Card(Stack(8, _welcome, _status, Banner(_appStatus, "#FFF4D6"), Banner(_suspension, "#FDE2E1"), KeyInUse())));
        list.Margin = new Thickness(16, 16, 16, 24);
        foreach (var group in SampleCatalog.All(this).GroupBy(f => f.Group))
        {
            Add(list, new TextBlock
            {
                Text = group.Key.ToUpperInvariant(), FontSize = 13, FontWeight = FontWeights.SemiBold, Foreground = Muted, Margin = new Thickness(4, 8, 0, 0)
            }, 12);
            var rows = new StackPanel();
            foreach (var feature in group)
            {
                if (rows.Children.Count > 0)
                    rows.Children.Add(new Border { Height = 1, Background = CardBorder, Margin = new Thickness(60, 0, 0, 0) });
                rows.Children.Add(Row(feature));
            }
            Add(list, Card(rows, padding: 0), 12);
        }

        // A banner at the bottom, as where an ad banner would go.
        var banner = new PromoBannerView();
        DockPanel.SetDock(banner, Dock.Bottom);
        _home = new DockPanel { Children = { banner, new ScrollViewer { Content = list, VerticalScrollBarVisibility = ScrollBarVisibility.Auto } } };
        Content = new Grid { Children = { _home, _page } };
        Background = Cream;

        // Back: Escape, Alt+Left or the mouse's back button, as in a browser.
        PreviewKeyDown += (_, e) =>
        {
            if (e.Key == Key.Escape || (e.Key == Key.System && e.SystemKey == Key.Left))
                e.Handled = Back();
        };
        PreviewMouseUp += (_, e) =>
        {
            if (e.ChangedButton == MouseButton.XButton1)
                e.Handled = Back();
        };

        Loaded += async (_, _) =>
        {
            // The screen goes into the trail sent with errors and crashes.
            BeeAppieSdk.Instance.Screen("Home");
            await BeeAppieSdk.Instance.EnsureStartedAsync();
            ShowStatus();
            ShowConfig(BeeAppieSdk.Instance.Config);
            if (SampleSettings.SelfTest)
            {
                await SampleSelfTest.RunAsync(BeeAppieSdk.Instance, Platform, line => Dispatcher.BeginInvoke(() => SampleLog.Add(line)));
                if (SampleSettings.Crash)
                    SampleSelfTest.Crash(BeeAppieSdk.Instance);
            }
        };
    }

    /// <summary>The status or the config changed: open pages that show them update.</summary>
    public event Action? Changed;

    /// <summary>The test player's name, as typed on the Account page.</summary>
    public string PlayerName { get; set; } = "alice";

    /// <summary>Which app key the sample uses, in case you don't remember; a pasted one can be swapped.</summary>
    private static StackPanel KeyInUse()
    {
        var label = Text(SampleKey.InUse, 12, Muted);
        var panel = Stack(4, label);
        if (SampleKey.CanChange)
        {
            Button? change = null;
            change = Button(SampleKey.Change, SampleKind.Plain, () =>
            {
                SampleKey.Forget();
                label.Text = SampleKey.Forgotten;
                change!.Visibility = Visibility.Collapsed;
            });
            change.HorizontalAlignment = HorizontalAlignment.Left;
            Add(panel, change, 4);
        }
        return panel;
    }

    private UIElement Row(SampleFeature feature)
    {
        var row = new Grid
        {
            Margin = new Thickness(12, 10, 12, 10),
            Background = Brushes.Transparent,
            Cursor = Cursors.Hand,
            ColumnDefinitions =
            {
                new ColumnDefinition { Width = new GridLength(48) },
                new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) },
                new ColumnDefinition { Width = GridLength.Auto }
            }
        };
        row.Children.Add(new Border
        {
            Width = 36, Height = 36, CornerRadius = new CornerRadius(8), Background = Sand, HorizontalAlignment = HorizontalAlignment.Left,
            Child = new TextBlock
            {
                Text = feature.Icon, FontSize = 18, FontFamily = new FontFamily("Segoe UI Emoji"),
                HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center
            }
        });
        var titles = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Children = { Text(feature.Title, 15, Ink, bold: true), Text(feature.Line, 12, Muted) } };
        Grid.SetColumn(titles, 1);
        row.Children.Add(titles);
        var chevron = new TextBlock { Text = "›", FontSize = 22, Foreground = Muted, VerticalAlignment = VerticalAlignment.Center };
        Grid.SetColumn(chevron, 2);
        row.Children.Add(chevron);
        row.MouseLeftButtonUp += (_, _) => Open(feature);
        return row;
    }

    private void Open(SampleFeature feature)
    {
        _page.Content = new FeaturePageView(feature, this, () => Back());
        _home.Visibility = Visibility.Collapsed;
    }

    private bool Back()
    {
        if (_page.Content == null)
            return false;
        _page.Content = null;
        _home.Visibility = Visibility.Visible;
        BeeAppieSdk.Instance.Screen("Home");
        return true;
    }

    public void ShowStatus()
    {
        _status.Text = SampleFeatures.Status();
        Show(_suspension, SampleFeatures.Suspension(BeeAppieSdk.Instance.Suspension));
        Changed?.Invoke();
    }

    private void ShowConfig(RemoteConfig config)
    {
        // Remote config: values the dashboard changes without a new release.
        _welcome.Text = config.GetString("welcome_message", "Welcome!");
        Show(_appStatus, SampleFeatures.AppStatus(config));
        Changed?.Invoke();
    }

    private static void Show(TextBlock text, string? message)
    {
        text.Text = message;
        ((UIElement)text.Parent).Visibility = message != null ? Visibility.Visible : Visibility.Collapsed;
    }

    // What the shared features need from the sample's UI: BeeAppie's ready-made screens (BeeAppie.Wpf.UI), over this window.
    // Desktop apps have no push.

    public string Platform => "wpf";
    string ISampleUi.Player => string.IsNullOrWhiteSpace(PlayerName) ? "alice" : PlayerName.Trim();
    bool ISampleUi.HasScreens => true;
    bool ISampleUi.HasPush => false;

    public Task OpenAsync(SampleScreen screen) => BeeAppieUI.OpenAsync(screen switch
    {
        SampleScreen.Profile => BeeAppieDestination.Profile,
        SampleScreen.Rankings => BeeAppieDestination.Rankings,
        SampleScreen.HighScore => BeeAppieDestination.Leaderboard("high-score"),
        SampleScreen.Achievements => BeeAppieDestination.Achievements,
        SampleScreen.Support => BeeAppieDestination.Support,
        SampleScreen.Feedback => BeeAppieDestination.Feedback,
        SampleScreen.Polls => BeeAppieDestination.Polls,
        SampleScreen.Announcements => BeeAppieDestination.Communications,
        _ => throw new ArgumentOutOfRangeException(nameof(screen))
    }, this);

    public Task OpenConversationAsync(string conversationId) => BeeAppieUI.OpenAsync(BeeAppieDestination.Conversation(conversationId), this);
    public Task<bool> AskConsentAsync() => BeeAppieUI.ShowConsentIfNeededAsync(this);
    public Task<SurveyResult> ShowSurveyCardAsync(string surveyKey) => BeeAppieUI.ShowSurveyAsync(surveyKey, SurveyPosition.Bottom, this);
    public Task<bool> ShowFullscreenPromoAsync() => BeeAppieUI.ShowFullscreenPromoAsync(this);
    Task<bool> ISampleUi.RequestPushPermissionAsync() => Task.FromResult(false);

    /// <summary>WPF's own message box, over the sample's window.</summary>
    Task<bool> ISampleUi.ConfirmAsync(string title, string message, string confirm)
    {
        // A message box can't rename its buttons: the question names what Yes does.
        var answer = MessageBox.Show(Window.GetWindow(this)!, $"{message}\n\nYes: {confirm}", title, MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No);
        return Task.FromResult(answer == MessageBoxResult.Yes);
    }
}
