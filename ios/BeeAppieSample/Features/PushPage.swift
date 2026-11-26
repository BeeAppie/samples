import BeeAppie
import BeeAppiePush
import SwiftUI

extension SampleActions {
    // BeeAppiePush.start in BeeAppieSampleApp sets push up; the sample asks for the permission here, as an app would at a good moment.
    static let push = SampleAction(title: "Allow notifications", kind: .primary) {
        await BeeAppiePush.requestPermission() ? "Notifications allowed" : "Notifications not allowed"
    }
    /// Saved on the device and the server, the token kept; Profile and privacy has the same switch.
    static let togglePush = SampleAction(title: "Turn notifications off / on") {
        let allowed = await BeeAppieSDK.setPushNotificationsEnabled(!BeeAppieSDK.pushNotificationsEnabled)
        if !BeeAppieSDK.pushNotificationsEnabled { return "Notifications turned off" }
        return allowed ? "Notifications turned on" : "Notifications on, but the phone blocks them (\(BeeAppieSDK.pushPermission.rawValue))"
    }
}

struct PushPage: View {
    var body: some View {
        FeaturePage(.push) { context in
            ActionButtons(context, SampleActions.push, SampleActions.togglePush)
        }
    }
}
