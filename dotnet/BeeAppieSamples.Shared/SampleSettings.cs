using System.Reflection;

namespace BeeAppieSamples;

/// <summary>
/// Where the sample reports to and what the build asks it to do (see Samples.props): the production API and your app's own
/// test key, pasted when the sample opens (<see cref="SampleKey"/>) or built in: <c>dotnet build -p:BeeAppieAppKey=bak_test_…</c>.
/// </summary>
public static class SampleSettings
{
    /// <summary>A local development build (SampleLocal.cs): never in the public samples.</summary>
    public static bool Local => SampleLocal.Enabled;

    /// <summary>
    /// The app the sample reports to: the build's key, else the one pasted on this device. Null until the developer gives
    /// one: the sample then asks for it.
    /// </summary>
    public static string? AppKey => BuiltInAppKey ?? SampleKey.Saved ?? SampleLocal.AppKey;

    /// <summary>The key the build gave (<c>-p:BeeAppieAppKey=…</c>), which only a rebuild changes.</summary>
    public static string? BuiltInAppKey => Get("BeeAppieAppKey");

    /// <summary>A local build's test sign-in secret (SampleLocal.cs); never built into an app anyone can download.</summary>
    public static string? SignInSecret => Local ? Get("BeeAppieSignInSecret") ?? SampleLocal.SignInSecret : null;

    /// <summary>Runs <see cref="SampleSelfTest"/> at launch.</summary>
    public static bool SelfTest => Get("BeeAppieSelfTest") == "true";

    /// <summary>Crashes once the self test is done (run the app again to send the report).</summary>
    public static bool Crash => Get("BeeAppieCrash") is { } crash && crash != "false";

    /// <summary>Which crash (<see cref="SampleCrashes.Kinds"/>): <c>-p:BeeAppieCrash=inner</c>; <c>true</c> is a null reference.</summary>
    public static string CrashKind => Get("BeeAppieCrash") is { } kind && kind != "true" ? kind : "null";

    /// <summary>The API to use instead of the default: <c>-p:BeeAppieApiUrl=…</c>.</summary>
    public static Uri? ApiUrl => Get("BeeAppieApiUrl") is { } url ? new Uri(url) : null;

    /// <summary>The API address to set: the build's, else a local build's; null leaves the SDK's own, production.</summary>
    public static Uri? ApiAddress() => ApiUrl ?? SampleLocal.Api;

    private static string? Get(string key) =>
        typeof(SampleSettings).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>().FirstOrDefault(a => a.Key == key)?.Value is
            { Length: > 0 } value ? value : null;
}

/// <summary>
/// The app key the developer pastes when the sample first opens (from the dashboard: their app's settings › Setup › App keys), kept in
/// a file of the sample's own on this device. The same texts in every sample.
/// </summary>
public static class SampleKey
{
    public const string Title = "Connect the sample to your app";

    public const string Message =
        "Paste your app's test key. In the BeeAppie dashboard: your app's settings (the gear next to its name) › Setup › App keys. It is kept on this device only. Or build it in: dotnet build -p:BeeAppieAppKey=bak_test_… " +
        "\"Add the sample's content to Test\" on the same page gives the sample its leaderboard, achievements and remote config.";

    public const string Placeholder = "bak_test_…";

    /// <summary>After saving, where the app can't start BeeAppie again without restarting (MAUI, the plain Android and iOS samples).</summary>
    public const string Restart = "Saved. Close the sample and open it again to connect.";

    private static string File => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "beeappie-sample-key.txt");

    /// <summary>The key pasted earlier on this device, if any.</summary>
    public static string? Saved
    {
        get
        {
            try
            {
                return System.IO.File.Exists(File) && System.IO.File.ReadAllText(File).Trim() is { Length: > 0 } key ? key : null;
            }
            catch (IOException)
            {
                return null;
            }
        }
    }

    /// <summary>Why the text is not an app key, or null when it is one.</summary>
    public static string? Check(string? key)
    {
        key = key?.Trim();
        if (string.IsNullOrEmpty(key))
            return "Paste the key first.";
        if (key.StartsWith("sk_", StringComparison.Ordinal) || key.StartsWith("bu_", StringComparison.Ordinal))
            return "That is a secret server or upload key: never put it in an app. Paste the app's test key (bak_test_…).";
        if (!key.StartsWith("bak_", StringComparison.Ordinal) || key.Length < 12 || key.Any(char.IsWhiteSpace))
            return "That doesn't look like an app key. They start with bak_test_ (or bak_live_).";
        return null;
    }

    /// <summary>Keeps the key on this device. Returns <see cref="Check"/>'s message, or null when saved.</summary>
    public static string? Save(string? key)
    {
        if (Check(key) is { } problem)
            return problem;
        Directory.CreateDirectory(Path.GetDirectoryName(File)!);
        System.IO.File.WriteAllText(File, key!.Trim());
        return null;
    }

    /// <summary>The button that forgets a pasted key (<see cref="CanChange"/>).</summary>
    public const string Change = "Use another key";

    /// <summary>After <see cref="Change"/>: BeeAppie started with the old key, so the new one needs the next launch.</summary>
    public const string Forgotten = "Key forgotten. Close the sample and open it again to paste another one.";

    /// <summary>
    /// Which key the sample uses and where it came from, for the home page and the self test, e.g.
    /// "Test key bak_test_5fb5…5802 · pasted on this device". Null before a key is given.
    /// </summary>
    public static string? InUse =>
        SampleSettings.AppKey is not { } key ? null
        : $"{(key.StartsWith("bak_live_", StringComparison.Ordinal) ? "Live key" : "Test key")} {Short(key)} · " +
          (SampleSettings.BuiltInAppKey != null ? "built in (rebuild to change it)"
              : Saved != null ? "pasted on this device"
              : SampleLocal.AppKeySource);

    /// <summary>Whether <see cref="Change"/> applies: the key was pasted, not built in.</summary>
    public static bool CanChange => SampleSettings.BuiltInAppKey == null && Saved != null;

    /// <summary>The start and end of a key, enough to match it with the dashboard's.</summary>
    public static string Short(string key) => key.Length > 21 ? $"{key[..13]}…{key[^4..]}" : key;

    /// <summary>Forgets the pasted key (the sample asks again at the next launch).</summary>
    public static void Forget()
    {
        if (System.IO.File.Exists(File))
            System.IO.File.Delete(File);
    }
}

/// <summary>
/// Signing in, which needs a token only your backend or a sign-in provider (Apple, Google, Firebase…) can make. The samples
/// leave it out (https://beeappie.com/docs/sign-in shows how).
/// </summary>
public static class SampleSignIn
{
    public const string HowTo =
        "Signing in needs a token from your backend or a sign-in provider (Apple, Google, Firebase…), which a sample can't make. " +
        "See https://beeappie.com/docs/sign-in.";

    public static bool Available => SampleSettings.SignInSecret != null;

    public static string TokenFor(string player) => SampleLocal.TokenFor(player);
}
