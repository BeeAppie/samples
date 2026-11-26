using BeeAppieSamples;

namespace BeeAppieSampleMaui;

/// <summary>Not part of BeeAppie: every result of the session, newest first, whichever page it came from.</summary>
public class ActivityPage : ContentPage
{
    private readonly Label _lines = new() { FontSize = 12, TextColor = (Color)Application.Current!.Resources["Ink"] };

    public ActivityPage()
    {
        Title = "Activity";
        _lines.Text = SampleLog.All.Count == 0 ? "Nothing yet: what the feature pages do shows up here." : string.Join("\n", SampleLog.All);
        Content = new ScrollView
        {
            Content = new Border { Style = (Style)Application.Current.Resources["Card"], Margin = new Thickness(16, 8, 16, 24), Content = _lines }
        };
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        SampleLog.Added += OnAdded;
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        SampleLog.Added -= OnAdded;
    }

    private void OnAdded(string line) => MainThread.BeginInvokeOnMainThread(() => _lines.Text = string.Join("\n", SampleLog.All));
}
