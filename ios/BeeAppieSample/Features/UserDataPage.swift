import BeeAppie
import SwiftUI

/// What the "User data" action stores for the user, the same on all their devices.
struct SampleSettings: Codable {
    var theme: String
    var launches: Int
}

extension SampleActions {
    static let userData = SampleAction(title: "Save a setting (counts launches)", kind: .primary) {
        let launches = (BeeAppieSDK.userData.get(SampleSettings.self, in: "settings", key: "sample")?.launches ?? 0) + 1
        BeeAppieSDK.userData.put(SampleSettings(theme: "dark", launches: launches), in: "settings", key: "sample")
        let sent = await BeeAppieSDK.userData.refresh()
        return "settings/sample: launches = \(launches), " +
            (sent ? "stored on BeeAppie" : "\(BeeAppieSDK.userData.pendingWrites) write(s) waiting (signed in? \"User data\" on?)")
    }
}

struct UserDataPage: View {
    var body: some View {
        FeaturePage(.userData) { context in
            ActionButtons(context, SampleActions.userData)
        }
    }
}
