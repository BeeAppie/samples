#nullable enable
using System;
using System.Linq;
using System.Threading.Tasks;
using BeeAppie.Unity;

namespace BeeAppieSample
{
    public static partial class SampleFeatures
    {
        public static SampleFeature Support(ISampleUi ui) => new SampleFeature("Support", "Support and feedback", "Conversations from code, feedback",
            "The client API for support chat and feedback: start a conversation with a message and a screenshot, read the replies, rename it, close it.",
            "Features/Support.cs",
            new SampleAction("Report a problem with a screenshot", SampleKind.Primary, async () => await ReportProblemAsync(await ui.ScreenshotAsync())),
            new SampleAction("Send feedback (an idea, 5 stars)", SampleKind.Plain, SendFeedbackAsync),
            new SampleAction("Show my latest conversation", SampleKind.Plain, ConversationsAsync),
            new SampleAction("Rename and close my latest conversation", SampleKind.Plain, CloseLatestAsync),
            new SampleAction("Test the real-time connection", SampleKind.Plain, RealTimeChatAsync),
            new SampleAction("Refuse / allow chats started by the team", SampleKind.Plain, ToggleTeamChatsAsync));

        public static async Task<string> SendFeedbackAsync()
        {
            await BeeAppieSdk.Client.SubmitFeedbackAsync(FeedbackCategory.Idea, "A level editor would be great.", rating: 5);
            return "Feedback sent: the team sees it in the dashboard (Feedback)";
        }

        /// <summary>Starts a conversation with a message and an image, e.g. a screenshot.</summary>
        public static async Task<string> ReportProblemAsync(byte[]? screenshot)
        {
            var conversation = await BeeAppieSdk.Client.CreateConversationAsync("Problem in the sample");
            await BeeAppieSdk.Client.SendMessageAsync(conversation.Id, "The shop button does nothing.", screenshot);
            return screenshot == null ? "Conversation started" : "Conversation started, with a screenshot";
        }

        public static async Task<string> ConversationsAsync()
        {
            var conversations = await BeeAppieSdk.Client.GetConversationsAsync();
            if (conversations.Count == 0)
                return "No conversations yet";
            var latest = conversations.OrderByDescending(c => c.LastMessageAt).First();
            var messages = await BeeAppieSdk.Client.GetMessagesAsync(latest.Id);
            return $"{conversations.Count} conversation(s); latest \"{latest.Title}\" ({latest.Status}):\n" +
                   string.Join("\n", messages.TakeLast(3).Select(m => $"  {m.Username}: {m.Text}"));
        }

        public static async Task<string> CloseLatestAsync()
        {
            var latest = (await BeeAppieSdk.Client.GetConversationsAsync()).Where(c => c.Status != "Closed")
                .OrderByDescending(c => c.LastMessageAt).FirstOrDefault();
            if (latest == null)
                return "No open conversation";
            await BeeAppieSdk.Client.RenameConversationAsync(latest.Id, $"{latest.Title ?? "Conversation"} (solved)");
            await BeeAppieSdk.Client.CloseConversationAsync(latest.Id);
            return "Renamed and closed: the team sees it as solved";
        }

        /// <summary>A message sent over HTTP comes back on the live connection, as the team's replies do. Not on WebGL.</summary>
        public static async Task<string> RealTimeChatAsync()
        {
            var chat = await BeeAppieSdk.ChatAsync();
            var conversation = await BeeAppieSdk.Client.CreateConversationAsync("Real-time test");
            await chat.JoinConversationAsync(conversation.Id);
            var received = new TaskCompletionSource<string>();
            void OnMessage(Message message) => received.TrySetResult(message.Text ?? "");
            chat.MessageReceived += OnMessage;
            try
            {
                await BeeAppieSdk.Client.SendMessageAsync(conversation.Id, "Hello in real time");
                if (await Task.WhenAny(received.Task, Task.Delay(TimeSpan.FromSeconds(10))) != received.Task)
                    return "No message came back on the live connection within 10 seconds";
                return $"Received \"{received.Task.Result}\" over the live connection";
            }
            finally
            {
                chat.MessageReceived -= OnMessage;
            }
        }

        /// <summary>Whether the team may start chats with this player (their own chats always get replies).</summary>
        public static async Task<string> ToggleTeamChatsAsync()
        {
            await BeeAppieSdk.SetTeamChatsAllowedAsync(!BeeAppieSdk.TeamChatsAllowed);
            return BeeAppieSdk.TeamChatsAllowed ? "The team may start chats with you" : "The team can no longer start chats with you";
        }
    }
}
