namespace BeeAppieSamples;

/// <summary>
/// The sample reports to BeeAppie's production API with your app's own test key: pasted when the sample first opens, or
/// built in with <c>-p:BeeAppieAppKey=bak_test_…</c> (see <see cref="SampleSettings"/>).
/// </summary>
internal static class SampleLocal
{
    public static bool Enabled => false;

    /// <summary>No built-in key: the sample asks for your app's test key.</summary>
    public static string? AppKey => null;

    public const string AppKeySource = "";

    /// <summary>Signing in needs a token from your backend or a sign-in provider, which a sample can't make (see <see cref="SampleSignIn"/>).</summary>
    public static string? SignInSecret => null;

    public static string TokenFor(string player) => throw new InvalidOperationException(SampleSignIn.HowTo);

    public const string NotConnected = "BeeAppie is not connected: check the internet connection and the app key.";

    /// <summary>Null: the SDK's own API, production.</summary>
    public static Uri? Api => null;
}
