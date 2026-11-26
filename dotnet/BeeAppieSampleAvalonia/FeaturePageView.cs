using Avalonia;
using Avalonia.Controls;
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
        _resultsCard = Card(new StackPanel { Spacing = 6, Children = { Text("Results", 15, Ink, bold: true), _results } });
        _resultsCard.IsVisible = false;

        var card = new StackPanel { Spacing = 8 };
        foreach (var item in feature.Items)
            card.Children.Add(Item(item, host));

        var backButton = new Button
        {
            Content = Text("←", 22, Ink), Background = Brushes.Transparent, Padding = new Thickness(12, 4), Cursor = new Cursor(StandardCursorType.Hand)
        };
        backButton.Click += (_, _) => back();
        var bar = new DockPanel { Margin = new Thickness(4, 8, 16, 0), Children = { backButton, Text(feature.Title, 19, Ink, bold: true) } };
        DockPanel.SetDock(backButton, Dock.Left);
        ((TextBlock)bar.Children[1]).VerticalAlignment = VerticalAlignment.Center;

        var page = new StackPanel
        {
            Spacing = 16,
            Margin = new Thickness(16, 8, 16, 24),
            Children = { Text(feature.About, 13, Muted), Card(card), _resultsCard }
        };
        if (feature.File != null)
            page.Children.Add(new TextBlock
            {
                Text = $"Code: BeeAppieSamples.Shared/{feature.File}", FontSize = 12, Foreground = Muted, Margin = new Thickness(4, 0),
                TextWrapping = TextWrapping.Wrap
            });

        var layout = new DockPanel { Children = { bar, new ScrollViewer { Content = page } } };
        DockPanel.SetDock(bar, Dock.Top);
        Content = layout;
        Background = Cream;

        // The screen goes into the trail sent with errors and crashes.
        AttachedToVisualTree += (_, _) => BeeAppieSdk.Instance.Screen(feature.Title);
        DetachedFromVisualTree += (_, _) => _detach.ForEach(detach => detach());
    }

    private void Log(string message)
    {
        var line = SampleLog.Add(message);
        if (line.Length == 0)
            return;
        _results.Text = string.IsNullOrEmpty(_results.Text) ? line : $"{line}\n{_results.Text}";
        _resultsCard.IsVisible = true;
    }

    private Control Item(SampleItem item, MainView host) => item switch
    {
        SampleAction action => Button(action.Title, action.Kind, async () =>
        {
            Log(await SampleCatalog.RunAsync(action));
            host.ShowStatus();
        }),
        SampleLiveAction live => Button(live.Title, live.Kind, async () =>
        {
            await live.Run(line => Dispatcher.UIThread.Post(() => Log(line)));
            host.ShowStatus();
        }),
        // Not through RunAsync: its catch would report the crash as a failed button.
        SampleUnguarded unguarded => Button(unguarded.Title, SampleKind.Danger, unguarded.Run),
        SampleScreenButton screen => Button(screen.Title, screen.Kind, async () => await host.OpenAsync(screen.Screen)),
        SampleViewItem view => View(view.View, host),
        _ => throw new ArgumentOutOfRangeException(nameof(item))
    };

    private Control View(SampleView view, MainView host)
    {
        switch (view)
        {
            case SampleView.Status:
                var status = Text(SampleFeatures.Status(), 13, Ink);
                Follow(host, () => status.Text = SampleFeatures.Status());
                return status;
            case SampleView.PlayerName:
                var player = new TextBox { PlaceholderText = "Player name, e.g. alice", Text = host.PlayerName };
                player.TextChanged += (_, _) => host.PlayerName = player.Text ?? "";
                return player;
            case SampleView.Config:
                var config = Text(SampleFeatures.ConfigSummary(BeeAppieSdk.Instance.Config), 13, Ink);
                Follow(host, () => config.Text = SampleFeatures.ConfigSummary(BeeAppieSdk.Instance.Config));
                return config;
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
            case SampleView.Activity:
                var lines = new TextBlock { FontSize = 12, Foreground = Ink, TextWrapping = TextWrapping.Wrap, FontFamily = "monospace" };
                void Show() => lines.Text = SampleLog.All.Count == 0 ? "Nothing yet: what the feature pages do shows up here." : string.Join("\n", SampleLog.All);
                Show();
                Action<string> added = _ => Dispatcher.UIThread.Post(Show);
                SampleLog.Added += added;
                _detach.Add(() => SampleLog.Added -= added);
                return lines;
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
