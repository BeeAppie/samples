using BeeAppie.Contracts;

namespace BeeAppieSamples;

public static partial class SampleFeatures
{
    public static SampleFeature Support(ISampleUi ui) => new("Support", "💬", "Support and feedback",
        ui.HasScreens ? "Chat with your team, feedback" : "Conversations from code",
        ui.HasScreens
            ? "Ready-made support chat and feedback, or the client API under them: start a conversation with a message, rename it, close it."
            : "The client API under the ready-made screens: start a conversation with a message, rename it, close it, and the live connection.",
        "Features/Support.cs",
        [
            // The ready-made screens: the user's conversations with the team, and the feedback form.
            .. ui.HasScreens
                ? new SampleItem[]
                {
                    new SampleScreenButton("Support chat", SampleScreen.Support, SampleKind.Primary),
                    new SampleScreenButton("Send feedback", SampleScreen.Feedback)
                }
                : [],
            new SampleAction("Report a problem from code", ui.HasScreens ? SampleKind.Plain : SampleKind.Primary, async () =>
            {
                var conversation = await ReportProblemAsync();
                if (!ui.HasScreens)
                    return $"Conversation {conversation} started";
                await ui.OpenConversationAsync(conversation);
                return "Conversation started";
            }),
            new SampleAction("Rename and close my latest conversation", SampleKind.Plain, CloseLatestAsync),
            new SampleAction("Test the real-time connection", SampleKind.Plain, RealTimeChatAsync)
        ]);

    /// <summary>Starts a conversation with a message (and an image, e.g. a screenshot); returns it to open it.</summary>
    public static async Task<string> ReportProblemAsync(byte[]? screenshot = null)
    {
        var conversation = await BeeAppie.Client.CreateConversationAsync("Problem in the sample");
        await BeeAppie.Client.SendMessageAsync(conversation.Id, "The checkout button does nothing.", screenshot);
        return conversation.Id;
    }

    public static async Task<string> CloseLatestAsync()
    {
        var latest = (await BeeAppie.Client.GetConversationsAsync()).Where(c => c.Status != ConversationStatus.Closed)
            .OrderByDescending(c => c.LastMessageAt ?? c.CreatedAt).FirstOrDefault();
        if (latest == null)
            return "No open conversation";
        await BeeAppie.Client.RenameConversationAsync(latest.Id, $"{latest.Title ?? "Conversation"} (solved)");
        await BeeAppie.Client.CloseConversationAsync(latest.Id);
        return "Renamed and closed: the team sees it as solved";
    }

    /// <summary>A message sent over HTTP comes back on the live connection, as the team's replies do.</summary>
    public static async Task<string> RealTimeChatAsync()
    {
        var chat = await BeeAppie.GetChatAsync();
        var conversation = await BeeAppie.Client.CreateConversationAsync("Real-time test");
        await chat.JoinConversationAsync(conversation.Id);
        var received = new TaskCompletionSource<string>();
        chat.MessageReceived += message => received.TrySetResult(message.Text ?? "");
        await BeeAppie.Client.SendMessageAsync(conversation.Id, "Hello in real time");
        return $"Received \"{await received.Task.WaitAsync(TimeSpan.FromSeconds(10))}\" over the live connection";
    }
}
