import BeeAppie
import SwiftUI

extension SampleActions {
    static let closeLatest = SampleAction(title: "Rename and close my latest conversation") {
        guard let latest = try await BeeAppieSDK.client.getConversations().filter({ $0.status != .closed })
            .max(by: { ($0.lastMessageAt ?? $0.createdAt ?? .distantPast) < ($1.lastMessageAt ?? $1.createdAt ?? .distantPast) })
        else { return "No open conversation" }
        _ = try await BeeAppieSDK.client.renameConversation(latest.id, title: "\(latest.title ?? "Conversation") (solved)")
        _ = try await BeeAppieSDK.client.closeConversation(latest.id)
        return "Renamed and closed: the team sees it as solved"
    }
    static let realTime = SampleAction(title: "Test the real-time connection") {
        // A message sent over HTTP comes back on the live connection, as the team's replies do.
        let chat = try await BeeAppieSDK.chat()
        let conversation = try await BeeAppieSDK.client.createConversation(title: "Real-time test")
        try await chat.joinConversation(conversation.id)
        let events = chat.events()
        let sent = try await BeeAppieSDK.client.sendMessage(conversationId: conversation.id, text: "Hello in real time")
        for await event in events {
            if case .message(let message) = event, message.id == sent.id { break }
        }
        try await chat.leaveConversation(conversation.id)
        return "Received \"Hello in real time\" over the live connection"
    }
}

struct SupportPage: View {
    var body: some View {
        FeaturePage(.support) { context in
            // The ready-made screens: the user's conversations with the team, and the feedback form.
            ScreenButton(context, "Support chat", .support, kind: .primary)
            ScreenButton(context, "Send feedback", .feedback)
            ActionButtons(context, SampleAction(title: "Report a problem from code") {
                let conversation = try await BeeAppieSDK.client.createConversation(title: "Problem in the sample")
                _ = try await BeeAppieSDK.client.sendMessage(conversationId: conversation.id, text: "The checkout button does nothing.")
                context.screen = .conversation(conversation.id)
                return "Conversation started"
            })
            ActionButtons(context, SampleActions.closeLatest, SampleActions.realTime)
        }
    }
}
