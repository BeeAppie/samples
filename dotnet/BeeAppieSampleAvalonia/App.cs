using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Themes.Fluent;
using BeeAppie.AvaloniaUI;
using BeeAppie.Core;
using BeeAppieSamples;

namespace BeeAppieSampleAvalonia;

/// <summary>The app, the same on the desktop and on Android: each head starts BeeAppie its own way.</summary>
public sealed class App : Avalonia.Application
{
    /// <summary>Starts BeeAppie the platform's way (BeeAppie.Desktop or BeeAppie.Mobile); set by each head before the app starts.</summary>
    public static Func<BeeAppieSdk>? StartBeeAppie { get; set; }

    public override void Initialize()
    {
        Styles.Add(new FluentTheme());
        // BeeAppie's look for the sample's own controls (light, honey accent); BeeAppie's screens follow the system.
        RequestedThemeVariant = ThemeVariant.Light;
        Resources["SystemAccentColor"] = Color.Parse("#F5B301");
    }

    public override void OnFrameworkInitializationCompleted()
    {
        // Your app's test key: pasted when the sample first opens (KeyView), or built in with -p:BeeAppieAppKey=bak_test_…
        // BeeAppie's production API, unless the build names another (SampleSettings.ApiAddress).
        Control first = SampleSettings.AppKey == null ? new KeyView(() => Show(Start())) : Start();
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            desktop.MainWindow = new Window { Title = "BA sample Avalonia", Width = 480, Height = 860, Content = first };
        else if (ApplicationLifetime is ISingleViewApplicationLifetime single)
            single.MainView = first;
        base.OnFrameworkInitializationCompleted();
    }

    /// <summary>On the UI thread, once Avalonia is up: where an Avalonia app starts BeeAppie.</summary>
    private static MainView Start()
    {
        StartBeeAppie?.Invoke();
        BeeAppieUI.Configure(o => o.AskNameBeforeChat = true);
        return new MainView();
    }

    private void Show(Control view)
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime { MainWindow: { } window })
            window.Content = view;
        else if (ApplicationLifetime is ISingleViewApplicationLifetime single)
            single.MainView = view;
    }
}
