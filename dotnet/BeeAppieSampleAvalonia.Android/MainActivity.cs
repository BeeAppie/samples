using Android.App;
using Android.Content.PM;
using Android.Runtime;
using Avalonia;
using Avalonia.Android;
using BeeAppie.Mobile;
using BeeAppieSamples;

namespace BeeAppieSampleAvalonia;

[Application]
public sealed class AndroidApp(IntPtr handle, JniHandleOwnership transfer) : AvaloniaAndroidApplication<App>(handle, transfer)
{
    protected override AppBuilder CustomizeAppBuilder(AppBuilder builder)
    {
        // As an Avalonia app would: BeeAppie.Mobile in the Android head, started once Avalonia is up (App.cs).
        App.StartBeeAppie = () => BeeAppieMobile.Start(SampleSettings.AppKey!, options =>
        {
            if (SampleSettings.ApiAddress() is { } api)
                options.BaseAddress = api;
        });
        return base.CustomizeAppBuilder(builder).WithInterFont();
    }

}

[Activity(Label = "BA sample Avalonia", Theme = "@style/Theme.AppCompat.DayNight.NoActionBar", MainLauncher = true,
    ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize | ConfigChanges.UiMode)]
public sealed class MainActivity : AvaloniaMainActivity;
