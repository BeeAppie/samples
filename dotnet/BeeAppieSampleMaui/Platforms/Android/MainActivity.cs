using Android.App;
using Android.Content.PM;
using Android.OS;

namespace BeeAppieSampleMaui;

[Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, LaunchMode = LaunchMode.SingleTop, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
public class MainActivity : MauiAppCompatActivity
{
    /// <summary>A crash to try at launch, without building again: <c>adb shell am start -n …/… --es crash inner</c> (SampleCrashes.cs).</summary>
    protected override void OnCreate(Bundle? savedInstanceState)
    {
        MainPage.CrashOnLaunch = Intent?.GetStringExtra("crash");
        base.OnCreate(savedInstanceState);
    }
}