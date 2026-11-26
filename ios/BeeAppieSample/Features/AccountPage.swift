import BeeAppie
import SwiftUI

/// The player name typed on the Account page.
@MainActor var player = "alice"

extension SampleActions {
    static let signIn = SampleAction(title: "Sign in as this test player", kind: .primary) {
        // In a real app: the id token from your login SDK, or a token from your backend.
        let result = try await BeeAppieSDK.signIn(idToken: try SampleSignIn.token(for: player))
        return result.merged ? "Signed in as \(player): this device's data was merged into the account" : "Signed in as \(player)"
    }
    static let signOut = SampleAction(title: "Sign out") {
        guard BeeAppieSDK.currentUser?.isAnonymous == false else { return "Not signed in" }
        return "Signed out, now \(try await BeeAppieSDK.signOut().user.username)"
    }
    /// A second account (e.g. Apple and Google) for the same user, so either signs in to the same data.
    static let link = SampleAction(title: "Link the player above as a second account") {
        "Linked: \(try await BeeAppieSDK.client.linkIdentity(idToken: try SampleSignIn.token(for: player)).identities.count) account(s) now sign in to this user"
    }
    static let unlink = SampleAction(title: "Unlink the newest account") {
        // The last account cannot be unlinked while signed in (sign out instead).
        guard let newest = BeeAppieSDK.currentUser?.identities.max(by: { ($0.createdAt ?? .distantPast) < ($1.createdAt ?? .distantPast) })
        else { return "No account linked" }
        _ = try await BeeAppieSDK.client.unlinkIdentity(newest.id)
        return "Unlinked \(newest.subject)"
    }
    /// Describe the user, to target announcements and push in the dashboard.
    static let properties = SampleAction(title: "Set user properties (plan, level)") {
        let level = Int.random(in: 1...50)
        await BeeAppieSDK.setUserProperties(["plan": "gold", "level": level])
        return "User properties saved: plan = gold, level = \(level)"
    }
}

struct AccountPage: View {
    @ObservedObject private var state = SampleState.shared
    @State private var name = player

    var body: some View {
        FeaturePage(.account) { context in
            Text(state.status).font(.footnote).foregroundStyle(Color.ink)
            if !SampleSignIn.available { Text(SampleSignIn.howTo).font(.footnote).foregroundStyle(Color.danger) }
            TextField("Player name, e.g. alice", text: $name)
                .textFieldStyle(.roundedBorder)
                .autocorrectionDisabled()
                .onChange(of: name) { player = $0.trimmingCharacters(in: .whitespaces) }
            ActionButtons(context, SampleActions.signIn, SampleActions.signOut, SampleActions.link, SampleActions.unlink, SampleActions.properties)
        }
    }
}
