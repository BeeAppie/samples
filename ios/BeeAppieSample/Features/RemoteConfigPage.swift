import BeeAppie
import SwiftUI

extension SampleActions {
    static let config = SampleAction(title: "Refresh the config now", kind: .primary) {
        SampleState.shared.config = await BeeAppieSDK.refreshConfig()
        return "Config refreshed"
    }
    /// Granted in the dashboard (Users › a user) or from store purchases.
    static let entitlements = SampleAction(title: "Check my entitlements") {
        let active = await BeeAppieSDK.refreshEntitlements().active
        if active.isEmpty { return "No entitlements: grant \"premium\" to this user in the dashboard, then check again" }
        return "premium: \(BeeAppieSDK.hasEntitlement("premium")); active: \(active.map(\.key).joined(separator: ", "))"
    }
}

struct RemoteConfigPage: View {
    // New values arrive at start, when the user changes and when the app returns to the foreground (BeeAppieSDK.onConfigChanged).
    @ObservedObject private var state = SampleState.shared

    var body: some View {
        FeaturePage(.remoteConfig) { context in
            // The parameters the sample content adds (Setup › Add the sample's content to Test), each with the value to use until the first fetch.
            Text("welcome_message: \(state.config.string("welcome_message", default: "Welcome!") ?? "")\n" +
                 "new_shop (on for half of the users): \(state.config.isEnabled("new_shop") ? "on" : "off")\n" +
                 "max_lives: \(state.config.int("max_lives", default: 3))")
                .font(.footnote).foregroundStyle(Color.ink)
            ActionButtons(context, SampleActions.config, SampleActions.entitlements)
        }
    }
}
