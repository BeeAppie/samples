using BeeAppie.Contracts;
using BeeAppie.Core;
using BeeAppie.Maui;
using BeeAppieSamples;

namespace BeeAppieSampleMaui;

public partial class AccountPage : FeaturePage
{
    public AccountPage()
    {
        InitializeComponent();
        // Needs Sign in with Apple enabled for the app id, and an Apple provider in the dashboard.
        AppleButton.IsVisible = DeviceInfo.Platform == DevicePlatform.iOS;
        UpdateStatus();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        BeeAppieSdk.Instance.UserChanged += OnUserChanged;
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        BeeAppieSdk.Instance.UserChanged -= OnUserChanged;
    }

    private void OnUserChanged(object? sender, UserDto user) => MainThread.BeginInvokeOnMainThread(UpdateStatus);

    private void UpdateStatus() => StatusLabel.Text = SampleFeatures.Status();

    private async void OnSignInTestPlayer(object? sender, EventArgs e) => await Run(null, async () =>
    {
        var player = PlayerEntry.Text?.Trim();
        if (string.IsNullOrEmpty(player))
            return;
        // In a real app: the id token from your login SDK, or a token from your backend.
        var result = await BeeAppieSdk.Instance.SignInAsync(SampleSignIn.TokenFor(player));
        Log(result.Merged ? $"Signed in as {player}: this device's data was merged into the account" : $"Signed in as {player}");
    });

    private async void OnSignInWithApple(object? sender, EventArgs e) => await Run(null, async () =>
    {
        var apple = await AppleSignInAuthenticator.AuthenticateAsync();
        var idToken = apple.IdToken ?? throw new InvalidOperationException("Apple returned no id token.");
        var result = await BeeAppieSdk.Instance.SignInAsync(idToken);
        Log(result.Merged ? "Signed in with Apple (data merged)" : "Signed in with Apple");
    });

    private async void OnSignOut(object? sender, EventArgs e) => await Run(null, async () =>
    {
        if (BeeAppieSdk.Instance.CurrentUser?.IsAnonymous != false)
        {
            Log("Not signed in");
            return;
        }
        await BeeAppieSdk.Instance.SignOutAsync();
        Log("Signed out: continuing as a new anonymous user");
    });

    private async void OnLinkAccount(object? sender, EventArgs e) => await Run(null, async () =>
    {
        var player = PlayerEntry.Text?.Trim();
        if (string.IsNullOrEmpty(player))
        {
            Log("Type a player name to link first");
            return;
        }
        var user = await BeeAppieSdk.Instance.Client.LinkIdentityAsync(SampleSignIn.TokenFor(player));
        Log($"Linked: {user.Identities.Count} account(s) now sign in to this user");
        UpdateStatus();
    });

    private async void OnUnlinkAccount(object? sender, EventArgs e) => await Run(null, async () =>
    {
        // The last account cannot be unlinked while signed in (sign out instead).
        var newest = BeeAppieSdk.Instance.CurrentUser?.Identities.OrderByDescending(i => i.CreatedAt).FirstOrDefault();
        if (newest == null)
        {
            Log("No account linked");
            return;
        }
        await BeeAppieSdk.Instance.Client.UnlinkIdentityAsync(newest.Id);
        Log($"Unlinked {newest.Subject}");
        UpdateStatus();
    });

    private async void OnSetProperties(object? sender, EventArgs e) => await Run("User properties saved: target them in the dashboard", () =>
        BeeAppieSdk.Instance.SetUserPropertiesAsync(new Dictionary<string, object?>
        {
            ["plan"] = "gold",
            ["level"] = Random.Shared.Next(1, 50)
        }));
}
