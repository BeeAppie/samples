using Avalonia;
using BeeAppie.Desktop;
using BeeAppieSamples;

namespace BeeAppieSampleAvalonia;

internal static class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        // BeeAppie's production API, unless the build names another (SampleSettings.ApiAddress).
        App.StartBeeAppie = () => BeeAppieDesktop.Start(SampleSettings.AppKey!, options =>
        {
            if (SampleSettings.ApiAddress() is { } api)
                options.BaseAddress = api;
        });
        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
    }

    public static AppBuilder BuildAvaloniaApp() => AppBuilder.Configure<App>().UsePlatformDetect().WithInterFont();
}
