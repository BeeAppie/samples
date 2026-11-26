import BeeAppie
import SwiftUI

extension SampleActions {
    static let score = SampleAction(title: "Submit a random score", kind: .primary) {
        // Achievements and the score: on the device at once (also offline) and sent in batches with the time each happened;
        // BeeAppieUI shows "Achievement unlocked" by itself.
        let achievements = BeeAppieSDK.achievements
        achievements.unlock("first-score")
        achievements.increment("five-games")
        // By key, not id, so the same code works with the test and live app keys (all created by Setup › Add the sample's content to Test, in the dashboard).
        let score = Int.random(in: 1...1000)
        let leaderboards = BeeAppieSDK.leaderboards
        leaderboards.submitScore("high-score", Double(score))
        let games = achievements.get("five-games").map { "; five games: \($0.progress) of \($0.goal)" } ?? ""
        // Only to show the position here: a game would just submit and move on.
        guard await leaderboards.sendNow(), let best = try await BeeAppieSDK.client.getMyEntries("high-score").min(by: { $0.position < $1.position }) else {
            return "Scored \(score): kept on the device, sent once BeeAppie can be reached (\(leaderboards.pendingScores) waiting)\(games)"
        }
        return "Scored \(score): your best is \(Int(best.score)), position \(best.position)\(games); achievement changes waiting: \(achievements.pendingWrites)"
    }
    static let removeScore = SampleAction(title: "Remove my lowest score") {
        guard let lowest = try await BeeAppieSDK.client.getMyEntries("high-score").min(by: { $0.score < $1.score }) else { return "No score to remove" }
        try await BeeAppieSDK.client.deleteEntry("high-score", entryId: lowest.id)
        return "Removed the score \(Int(lowest.score))"
    }
}

struct LeaderboardsPage: View {
    var body: some View {
        FeaturePage(.leaderboards) { context in
            ActionButtons(context, SampleActions.score, SampleActions.removeScore)
            // The ready-made screens: every leaderboard, one by key, and the achievements.
            ScreenButton(context, "Leaderboards", .rankings)
            ScreenButton(context, "High score leaderboard", .leaderboard("high-score"))
            ScreenButton(context, "Achievements", .achievements)
        }
    }
}
