using BeeAppie.Contracts;
using BeeAppie.Core;
using BeeAppie.Maui;
using BeeAppieSamples;

namespace BeeAppieSampleMaui;

public partial class PrivacyPage : FeaturePage
{
    public PrivacyPage()
    {
        InitializeComponent();
        UpdateStatus();
    }

    // The profile page changes consent too: show what it is now when coming back.
    protected override void OnAppearing()
    {
        base.OnAppearing();
        UpdateStatus();
    }

    private void UpdateStatus() => ConsentLabel.Text = SampleFeatures.Status();

    private async void OnAllowAll(object? sender, EventArgs e) => await Run("Consent saved", async () =>
    {
        await BeeAppieSdk.Instance.SetConsentAsync(new ConsentDto
        {
            EventPermission = true,
            SessionPermission = true,
            IssuesPermission = true
        });
        UpdateStatus();
    });

    // The ready-made profile page: name, photo, and the consent switches.
    private async void OnOpenProfile(object? sender, EventArgs e) => await Run(null, () => Navigation.PushAsync(PageFactory.GetProfilePage()));

    private async void OnExportData(object? sender, EventArgs e) => await Run(null, async () =>
    {
        // A ZIP of everything BeeAppie stores about the user, in the app's cache folder: share it, or save it.
        var path = await BeeAppieSdk.Instance.ExportUserDataAsync();
        Log($"Your data: {Path.GetFileName(path)} ({new FileInfo(path).Length / 1024.0:0.#} KB)");
        await Share.Default.RequestAsync(new ShareFileRequest { Title = "Your data", File = new ShareFile(path) });
    });

    private async void OnEraseAnalytics(object? sender, EventArgs e) => await Run("Events, sessions and error reports erased; the account stays", async () =>
    {
        await BeeAppieSdk.Instance.Client.DeleteMyEventsAsync();
        await BeeAppieSdk.Instance.Client.DeleteMySessionsAsync();
        await BeeAppieSdk.Instance.Client.DeleteMyIssuesAsync();
    });

    private async void OnDeleteData(object? sender, EventArgs e) => await Run(null, async () =>
    {
        if (!await DisplayAlertAsync("Delete my data", "Everything BeeAppie stores about you is deleted, on the server and on this device.", "Delete", "Cancel"))
            return;
        await BeeAppieSdk.Instance.DeleteUserAsync();
        Log("Deleted: continuing as a new anonymous user");
        UpdateStatus();
    });
}
