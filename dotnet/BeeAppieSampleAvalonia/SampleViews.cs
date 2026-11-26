using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using BeeAppieSamples;
using Path = Avalonia.Controls.Shapes.Path;

namespace BeeAppieSampleAvalonia;

/// <summary>Not part of BeeAppie: the sample's look, shared by the home page and the feature pages.</summary>
internal static class SampleViews
{
    public static readonly IBrush Honey = Brush.Parse("#F5B301");
    public static readonly IBrush Ink = Brush.Parse("#1F1B16");
    public static readonly IBrush Muted = Brush.Parse("#6E6758");
    public static readonly IBrush Cream = Brush.Parse("#FAF8F3");
    public static readonly IBrush Sand = Brush.Parse("#F3EFE6");
    public static readonly IBrush CardBorder = Brush.Parse("#ECE6D9");
    public static readonly IBrush Danger = Brush.Parse("#B42318");
    public static readonly IBrush DangerLight = Brush.Parse("#FDE2E1");

    public static Border Card(Control content, double padding = 16) => new()
    {
        Background = Brushes.White,
        BorderBrush = CardBorder,
        BorderThickness = new Thickness(1),
        CornerRadius = new CornerRadius(12),
        Padding = new Thickness(padding),
        Child = content
    };

    public static Border Banner(TextBlock text, string color) =>
        new() { Background = Brush.Parse(color), CornerRadius = new CornerRadius(8), Padding = new Thickness(12), IsVisible = false, Child = text };

    public static TextBlock Text(string? text, double size, IBrush color, bool bold = false) => new()
    {
        Text = text,
        FontSize = size,
        Foreground = color,
        FontWeight = bold ? FontWeight.SemiBold : FontWeight.Normal,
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
            HorizontalContentAlignment = HorizontalAlignment.Center,
            Padding = new Thickness(12, 10),
            CornerRadius = new CornerRadius(8),
            Background = background,
            Foreground = foreground
        };
        button.Click += (_, _) => onClick();
        return button;
    }

    /// <summary>BeeAppie's logo, as on the website.</summary>
    public static Control Logo() => new Viewbox
    {
        Width = 40,
        Height = 40,
        Child = new Canvas
        {
            Width = 28,
            Height = 28,
            Children =
            {
                new Path { Data = Geometry.Parse("M14 1.5 25 7.75v12.5L14 26.5 3 20.25V7.75z"), Fill = Honey },
                new Path
                {
                    Data = Geometry.Parse("M9 11.5h10M9 15h10M10.5 18.5h7"), Stroke = Ink, StrokeThickness = 2.2,
                    StrokeLineCap = PenLineCap.Round
                }
            }
        }
    };
}
