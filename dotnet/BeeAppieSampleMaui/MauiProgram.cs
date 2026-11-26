using BeeAppie.Maui;
using BeeAppieSamples;
using Microsoft.Extensions.Logging;

namespace BeeAppieSampleMaui;

public static class MauiProgram
{
    /// <summary>Whether BeeAppie started: false until the developer gives the sample their app key (KeyPage).</summary>
    public static bool Connected { get; private set; }

    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });
        // Your app's test key: pasted when the sample first opens (KeyPage), or built in with -p:BeeAppieAppKey=bak_test_…
        // BeeAppie's production API, unless the build names another (SampleSettings.ApiAddress).
        if (SampleSettings.AppKey is { } appKey)
        {
            builder
                // That is the whole integration: users, sessions and crash capture start automatically.
                .UseBeeAppie(appKey, options =>
                {
                    if (SampleSettings.ApiAddress() is { } api)
                        options.BaseAddress = api;
                })
                // Optional: the ready-made pages (feedback form, support chat, leaderboards…).
                .UseBeeAppieUI(options =>
                {
                    options.AskNameBeforeChat = true;
                    // The pages keep BeeAppie's look (o.Theme.Accent etc. would change it) with the app's fonts.
                    options.Theme.FontFamily = "OpenSansRegular";
                    options.Theme.BoldFontFamily = "OpenSansSemibold";
                })
                // Optional: push notifications (support replies, announcements, your own). The sample asks for the permission
                // from a button rather than at launch, as an app would at a good moment.
                .UseBeeAppiePush(options => options.AskForPermissionAtStartup = false);
            Connected = true;
        }

#if DEBUG
        builder.Logging.AddDebug();
#else
        // Release tests: BeeAppie's messages in the console (logcat on Android, tag DOTNET), where the Debug logger is silent.
        builder.Logging.AddProvider(new ConsoleLoggerProvider());
#endif
        // A crash to try at launch without building again (SampleCrashes.cs): `--crash inner` as a launch argument on iOS and
        // Mac Catalyst. Android reads its intent (MainActivity).
#if IOS || MACCATALYST
        var args = Foundation.NSProcessInfo.ProcessInfo.Arguments; // .NET's own list has no launch arguments there
#else
        var args = Environment.GetCommandLineArgs();
#endif
        var crash = Array.IndexOf(args, "--crash");
        if (crash >= 0 && crash + 1 < args.Length)
            MainPage.CrashOnLaunch = args[crash + 1];
        return builder.Build();
    }

}

/// <summary>Every category's messages on one console line each, e.g. "[BeeAppie] Warning: …".</summary>
sealed class ConsoleLoggerProvider : ILoggerProvider
{
    public ILogger CreateLogger(string categoryName) => new ConsoleLogger(categoryName);
    public void Dispose() { }

    private sealed class ConsoleLogger(string category) : ILogger
    {
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel logLevel) => logLevel >= LogLevel.Information;
        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter) =>
            Console.WriteLine($"[{category}] {logLevel}: {formatter(state, exception)}");
    }
}
