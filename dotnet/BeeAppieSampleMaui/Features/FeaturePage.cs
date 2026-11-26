using BeeAppie.Core;
using BeeAppieSamples;

namespace BeeAppieSampleMaui;

/// <summary>
/// Not part of BeeAppie: the sample's frame around each feature. A line about the feature, a card with its buttons (the page's
/// XAML content), the results of what was tapped right under them, and which file holds the code.
/// </summary>
[ContentProperty(nameof(Body))]
public class FeaturePage : ContentPage
{
    private readonly Label _about = new() { Style = (Style)Application.Current!.Resources["About"] };
    private readonly Border _card = new() { Style = (Style)Application.Current!.Resources["Card"] };
    private readonly Label _results = new() { FontSize = 12, TextColor = (Color)Application.Current!.Resources["Ink"] };
    private readonly Border _resultsCard;

    public FeaturePage()
    {
        _resultsCard = new Border
        {
            Style = (Style)Application.Current!.Resources["Card"],
            IsVisible = false,
            Content = new VerticalStackLayout
            {
                Spacing = 6,
                Children = { new Label { Text = "Results", Style = (Style)Application.Current.Resources["SectionTitle"], FontSize = 15 }, _results }
            }
        };
        var code = new Label
        {
            // The page's code-behind holds every call this page makes, e.g. Features/AccountPage.xaml.cs.
            Text = $"Code: BeeAppieSampleMaui/Features/{GetType().Name}.xaml.cs",
            FontSize = 12,
            TextColor = (Color)Application.Current.Resources["Muted"],
            Margin = new Thickness(4, 0)
        };
        Content = new ScrollView
        {
            Content = new VerticalStackLayout { Padding = new Thickness(16, 8, 16, 24), Spacing = 16, Children = { _about, _card, _resultsCard, code } }
        };
    }

    /// <summary>What the feature does, above its card.</summary>
    public string? About
    {
        get => _about.Text;
        set => _about.Text = value;
    }

    /// <summary>The feature's buttons and views.</summary>
    public View? Body
    {
        get => _card.Content;
        set => _card.Content = value;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        // The screen goes into the trail sent with errors and crashes.
        BeeAppieSdk.Instance.Screen(Title);
    }

    /// <summary>A result under the buttons (newest first) and in the Activity page.</summary>
    protected void Log(string message)
    {
        var line = SampleLog.Add(message);
        _results.Text = string.IsNullOrEmpty(_results.Text) ? line : $"{line}\n{_results.Text}";
        _resultsCard.IsVisible = true;
    }

    /// <summary>Runs a tapped feature: waits for BeeAppie to start, then logs <paramref name="done"/> or the error.</summary>
    protected async Task Run(string? done, Func<Task> action)
    {
        // Started, not "has a user": there is none until one is needed, and the features that need one create it.
        if (!await BeeAppieSdk.Instance.EnsureStartedAsync())
        {
            Log(SampleLocal.NotConnected);
            return;
        }
        try
        {
            await action();
            if (done != null) Log(done);
        }
        catch (Exception ex)
        {
            Log($"Error: {ex.Message}");
        }
    }
}
