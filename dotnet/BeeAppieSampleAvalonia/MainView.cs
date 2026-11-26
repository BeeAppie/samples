using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using BeeAppie.AvaloniaUI;
using BeeAppie.Contracts;
using BeeAppie.Core;
using BeeAppieSamples;
using static BeeAppieSampleAvalonia.SampleViews;

namespace BeeAppieSampleAvalonia;

/// <summary>
/// The home page: who the user is, then every feature by group (BeeAppieSamples.Shared/SampleCatalog.cs). A feature opens
/// its page (FeaturePageView); its SDK calls are in BeeAppieSamples.Shared/Features/, the ready-made screens open from here.
/// </summary>
public sealed class MainView : UserControl, ISampleUi
{
    private readonly TextBlock _status = Text(null, 13, Muted);
    private readonly TextBlock _welcome = Text(null, 16, Ink, bold: true);
    private readonly TextBlock _appStatus = new() { TextWrapping = TextWrapping.Wrap, Foreground = Brush.Parse("#5C3D00") };
    private readonly TextBlock _suspension = new() { TextWrapping = TextWrapping.Wrap, Foreground = Brush.Parse("#7A1A14") };
    private readonly ContentControl _page = new();
    private readonly Grid _root;
    private readonly DockPanel _home;
    private readonly ScrollViewer _homeScroll;
    private Action? _closeConfirm;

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
                change!.IsVisible = false;
            });
            change.HorizontalAlignment = HorizontalAlignment.Left;
            panel.Children.Add(change);
        }
        return panel;
    }

    public MainView()
    {
        var beeAppie = BeeAppieSdk.Instance;
        beeAppie.UserChanged += (_, _) => Dispatcher.UIThread.Post(ShowStatus);
        beeAppie.ConfigChanged += (_, config) => Dispatcher.UIThread.Post(() => ShowConfig(config));
        beeAppie.Suspended += (_, _) => Dispatcher.UIThread.Post(ShowStatus);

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
                    Margin = new Thickness(4, 8, 0, 4),
                    Children =
                    {
                        Logo(),
                        new StackPanel
                        {
                            VerticalAlignment = VerticalAlignment.Center,
                            Children = { Text("BeeAppie", 22, Ink, bold: true), Text("Avalonia sample", 13, Muted) }
                        }
                    }
                },
                Card(new StackPanel
                {
                    Spacing = 8,
                    Children = { _welcome, _status, Banner(_appStatus, "#FFF4D6"), Banner(_suspension, "#FDE2E1"), KeyInUse() }
                })
            }
        };
        foreach (var group in SampleCatalog.All(this).GroupBy(f => f.Group))
        {
            list.Children.Add(new TextBlock
            {
                Text = group.Key.ToUpperInvariant(), FontSize = 13, FontWeight = FontWeight.SemiBold, Foreground = Muted, Margin = new Thickness(4, 8, 0, 0)
            });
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
        DockPanel.SetDock(banner, Dock.Bottom);
        _homeScroll = new ScrollViewer { Content = list };
        _home = new DockPanel { Children = { banner, _homeScroll } };
        _root = new Grid { Children = { _home, _page } };
        Background = Cream;
        Content = _root;

        AttachedToVisualTree += async (_, _) =>
        {
            // Android's back button closes the page before it leaves the app; a BeeAppie screen over it (in the overlay layer)
            // handles back itself.
            if (TopLevel.GetTopLevel(this) is { } top)
                top.BackRequested += (_, e) =>
                {
                    if (!e.Handled && OverlayLayer.GetOverlayLayer(top) is not { Children.Count: > 0 })
                        e.Handled = Back();
                };
            // The screen goes into the trail sent with errors and crashes.
            BeeAppieSdk.Instance.Screen("Home");
            await BeeAppieSdk.Instance.EnsureStartedAsync();
            ShowStatus();
            ShowConfig(BeeAppieSdk.Instance.Config);
            if (SampleSettings.SelfTest)
            {
                await SampleSelfTest.RunAsync(BeeAppieSdk.Instance, Platform, line => Dispatcher.UIThread.Post(() => SampleLog.Add(line)));
                if (SampleSettings.Crash)
                    SampleSelfTest.Crash(BeeAppieSdk.Instance);
            }
        };
    }

    /// <summary>The status or the config changed: open pages that show them update.</summary>
    public event Action? Changed;

    /// <summary>The test player's name, as typed on the Account page.</summary>
    public string PlayerName { get; set; } = "alice";

    private Control Row(SampleFeature feature)
    {
        var row = new Grid
        {
            ColumnDefinitions = new ColumnDefinitions("40,*,Auto"),
            ColumnSpacing = 12,
            Margin = new Thickness(12, 10),
            Background = Brushes.Transparent,
            Cursor = new Cursor(StandardCursorType.Hand),
            Children =
            {
                new Border
                {
                    Width = 36, Height = 36, CornerRadius = new CornerRadius(8), Background = Sand,
                    Child = new TextBlock { Text = feature.Icon, FontSize = 18, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center }
                },
                new StackPanel
                {
                    [Grid.ColumnProperty] = 1,
                    VerticalAlignment = VerticalAlignment.Center,
                    Children = { Text(feature.Title, 15, Ink, bold: true), Text(feature.Line, 12, Muted) }
                },
                new TextBlock { [Grid.ColumnProperty] = 2, Text = "›", FontSize = 22, Foreground = Muted, VerticalAlignment = VerticalAlignment.Center }
            }
        };
        row.PointerReleased += (_, _) => Open(feature);
        return row;
    }

    private void Open(SampleFeature feature)
    {
        _page.Content = new FeaturePageView(feature, this, () => Back());
        _home.IsVisible = false;
    }

    private bool Back()
    {
        // An open question first, as a dialog would.
        if (_closeConfirm is { } close)
        {
            close();
            return true;
        }
        if (_page.Content == null)
            return false;
        _page.Content = null;
        _home.IsVisible = true;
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
        ((Control)text.Parent!).IsVisible = message != null;
    }

    // What the shared features need from the sample's UI: BeeAppie's ready-made screens, over this view.

    public string Platform => "avalonia";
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

    /// <summary>A card over the page with the question and two buttons (Avalonia has no message box of its own).</summary>
    public Task<bool> ConfirmAsync(string title, string message, string confirm)
    {
        var answer = new TaskCompletionSource<bool>();
        var overlay = new Grid { Background = new SolidColorBrush(Color.FromArgb(0x66, 0, 0, 0)) };
        void Close(bool yes)
        {
            _root.Children.Remove(overlay);
            _closeConfirm = null;
            answer.TrySetResult(yes);
        }
        _closeConfirm = () => Close(false);
        overlay.Children.Add(new Border
        {
            Margin = new Thickness(24),
            MaxWidth = 400,
            VerticalAlignment = VerticalAlignment.Center,
            Child = Card(new StackPanel
            {
                Spacing = 12,
                Children =
                {
                    Text(title, 17, Ink, bold: true),
                    Text(message, 14, Ink),
                    Button(confirm, SampleKind.Danger, () => Close(true)),
                    Button("Cancel", SampleKind.Plain, () => Close(false))
                }
            })
        });
        _root.Children.Add(overlay);
        return answer.Task;
    }
}
