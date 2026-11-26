using System.Windows;
using BeeAppie.Desktop;
using BeeAppie.WpfUI;
using BeeAppieSamples;

namespace BeeAppieSampleWpf;

/// <summary>
/// The app, in code: where a WPF app starts BeeAppie (App.OnStartup, on the UI thread so BeeAppie's events arrive there).
/// Crashes need nothing more: an exception WPF's dispatcher doesn't handle ends the app through .NET's handler, which
/// BeeAppie.Desktop listens to, and the next launch sends the report.
/// </summary>
public sealed class App : Application
{
    [STAThread]
    public static int Main() => new App().Run();

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        var window = new Window
        {
            Title = "BA sample WPF",
            Width = 480,
            Height = 860,
            WindowStartupLocation = WindowStartupLocation.CenterScreen,
            Background = SampleViews.Cream
        };
        // Your app's test key: pasted when the sample first opens (KeyView), or built in with -p:BeeAppieAppKey=bak_test_…
        // BeeAppie's production API, unless the build names another (SampleSettings.ApiAddress).
        window.Content = SampleSettings.AppKey == null ? new KeyView(() => window.Content = Start()) : Start();
        MainWindow = window;
        window.Show();
    }

    private static MainView Start()
    {
        BeeAppieDesktop.Start(SampleSettings.AppKey!, options =>
        {
            if (SampleSettings.ApiAddress() is { } api)
                options.BaseAddress = api;
        });
        BeeAppieUI.Configure(o => o.AskNameBeforeChat = true);
        return new MainView();
    }
}
