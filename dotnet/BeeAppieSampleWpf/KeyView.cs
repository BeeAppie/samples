using System.Windows;
using System.Windows.Controls;
using BeeAppieSamples;
using static BeeAppieSampleWpf.SampleViews;

namespace BeeAppieSampleWpf;

/// <summary>Shown at the first launch without an app key: the developer pastes their app's test key, kept on this PC.</summary>
public sealed class KeyView : UserControl
{
    public KeyView(Action connected)
    {
        // WPF's TextBox has no placeholder: the hint sits above it.
        var key = new TextBox { FontSize = 14, Padding = new Thickness(6) };
        var status = Text(null, 13, Danger);
        var save = Button("Connect", SampleKind.Primary, () =>
        {
            if (SampleKey.Save(key.Text) is { } problem)
                status.Text = problem;
            else
                connected();
        });
        save.HorizontalAlignment = HorizontalAlignment.Left;
        Content = new ScrollViewer
        {
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            Content = Stack(16,
                Text(SampleKey.Title, 22, Ink, bold: true),
                Text(SampleKey.Message, 14, Muted),
                Stack(4, Text($"Test key, e.g. {SampleKey.Placeholder}", 12, Muted), key),
                save,
                status)
        };
        ((FrameworkElement)((ScrollViewer)Content).Content).Margin = new Thickness(24);
        Loaded += (_, _) => key.Focus();
    }
}
