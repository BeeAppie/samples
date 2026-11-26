using BeeAppieSamples;
using Microsoft.UI;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml.Media;

namespace BeeAppieSampleUno;

/// <summary>Shown at the first launch without an app key: the developer pastes their app's test key, kept on the device.</summary>
public sealed class KeyPage : Page
{
    public KeyPage(Action connected)
    {
        var key = new TextBox { PlaceholderText = SampleKey.Placeholder };
        var status = new TextBlock { TextWrapping = TextWrapping.Wrap, Foreground = new SolidColorBrush(ColorHelper.FromArgb(255, 0xB4, 0x23, 0x18)) };
        var save = new Button { Content = "Connect" };
        save.Click += (_, _) =>
        {
            if (SampleKey.Save(key.Text) is { } problem)
                status.Text = problem;
            else
                connected();
        };
        Content = new ScrollViewer
        {
            Content = new StackPanel
            {
                Padding = new Thickness(24), Spacing = 16,
                Children =
                {
                    new TextBlock { Text = SampleKey.Title, FontSize = 22, FontWeight = FontWeights.SemiBold, TextWrapping = TextWrapping.Wrap },
                    new TextBlock { Text = SampleKey.Message, TextWrapping = TextWrapping.Wrap, Foreground = new SolidColorBrush(ColorHelper.FromArgb(255, 0x6E, 0x67, 0x58)) },
                    key, save, status
                }
            }
        };
    }
}
