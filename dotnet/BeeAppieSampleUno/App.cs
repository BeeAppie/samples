using BeeAppie.UnoUI;
using BeeAppieSamples;

namespace BeeAppieSampleUno;

/// <summary>The app, the same on the desktop, Android and iOS: BeeAppie starts the platform's way, then the main page shows.</summary>
public sealed partial class App : Application
{
    private Window? _window;

    public App() => InitializeComponent();

    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        // Your app's test key: pasted when the sample first opens (KeyPage), or built in with -p:BeeAppieAppKey=bak_test_…
        // BeeAppie's production API, unless the build names another (SampleSettings.ApiAddress).
        _window = new Window();
        _window.Content = SampleSettings.AppKey == null ? new KeyPage(() => _window.Content = Start()) : Start();
        _window.Activate();
    }

    /// <summary>As an Uno app would: BeeAppie.Mobile in the mobile heads, BeeAppie.Desktop on the desktop, at launch.</summary>
    private static MainPage Start()
    {
#if ANDROID || IOS
        BeeAppie.Mobile.BeeAppieMobile.Start(SampleSettings.AppKey!, options =>
        {
            if (SampleSettings.ApiAddress() is { } api)
                options.BaseAddress = api;
        });
#else
        BeeAppie.Desktop.BeeAppieDesktop.Start(SampleSettings.AppKey!, options =>
        {
            if (SampleSettings.ApiAddress() is { } api)
                options.BaseAddress = api;
        });
#endif
        BeeAppieUI.Configure(o => o.AskNameBeforeChat = true);
        return new MainPage();
    }
}
