using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;
using BeeAppieSamples;
using Path = System.Windows.Shapes.Path;

namespace BeeAppieSampleWpf;

/// <summary>Not part of BeeAppie: the sample's look, shared by the home page and the feature pages (as in the Avalonia sample).</summary>
internal static class SampleViews
{
    public static readonly Brush Honey = Parse("#F5B301");
    public static readonly Brush Ink = Parse("#1F1B16");
    public static readonly Brush Muted = Parse("#6E6758");
    public static readonly Brush Cream = Parse("#FAF8F3");
    public static readonly Brush Sand = Parse("#F3EFE6");
    public static readonly Brush CardBorder = Parse("#ECE6D9");
    public static readonly Brush Danger = Parse("#B42318");
    public static readonly Brush DangerLight = Parse("#FDE2E1");

    /// <summary>WPF's own button has square corners and its own hover colours: this one keeps the sample's.</summary>
    private static readonly ControlTemplate RoundButton = (ControlTemplate)XamlReader.Parse(
        """
        <ControlTemplate TargetType="Button" xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                         xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml">
            <Border x:Name="Face" Background="{TemplateBinding Background}" CornerRadius="8" Padding="{TemplateBinding Padding}">
                <ContentPresenter HorizontalAlignment="{TemplateBinding HorizontalContentAlignment}" VerticalAlignment="Center" />
            </Border>
            <ControlTemplate.Triggers>
                <Trigger Property="IsMouseOver" Value="True"><Setter TargetName="Face" Property="Opacity" Value="0.85" /></Trigger>
                <Trigger Property="IsPressed" Value="True"><Setter TargetName="Face" Property="Opacity" Value="0.7" /></Trigger>
                <Trigger Property="IsEnabled" Value="False"><Setter TargetName="Face" Property="Opacity" Value="0.5" /></Trigger>
            </ControlTemplate.Triggers>
        </ControlTemplate>
        """);

    public static Brush Parse(string color)
    {
        var brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(color));
        brush.Freeze();
        return brush;
    }

    public static Border Card(UIElement content, double padding = 16) => new()
    {
        Background = Brushes.White,
        BorderBrush = CardBorder,
        BorderThickness = new Thickness(1),
        CornerRadius = new CornerRadius(12),
        Padding = new Thickness(padding),
        Child = content
    };

    public static Border Banner(TextBlock text, string color) =>
        new() { Background = Parse(color), CornerRadius = new CornerRadius(8), Padding = new Thickness(12), Visibility = Visibility.Collapsed, Child = text };

    public static TextBlock Text(string? text, double size, Brush color, bool bold = false) => new()
    {
        Text = text,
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
            Template = RoundButton,
            Content = new TextBlock { Text = text, TextWrapping = TextWrapping.Wrap, TextAlignment = TextAlignment.Center, FontSize = 14 },
            HorizontalAlignment = HorizontalAlignment.Stretch,
            HorizontalContentAlignment = HorizontalAlignment.Center,
            Padding = new Thickness(12, 10, 12, 10),
            Background = background,
            Foreground = foreground,
            Cursor = System.Windows.Input.Cursors.Hand
        };
        button.Click += (_, _) => onClick();
        return button;
    }

    /// <summary>A vertical stack with a gap between its children (WPF's StackPanel has no Spacing).</summary>
    public static StackPanel Stack(double spacing, params UIElement[] children)
    {
        var panel = new StackPanel();
        foreach (var child in children)
            Add(panel, child, spacing);
        return panel;
    }

    /// <summary>Adds <paramref name="child"/> to a stack, <paramref name="spacing"/> below the one before it.</summary>
    public static void Add(StackPanel panel, UIElement child, double spacing)
    {
        if (panel.Children.Count > 0 && child is FrameworkElement element)
            element.Margin = new Thickness(element.Margin.Left, element.Margin.Top + spacing, element.Margin.Right, element.Margin.Bottom);
        panel.Children.Add(child);
    }

    /// <summary>BeeAppie's logo, as on the website.</summary>
    public static UIElement Logo() => new Viewbox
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
                    StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round
                }
            }
        }
    };
}
