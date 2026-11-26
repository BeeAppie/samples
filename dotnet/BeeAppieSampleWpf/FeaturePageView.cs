using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using BeeAppie.Contracts;
using BeeAppie.Core;
using BeeAppie.WpfUI;
using BeeAppieSamples;
using static BeeAppieSampleWpf.SampleViews;

namespace BeeAppieSampleWpf;

/// <summary>
/// A feature's page: a back row with its title, what it does, a card with its buttons, their results, and its code's file.
/// What each button does is in BeeAppieSamples.Shared/Features/ (the file the page names).
/// </summary>
public sealed class FeaturePageView : UserControl
{
    private readonly TextBlock _results = Text(null, 12, Ink);
    private readonly Border _resultsCard;
    private readonly List<Action> _detach = [];

    public FeaturePageView(SampleFeature feature, MainView host, Action back)
    {
        _resultsCard = Card(Stack(6, Text("Results", 15, Ink, bold: true), _results));
        _resultsCard.Visibility = Visibility.Collapsed;

        var card = new StackPanel();
        foreach (var item in feature.Items)
            Add(card, Item(item, host), 8);

        var backButton = new Button
        {
            Content = Text("←", 22, Ink), Background = Brushes.Transparent, BorderThickness = new Thickness(0),
            Padding = new Thickness(12, 4, 12, 4), Cursor = System.Windows.Input.Cursors.Hand, ToolTip = "Back (Esc)"
        };
        backButton.Click += (_, _) => back();
        var title = Text(feature.Title, 19, Ink, bold: true);
        title.VerticalAlignment = VerticalAlignment.Center;
        var bar = new DockPanel { Margin = new Thickness(4, 8, 16, 0), Children = { backButton, title } };
        DockPanel.SetDock(backButton, Dock.Left);

        var page = Stack(16, Text(feature.About, 13, Muted), Card(card), _resultsCard);
        page.Margin = new Thickness(16, 8, 16, 24);
        if (feature.File != null)
            Add(page, new TextBlock
            {
                Text = $"Code: BeeAppieSamples.Shared/{feature.File}", FontSize = 12, Foreground = Muted, Margin = new Thickness(4, 0, 4, 0),
                TextWrapping = TextWrapping.Wrap
            }, 16);

        var layout = new DockPanel { Children = { bar, new ScrollViewer { Content = page, VerticalScrollBarVisibility = ScrollBarVisibility.Auto } } };
        DockPanel.SetDock(bar, Dock.Top);
        Content = layout;
        Background = Cream;

        // The screen goes into the trail sent with errors and crashes.
        Loaded += (_, _) => BeeAppieSdk.Instance.Screen(feature.Title);
        Unloaded += (_, _) => _detach.ForEach(detach => detach());
    }

    private void Log(string message)
    {
        var line = SampleLog.Add(message);
        if (line.Length == 0)
            return;
        _results.Text = string.IsNullOrEmpty(_results.Text) ? line : $"{line}\n{_results.Text}";
        _resultsCard.Visibility = Visibility.Visible;
    }

    private UIElement Item(SampleItem item, MainView host) => item switch
    {
        SampleAction action => Button(action.Title, action.Kind, async () =>
        {
            Log(await SampleCatalog.RunAsync(action));
            host.ShowStatus();
        }),
        SampleLiveAction live => Button(live.Title, live.Kind, async () =>
        {
            await live.Run(line => Dispatcher.BeginInvoke(() => Log(line)));
            host.ShowStatus();
        }),
        // Not through RunAsync: its catch would report the crash as a failed button.
        SampleUnguarded unguarded => Button(unguarded.Title, SampleKind.Danger, unguarded.Run),
        SampleScreenButton screen => Button(screen.Title, screen.Kind, async () => await host.OpenAsync(screen.Screen)),
        SampleViewItem view => View(view.View, host),
        _ => throw new ArgumentOutOfRangeException(nameof(item))
    };

    private UIElement View(SampleView view, MainView host)
    {
        switch (view)
        {
            case SampleView.Status:
                var status = Text(SampleFeatures.Status(), 13, Ink);
                Follow(host, () => status.Text = SampleFeatures.Status());
                return status;
            case SampleView.PlayerName:
                var player = new TextBox { Text = host.PlayerName, FontSize = 14, Padding = new Thickness(6), ToolTip = "Player name, e.g. alice" };
                player.TextChanged += (_, _) => host.PlayerName = player.Text ?? "";
                return Stack(4, Text("Player name, e.g. alice", 12, Muted), player);
            case SampleView.Config:
                var config = Text(SampleFeatures.ConfigSummary(BeeAppieSdk.Instance.Config), 13, Ink);
                Follow(host, () => config.Text = SampleFeatures.ConfigSummary(BeeAppieSdk.Instance.Config));
                return config;
            case SampleView.Activity:
                var lines = new TextBlock { FontSize = 12, Foreground = Ink, TextWrapping = TextWrapping.Wrap, FontFamily = new FontFamily("Consolas") };
                void Show() => lines.Text = SampleLog.All.Count == 0 ? "Nothing yet: what the feature pages do shows up here." : string.Join("\n", SampleLog.All);
                Show();
                Action<string> added = _ => Dispatcher.BeginInvoke(Show);
                SampleLog.Added += added;
                _detach.Add(() => SampleLog.Added -= added);
                return lines;
            case SampleView.InlineSurvey:
                // The UI package's survey view: it takes no space when there is nothing to ask.
                var survey = new SurveyView { SurveyKey = SampleFeatures.InlineSurveyKey };
                survey.NoSurvey += (_, _) => Log(SampleFeatures.SurveyResultText(SurveyResult.NotShown) + " (inline)");
                survey.Finished += (_, result) => Log(SampleFeatures.SurveyResultText(result) + " (inline)");
                return survey;
            case SampleView.PromoCard:
                // Promos of the company's other apps: they take no space when there is nothing to show.
                var card = new PromoCardView { HorizontalAlignment = HorizontalAlignment.Center };
                card.NoPromo += (_, _) => Log("No promo to show (no other app with an approved promo for this platform?)");
                return card;
            default:
                throw new ArgumentOutOfRangeException(nameof(view));
        }
    }

    /// <summary>Runs <paramref name="update"/> whenever the status or the config changes, while the page is open.</summary>
    private void Follow(MainView host, Action update)
    {
        host.Changed += update;
        _detach.Add(() => host.Changed -= update);
    }
}
