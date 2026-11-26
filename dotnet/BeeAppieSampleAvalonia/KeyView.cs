using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using BeeAppieSamples;

namespace BeeAppieSampleAvalonia;

/// <summary>Shown at the first launch without an app key: the developer pastes their app's test key, kept on the device.</summary>
public sealed class KeyView : UserControl
{
    public KeyView(Action connected)
    {
        var key = new TextBox { Watermark = SampleKey.Placeholder };
        var status = new TextBlock { TextWrapping = TextWrapping.Wrap, Foreground = new SolidColorBrush(Color.Parse("#B42318")) };
        var save = new Button { Content = "Connect", HorizontalAlignment = HorizontalAlignment.Left };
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
                Margin = new Thickness(24), Spacing = 16,
                Children =
                {
                    new TextBlock { Text = SampleKey.Title, FontSize = 22, FontWeight = FontWeight.SemiBold, TextWrapping = TextWrapping.Wrap },
                    new TextBlock { Text = SampleKey.Message, TextWrapping = TextWrapping.Wrap, Foreground = new SolidColorBrush(Color.Parse("#6E6758")) },
                    key, save, status
                }
            }
        };
    }
}
