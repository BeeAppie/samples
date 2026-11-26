#nullable enable

namespace BeeAppieSample
{
    /// <summary>
    /// The sample reports to BeeAppie's production API with your app's own test key: pasted when the sample first opens, or
    /// set on the BeeAppie Sample object in the scene (see SampleSettings.cs).
    /// </summary>
    public static class SampleLocal
    {
        public static bool Enabled => false;

        /// <summary>No built-in key: the sample asks for your app's test key.</summary>
        public static string? AppKey => null;

        public const string AppKeySource = "";

        /// <summary>Null: the SDK's own API, production.</summary>
        public static string? ApiUrl => null;

        /// <summary>Signing in needs a token from your backend or a sign-in provider, which a sample can't make (see <see cref="SampleSignIn"/>).</summary>
        public static string? SignInSecret(string configured) => null;

        public static string TokenFor(string player, string secret) => throw new SampleSetupNeeded(SampleSignIn.HowTo);

        public const string NotConnected = "BeeAppie is not connected: check the internet connection and the app key.";
    }
}
