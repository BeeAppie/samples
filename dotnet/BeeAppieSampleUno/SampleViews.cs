using BeeAppieSamples;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using Windows.Foundation;
using Windows.UI;

namespace BeeAppieSampleUno;

/// <summary>Not part of BeeAppie: the sample's look, shared by the home page and the feature pages.</summary>
internal static class SampleViews
{
    public static readonly Brush Honey = Solid(0xF5B301);
    public static readonly Brush Ink = Solid(0x1F1B16);
    public static readonly Brush Muted = Solid(0x6E6758);
    public static readonly Brush Cream = Solid(0xFAF8F3);
    public static readonly Brush Sand = Solid(0xF3EFE6);
    public static readonly Brush CardBorder = Solid(0xECE6D9);
    public static readonly Brush Danger = Solid(0xB42318);
    public static readonly Brush DangerLight = Solid(0xFDE2E1);

    public static Border Card(UIElement content, double padding = 16) => new()
    {
        Background = Solid(0xFFFFFF),
        BorderBrush = CardBorder,
        BorderThickness = new Thickness(1),
        CornerRadius = new CornerRadius(12),
        Padding = new Thickness(padding),
        Child = content
    };

    public static Border Banner(TextBlock text, uint color) => new()
    {
        Background = Solid(color), CornerRadius = new CornerRadius(8), Padding = new Thickness(12), Visibility = Visibility.Collapsed, Child = text
    };

    public static TextBlock Text(string? text, double size, Brush color, bool bold = false) => new()
    {
        Text = text ?? "",
        FontSize = size,
        Foreground = color,
        FontWeight = bold ? FontWeights.SemiBold : FontWeights.Normal,
        TextWrapping = TextWrapping.Wrap
    };

    public static Button Button(string text, SampleKind kind, Action onClick)
    {
        var (background, foreground) = kind switch
        {
            SampleKind.Primary => (Honey, Ink),
            SampleKind.Danger => (DangerLight, Danger),
            _ => (Sand, Ink)
        };
        var button = new Button
        {
            Content = new TextBlock { Text = text, TextWrapping = TextWrapping.Wrap, TextAlignment = TextAlignment.Center },
            HorizontalAlignment = HorizontalAlignment.Stretch,
            Padding = new Thickness(12, 10, 12, 10),
            CornerRadius = new CornerRadius(8),
            Background = background,
            Foreground = foreground
        };
        button.Click += (_, _) => onClick();
        return button;
    }

    /// <summary>BeeAppie's logo, as on the website.</summary>
    public static UIElement Logo()
    {
        var logo = new Canvas { Width = 28, Height = 28 };
        logo.Children.Add(new Polygon
        {
            Fill = Honey,
            Points = { new Point(14, 1.5), new Point(25, 7.75), new Point(25, 20.25), new Point(14, 26.5), new Point(3, 20.25), new Point(3, 7.75) }
        });
        foreach (var (x1, x2, y) in new[] { (9.0, 19.0, 11.5), (9.0, 19.0, 15.0), (10.5, 17.5, 18.5) })
            logo.Children.Add(new Line
            {
                X1 = x1, X2 = x2, Y1 = y, Y2 = y, Stroke = Ink, StrokeThickness = 2.2,
                StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round
            });
        return new Viewbox { Width = 40, Height = 40, Child = logo };
    }

    public static SolidColorBrush Solid(uint rgb) => new(Color.FromArgb(0xFF, (byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb));
}
