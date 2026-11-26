using Avalonia;
using Avalonia.iOS;
using BeeAppie.Mobile;
using BeeAppieSamples;
using Foundation;
using UIKit;

namespace BeeAppieSampleAvalonia;

[Register("AppDelegate")]
public sealed class AppDelegate : AvaloniaAppDelegate<App>
{
    protected override AppBuilder CustomizeAppBuilder(AppBuilder builder)
    {
        // As an Avalonia app would: BeeAppie.Mobile in the iOS head, started once Avalonia is up (App.cs).
        App.StartBeeAppie = () => BeeAppieMobile.Start(SampleSettings.AppKey!, options =>
        {
            if (SampleSettings.ApiAddress() is { } api)
                options.BaseAddress = api;
        });
        return base.CustomizeAppBuilder(builder).WithInterFont();
    }
}

internal static class Program
{
    private static void Main(string[] args) => UIApplication.Main(args, null, typeof(AppDelegate));
}
