using BeeAppie.Contracts;
using BeeAppie.Core;
using BeeAppie.UnoUI;
using BeeAppieSamples;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using static BeeAppieSampleUno.SampleViews;

namespace BeeAppieSampleUno;

/// <summary>
/// The home page: who the user is, then every feature by group (BeeAppieSamples.Shared/SampleCatalog.cs). A feature opens
/// its page (FeaturePageView); its SDK calls are in BeeAppieSamples.Shared/Features/, the ready-made screens open from here.
/// </summary>
public sealed class MainPage : Page, ISampleUi
{
    private readonly TextBlock _status = Text(null, 13, Muted);
    private readonly TextBlock _welcome = Text(null, 16, Ink, bold: true);
    private readonly TextBlock _appStatus = new() { TextWrapping = TextWrapping.Wrap, Foreground = Solid(0x5C3D00) };
    private readonly TextBlock _suspension = new() { TextWrapping = TextWrapping.Wrap, Foreground = Solid(0x7A1A14) };
    private readonly ContentControl _page = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch };
    private readonly Grid _home;

    /// <summary>Which app key the sample uses, in case you don't remember; a pasted one can be swapped.</summary>
    private static StackPanel KeyInUse()
    {
        var label = Text(SampleKey.InUse, 12, Muted);
        var panel = new StackPanel { Spacing = 4, Children = { label } };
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
            panel.Children.Add(change);
        }
        return panel;
    }

    public MainPage()
    {
        var beeAppie = BeeAppieSdk.Instance;
        beeAppie.UserChanged += (_, _) => DispatcherQueue.TryEnqueue(ShowStatus);
        beeAppie.ConfigChanged += (_, config) => DispatcherQueue.TryEnqueue(() => ShowConfig(config));
        beeAppie.Suspended += (_, _) => DispatcherQueue.TryEnqueue(ShowStatus);

        var list = new StackPanel
        {
            Spacing = 12,
            Margin = new Thickness(16, 16, 16, 24),
            Children =
            {
                new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    Spacing = 12,
                    Margin = new Thickness(4, 0, 0, 4),
                    Children =
                    {
                        Logo(),
                        new StackPanel
                        {
                            VerticalAlignment = VerticalAlignment.Center,
                            Children = { Text("BeeAppie", 22, Ink, bold: true), Text("Uno Platform sample", 13, Muted) }
                        }
                    }
                },
                Card(new StackPanel { Spacing = 8, Children = { _welcome, _status, Banner(_appStatus, 0xFFF4D6), Banner(_suspension, 0xFDE2E1), KeyInUse() } })
            }
        };
        foreach (var group in SampleCatalog.All(this).GroupBy(f => f.Group))
        {
            var heading = Text(group.Key.ToUpperInvariant(), 13, Muted, bold: true);
            heading.Margin = new Thickness(4, 8, 0, 0);
            list.Children.Add(heading);
            var rows = new StackPanel();
            foreach (var feature in group)
            {
                if (rows.Children.Count > 0)
                    rows.Children.Add(new Border { Height = 1, Background = CardBorder, Margin = new Thickness(60, 0, 0, 0) });
                rows.Children.Add(Row(feature));
            }
            list.Children.Add(Card(rows, padding: 0));
        }

        // A banner at the bottom, as where an ad banner would go.
        var banner = new PromoBannerView();
        Grid.SetRow(banner, 1);
        _home = new Grid
        {
            RowDefinitions = { new RowDefinition(), new RowDefinition { Height = GridLength.Auto } },
            Children = { new ScrollViewer { Content = list }, banner }
        };
        var root = new Grid
        {
            // BeeAppie's look for the sample's own controls; BeeAppie's screens follow it.
            RequestedTheme = ElementTheme.Light,
            Background = Cream,
            Children = { _home, _page }
        };
        Content = root;

        // Android and iOS draw the app edge to edge: keep the page clear of the status bar and the navigation bar or home
        // indicator, so scrolled content doesn't run under them. The part they leave free is all of the window on the desktop.
        void FitSystemBars()
        {
            if (XamlRoot is not { } xamlRoot)
                return;
            var visible = Windows.UI.ViewManagement.ApplicationView.GetForCurrentView().VisibleBounds;
            root.Padding = visible.Width > 0 && visible.Height > 0
                ? new Thickness(Math.Max(visible.Left, 0), Math.Max(visible.Top, 0),
                    Math.Max(xamlRoot.Size.Width - visible.Right, 0), Math.Max(xamlRoot.Size.Height - visible.Bottom, 0))
                : new Thickness(0);
        }
        Loaded += (_, _) =>
        {
            FitSystemBars();
            XamlRoot!.Changed += (_, _) => FitSystemBars();
        };

        // Android's back button closes the page before it leaves the app; a BeeAppie screen or a dialog over it (a popup)
        // handles back itself.
        Windows.UI.Core.SystemNavigationManager.GetForCurrentView().BackRequested += (_, e) =>
        {
            if (!e.Handled && (XamlRoot == null || VisualTreeHelper.GetOpenPopupsForXamlRoot(XamlRoot).Count == 0))
                e.Handled = Back();
        };

        // The page takes the first focus, not a name box: no keyboard at launch.
        IsTabStop = true;
        Loaded += async (_, _) =>
        {
            Focus(FocusState.Programmatic);
            // The screen goes into the trail sent with errors and crashes.
            BeeAppieSdk.Instance.Screen("Home");
            await BeeAppieSdk.Instance.EnsureStartedAsync();
            ShowStatus();
            ShowConfig(BeeAppieSdk.Instance.Config);
            if (SampleSettings.SelfTest)
            {
                await SampleSelfTest.RunAsync(BeeAppieSdk.Instance, Platform, line => SampleLog.Add(line));
                if (SampleSettings.Crash)
                    SampleSelfTest.Crash(BeeAppieSdk.Instance);
            }
        };
    }

    /// <summary>The status or the config changed: open pages that show them update.</summary>
    public event Action? Changed;

    /// <summary>The test player's name, as typed on the Account page.</summary>
    public string PlayerName { get; set; } = "alice";

    private UIElement Row(SampleFeature feature)
    {
        var icon = new Border
        {
            Width = 36, Height = 36, CornerRadius = new CornerRadius(8), Background = Sand,
            Child = new TextBlock { Text = feature.Icon, FontSize = 18, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center }
        };
        var texts = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Children = { Text(feature.Title, 15, Ink, bold: true), Text(feature.Line, 12, Muted) } };
        Grid.SetColumn(texts, 1);
        var chevron = new TextBlock { Text = "›", FontSize = 22, Foreground = Muted, VerticalAlignment = VerticalAlignment.Center };
        Grid.SetColumn(chevron, 2);
        var row = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition { Width = new GridLength(40) }, new ColumnDefinition(), new ColumnDefinition { Width = GridLength.Auto }
            },
            ColumnSpacing = 12,
            Padding = new Thickness(12, 10, 12, 10),
            Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent),
            Children = { icon, texts, chevron }
        };
        row.Tapped += (_, _) => Open(feature);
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
        text.Text = message ?? "";
        ((UIElement)text.Parent).Visibility = message != null ? Visibility.Visible : Visibility.Collapsed;
    }

    // What the shared features need from the sample's UI: BeeAppie's ready-made screens, over this page.

    public string Platform => "uno";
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
    public Task<SurveyResult> ShowSurveyCardAsync(string surveyKey) => BeeAppieUI.ShowSurveyAsync(this, surveyKey, SurveyPosition.Bottom);
    public Task<bool> ShowFullscreenPromoAsync() => BeeAppieUI.ShowFullscreenPromoAsync(this);
    Task<bool> ISampleUi.RequestPushPermissionAsync() => Task.FromResult(false);

    public async Task<bool> ConfirmAsync(string title, string message, string confirm)
    {
        var dialog = new ContentDialog
        {
            Title = title, Content = message, PrimaryButtonText = confirm, CloseButtonText = "Cancel", XamlRoot = XamlRoot, RequestedTheme = ElementTheme.Light
        };
        return await dialog.ShowAsync() == ContentDialogResult.Primary;
    }
}
