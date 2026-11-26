using BeeAppie.Contracts;
using BeeAppie.Core;
using BeeAppie.Maui;
using BeeAppieSamples;

namespace BeeAppieSampleMaui;

public partial class SupportPage : FeaturePage
{
    public SupportPage() => InitializeComponent();

    // The ready-made pages: the user's conversations with the team, and the feedback form.
    private async void OnOpenChat(object? sender, EventArgs e) => await Run(null, () => Navigation.PushAsync(PageFactory.GetSupportPage()));
    private async void OnSendFeedback(object? sender, EventArgs e) => await Run(null, () => BeeAppieSdk.Instance.ShowFeedbackPageAsync(Navigation));

    private async void OnReportProblem(object? sender, EventArgs e) => await Run(null, async () =>
    {
        var client = BeeAppieSdk.Instance.Client;
        var conversation = await client.CreateConversationAsync("Problem in the sample");
        // A screenshot of the app, attached to the message (where the platform can take one).
        byte[]? screenshot = null;
        if (Screenshot.Default.IsCaptureSupported)
        {
            var capture = await Screenshot.Default.CaptureAsync();
            using var stream = await capture.OpenReadAsync(ScreenshotFormat.Jpeg, 60);
            using var bytes = new MemoryStream();
            await stream.CopyToAsync(bytes);
            screenshot = bytes.ToArray();
        }
        await client.SendMessageAsync(conversation.Id, "The checkout button does nothing.", screenshot);
        Log(screenshot == null ? "Conversation started" : "Conversation started, with a screenshot");
        await Navigation.PushAsync(await PageFactory.GetConversationPageAsync(conversation.Id));
    });

    private async void OnCloseLatest(object? sender, EventArgs e) => await Run(null, async () =>
    {
        var client = BeeAppieSdk.Instance.Client;
        var latest = (await client.GetConversationsAsync()).Where(c => c.Status != ConversationStatus.Closed)
            .OrderByDescending(c => c.LastMessageAt ?? c.CreatedAt).FirstOrDefault();
        if (latest == null)
        {
            Log("No open conversation");
            return;
        }
        await client.RenameConversationAsync(latest.Id, $"{latest.Title ?? "Conversation"} (solved)");
        await client.CloseConversationAsync(latest.Id);
        Log("Renamed and closed: the team sees it as solved");
    });

    // The same calls as in the Avalonia and Uno samples: BeeAppieSamples.Shared/SampleFeatures.cs (RealTimeChatAsync).
    private async void OnRealTimeChat(object? sender, EventArgs e) => await Run(null, async () => Log(await SampleFeatures.RealTimeChatAsync()));
}
