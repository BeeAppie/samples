#nullable enable
using System;
using System.IO;
using System.Linq;
using UnityEngine;

namespace BeeAppieSample
{
    /// <summary>
    /// The app the sample reports to: the production API and your app's own test key, pasted when the sample opens
    /// (<see cref="SampleKey"/>). Another app without code changes: set them on the BeeAppie Sample object in the scene, or run a build with
    /// <c>-appKey bak_test_… -apiUrl https://api.beeappie.com/ -signInSecret bis_…</c>; <c>-selfTest</c> runs the self test at launch,
    /// <c>-feature Privacy</c> opens that page.
    /// </summary>
    [Serializable]
    public class SampleSettings
    {
        /// <summary>Empty: the key pasted on this device.</summary>
        public string appKey = "";
        /// <summary>Empty: BeeAppie's API (production).</summary>
        public string apiUrl = "";
        /// <summary>A local development build's test sign-in secret (SampleLocal.cs); never built into a game anyone can download.</summary>
        public string signInSecret = "";

        /// <summary>The key to start with, or null until the developer pastes one.</summary>
        public string? AppKey => appKey.Length > 0 ? appKey : SampleKey.Saved ?? SampleLocal.AppKey;

        /// <summary>The API to use, or null for the SDK's own (production).</summary>
        public string? ApiUrl => apiUrl.Length > 0 ? apiUrl : SampleLocal.ApiUrl;

        /// <summary>The test player's sign-in secret, locally; null where samples leave sign-in out (<see cref="SampleSignIn"/>).</summary>
        public string? SignInSecret => SampleLocal.SignInSecret(signInSecret);

        /// <summary>A local development build (SampleLocal.cs): never in the public samples.</summary>
        public static bool Local => SampleLocal.Enabled;

        /// <summary>Runs the self test at launch (command line <c>-selfTest</c>).</summary>
        [NonSerialized] public bool selfTest;
        /// <summary>Quits once the self test is done (command line <c>-quitAfterSelfTest</c>), for automated runs.</summary>
        [NonSerialized] public bool quitAfterSelfTest;
        /// <summary>
        /// Saves a screenshot here after the self test, or else of the page open at launch, then quits (command line
        /// <c>-screenshot path.png</c>).
        /// </summary>
        [NonSerialized] public string? screenshot;
        /// <summary>Opens this feature's page at launch, by title (command line <c>-feature Privacy</c>).</summary>
        [NonSerialized] public string? feature;

        /// <summary>These settings, with what the command line says instead.</summary>
        public SampleSettings WithCommandLine(string[] args)
        {
            for (var i = 0; i < args.Length; i++)
            {
                string? Next() => i + 1 < args.Length ? args[++i] : null;
                switch (args[i])
                {
                    case "-appKey": appKey = Next() ?? appKey; break;
                    case "-apiUrl": apiUrl = Next() ?? apiUrl; break;
                    case "-signInSecret": signInSecret = Next() ?? signInSecret; break;
                    case "-selfTest": selfTest = true; break;
                    case "-quitAfterSelfTest": selfTest = quitAfterSelfTest = true; break;
                    case "-screenshot": screenshot = Next(); break;
                    case "-feature": feature = Next(); break;
                }
            }
            return this;
        }
    }

    /// <summary>
    /// The app key the developer pastes when the sample first opens (from the dashboard: their app's settings › Setup › App keys), kept in
    /// the sample's PlayerPrefs on this device. The same texts in every sample.
    /// </summary>
    public static class SampleKey
    {
        public const string Title = "Connect the sample to your app";

        public const string Message =
            "Paste your app's test key. In the BeeAppie dashboard: your app's settings (the gear next to its name) › Setup › App keys. It is kept on this device only. Or build it in: the App Key field of the sample's settings object in the scene, or -appKey bak_test_… " +
            "\"Add the sample's content to Test\" on the same page gives the sample its leaderboard, achievements and remote config.";

        public const string Placeholder = "bak_test_…";

        private const string PrefsKey = "beeappie-sample-key";

        public static string? Saved => PlayerPrefs.GetString(PrefsKey, "").Trim() is { Length: > 0 } key ? key : null;

        /// <summary>Why the text is not an app key, or null when it is one.</summary>
        public static string? Check(string? key)
        {
            key = key?.Trim();
            if (string.IsNullOrEmpty(key))
                return "Paste the key first.";
            if (key!.StartsWith("sk_", StringComparison.Ordinal) || key.StartsWith("bu_", StringComparison.Ordinal))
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
            PlayerPrefs.SetString(PrefsKey, key!.Trim());
            PlayerPrefs.Save();
            return null;
        }

        /// <summary>The button that forgets a pasted key (<see cref="CanChange"/>).</summary>
        public const string Change = "Use another key";

        /// <summary>After <see cref="Change"/>: BeeAppie started with the old key, so the new one needs the next launch.</summary>
        public const string Forgotten = "Key forgotten. Close the sample and open it again to paste another one.";

        /// <summary>
        /// Which key the sample uses and where it came from, for the home page and the self test, e.g.
        /// "Test key bak_test_5fb5…5802 · pasted on this device". Null before a key is given; set by <see cref="Remember"/>.
        /// </summary>
        public static string? InUse { get; private set; }

        /// <summary>Whether <see cref="Change"/> applies: the key was pasted, not built in.</summary>
        public static bool CanChange { get; private set; }

        /// <summary>Remembers which key BeeAppie started with, for <see cref="InUse"/>.</summary>
        public static void Remember(string key, SampleSettings settings)
        {
            var builtIn = settings.appKey.Length > 0;
            var pasted = !builtIn && Saved == key;
            var kind = key.StartsWith("bak_live_", StringComparison.Ordinal) ? "Live key" : "Test key";
            var source = builtIn ? "built in (the scene's App Key, or -appKey)" : pasted ? "pasted on this device" : SampleLocal.AppKeySource;
            InUse = $"{kind} {Short(key)} · {source}";
            CanChange = pasted;
        }

        /// <summary>The start and end of a key, enough to match it with the dashboard's.</summary>
        public static string Short(string key) => key.Length > 21 ? $"{key.Substring(0, 13)}…{key.Substring(key.Length - 4)}" : key;

        /// <summary>Forgets the pasted key: the sample asks again at the next launch.</summary>
        public static void Forget() => PlayerPrefs.DeleteKey(PrefsKey);
    }

    /// <summary>
    /// Signing in, which needs a token only your backend or a sign-in provider (Apple, Google Play Games via Firebase…) can make.
    /// The samples leave it out (https://beeappie.com/docs/sign-in shows how).
    /// </summary>
    public static class SampleSignIn
    {
        public const string HowTo =
            "Signing in needs a token from your backend or a sign-in provider (Apple, Google Play Games via Firebase…), which a sample can't make. " +
            "See https://beeappie.com/docs/sign-in.";

        public static string TokenFor(string player, string? secret) =>
            secret == null ? throw new SampleSetupNeeded(HowTo) : SampleLocal.TokenFor(player, secret);
    }

    /// <summary>A step that needs something set up first (the sample's content, sign-in): the self test says it as SETUP, not as a failure.</summary>
    public sealed class SampleSetupNeeded : Exception
    {
        public const string AddContent = "In the dashboard: your app's settings › Setup › \"Add the sample's content to Test\" (or create it yourself).";

        public SampleSetupNeeded(string message) : base(message)
        {
        }
    }
}
