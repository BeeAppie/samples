import BeeAppie
import SwiftUI

extension SampleActions {
    static let connection = SampleAction(title: "Check the connection to BeeAppie") {
        let status = try await BeeAppieSDK.client.getStatus()
        return "BeeAppie \(status.version), server clock \(status.serverTime.map { $0.formatted(date: .omitted, time: .standard) } ?? "-")"
    }

    /// The config, checked for the values "Add the sample's content to Test" creates.
    static let configChecked = SampleAction(title: "Remote config") {
        let config = await BeeAppieSDK.refreshConfig()
        SampleState.shared.config = config
        guard let welcome = config.string("welcome_message") else {
            throw SampleSetupNeeded(message: "the app has no welcome_message value. " + SampleSetupNeeded.addContent)
        }
        return "welcome_message=\(welcome), max_lives=\(config.int("max_lives"))"
    }

    /// Every action without a screen that leaves the user as they are, then polls, announcements and feedback.
    static let selfTest: [SampleAction] = [allowAll, signIn, event, error, issue, properties, score, configChecked, entitlements, userData, realTime, flush] + [
        SampleAction(title: "Polls") {
            let polls = try await BeeAppieSDK.client.getPolls()
            if polls.isEmpty { throw SampleSetupNeeded(message: "the app has no open poll. " + SampleSetupNeeded.addContent) }
            guard let poll = polls.first(where: { !$0.hasVoted }), let option = poll.options.first else { return "\(polls.count) poll(s), all voted" }
            try await BeeAppieSDK.client.vote(pollId: poll.id, choices: [PollChoice(optionId: option.id)])
            return "Voted in \(poll.title): \(try await BeeAppieSDK.client.getPollResults(pollId: poll.id).totalVotes) vote(s)"
        },
        SampleAction(title: "Announcements") {
            let items = try await BeeAppieSDK.client.getCommunications()
            if items.isEmpty { throw SampleSetupNeeded(message: "the app has no announcement. " + SampleSetupNeeded.addContent) }
            if let first = items.first {
                try await BeeAppieSDK.client.markCommunicationViewed(first.id)
                try await BeeAppieSDK.client.markCommunicationAcknowledged(first.id)
            }
            return "\(items.count), first read and acknowledged"
        },
        SampleAction(title: "Feedback") {
            "conversation \(try await BeeAppieSDK.client.submitFeedback(category: .idea, message: "Sent from the iOS sample", rating: 5).id)"
        },
    ]

    /// Each action in turn; a failure is reported and the rest still run. A step that needs something set up in the dashboard
    /// first (the sample's content, sign-in) says what, as SETUP, without failing.
    @MainActor
    static func runSelfTest(_ log: (String) -> Void) async {
        log("Self test started")
        if let key = SampleKey.inUse { log("KEY  \(key)") }
        var failed = 0
        for action in selfTest {
            do {
                log(try await action.run())
            } catch let setup as SampleSetupNeeded {
                log("SETUP \(action.title): \(setup.message)")
            } catch let error as BeeAppieAPIError where error.code == ErrorCodes.notFound {
                log("SETUP \(action.title): \(error.localizedDescription) \(SampleSetupNeeded.addContent)")
            } catch {
                failed += 1
                log("\(action.title) failed: \(error.localizedDescription)")
            }
        }
        SampleState.shared.refresh()
        log(failed == 0 ? "Self test finished" : "Self test finished: \(failed) failed")
    }
}

struct SelfTestPage: View {
    var body: some View {
        FeaturePage(.selfTest) { context in
            SampleButton("Run the self test", .primary) { Task { await SampleActions.runSelfTest { context.log($0) } } }
            ActionButtons(context, SampleActions.connection)
        }
    }
}
