using BeeAppieSamples;

namespace BeeAppieSampleMaui;

/// <summary>
/// Shown at the first launch without an app key: the developer pastes their app's test key, kept on the device. BeeAppie
/// starts with the app (MauiProgram), so the sample connects at the next launch.
/// </summary>
public sealed class KeyPage : ContentPage
{
    public KeyPage()
    {
        Title = "BeeAppie";
        var key = new Entry { Placeholder = SampleKey.Placeholder, FontFamily = "OpenSansRegular", AutomationId = "KeyEntry" };
        var status = new Label { FontSize = 14 };
        var save = new Button { Text = "Save", BackgroundColor = Color.FromArgb("#F5B301"), TextColor = Color.FromArgb("#1F1B16") };
        save.Clicked += (_, _) =>
        {
            var problem = SampleKey.Save(key.Text);
            status.Text = problem ?? SampleKey.Restart;
            status.TextColor = problem == null ? Color.FromArgb("#1F1B16") : Color.FromArgb("#B42318");
            save.IsEnabled = problem != null;
        };
        Content = new ScrollView
        {
            Content = new VerticalStackLayout
            {
                Padding = 24, Spacing = 16,
                Children =
                {
                    new Label { Text = SampleKey.Title, FontSize = 22, FontFamily = "OpenSansSemibold" },
                    new Label { Text = SampleKey.Message, FontSize = 14, TextColor = Color.FromArgb("#6E6758") },
                    key, save, status
                }
            }
        };
    }
}
