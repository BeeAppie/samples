using Android.App;
using Android.Content.PM;
using Android.Runtime;
using Android.Views;
using Uno.UI.Hosting;

namespace BeeAppieSampleUno.Droid;

[Application(Label = "BA sample Uno", Icon = "@mipmap/ic_launcher", HardwareAccelerated = true)]
public sealed class AndroidApp(IntPtr javaReference, JniHandleOwnership transfer)
    : Uno.UI.Runtime.Android.NativeApplication(javaReference, transfer)
{
    // Uno 7: the host is built here (Uno 6's NativeApplication took the app factory instead).
    protected override UnoPlatformHost CreateHost() =>
        UnoPlatformHostBuilder.Create().App(() => new App()).UseAndroid().Build();
}

[Activity(MainLauncher = true, Theme = "@style/Theme.AppCompat.DayNight.NoActionBar", ConfigurationChanges = global::Uno.UI.ActivityHelper.AllConfigChanges,
    WindowSoftInputMode = SoftInput.AdjustResize | SoftInput.StateHidden, Exported = true)]
public sealed class MainActivity : Uno.UI.Runtime.Android.ApplicationActivity;
