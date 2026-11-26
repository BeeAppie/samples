using BeeAppie.Core;
using BeeAppie.Mobile;
using BeeAppieSamples;

namespace BeeAppieSampleMobileIos;

[Register ("AppDelegate")]
public class AppDelegate : UIApplicationDelegate {
	public override bool FinishedLaunching (UIApplication application, NSDictionary? launchOptions)
	{
		// Your app's test key: pasted when the sample first opens (KeyViewController), or built in with
		// -p:BeeAppieAppKey=bak_test_…
		if (SampleSettings.AppKey != null)
			StartBeeAppie ();
		return true;
	}

	/// <summary>As an Avalonia or Uno app would: from the app's code at launch (or once the key is pasted).</summary>
	public static void StartBeeAppie ()
	{
		BeeAppieMobile.Start (SampleSettings.AppKey!, options => {
			if (SampleSettings.ApiAddress() is { } api)
				options.BaseAddress = api;
			options.Logger = new ConsoleLogger ();
		});
		// The device token needs the Push Notifications capability (aps-environment) and a signing team: the sample has neither,
		// so Apple refuses to register it and BeeAppie logs why. The permission is asked from a button (the Push page).
		BeeAppieMobilePush.Start (options => options.AskForPermissionAtStartup = false);
	}

	public override UISceneConfiguration GetConfiguration (UIApplication application, UISceneSession connectingSceneSession, UISceneConnectionOptions options)
	{
		// Called when a new scene session is being created.
		// Use this method to select a configuration to create the new scene with.
		// "Default Configuration" is defined in the Info.plist's 'UISceneConfigurationName' key.
		return new UISceneConfiguration ("Default Configuration", connectingSceneSession.Role);
	}

	public override void DidDiscardSceneSessions (UIApplication application, NSSet<UISceneSession> sceneSessions)
	{
		// Called when the user discards a scene session.
		// If any sessions were discarded while the application was not running, this will be called shortly after 'FinishedLaunching'.
		// Use this method to release any resources that were specific to the discarded scenes, as they will not return.
	}
}

/// <summary>BeeAppie's own messages, in the console with the self test's.</summary>
sealed class ConsoleLogger : Microsoft.Extensions.Logging.ILogger {
	public IDisposable? BeginScope<TState> (TState state) where TState : notnull => null;
	public bool IsEnabled (Microsoft.Extensions.Logging.LogLevel level) => true;
	public void Log<TState> (Microsoft.Extensions.Logging.LogLevel level, Microsoft.Extensions.Logging.EventId id, TState state, Exception? exception, Func<TState, Exception?, string> formatter) =>
		Console.WriteLine ($"[BeeAppie] {level}: {formatter (state, exception)}");
}
