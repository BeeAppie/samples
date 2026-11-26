import BeeAppie
import BeeAppiePush
import SwiftUI

@main
struct BeeAppieSampleApp: App {
    /// False until the developer pastes their app's test key (when none is built in with BEEAPPIE_APP_KEY).
    @State private var started = SampleSetup.appKey != nil

    init() {
        // Your app's test key: built in, or pasted when the sample first opens (KeyView).
        if let appKey = SampleSetup.appKey { Self.startBeeAppie(appKey) }
    }

    static func startBeeAppie(_ appKey: String) {
        // That is the whole integration: the user, sessions and crash capture start automatically.
        BeeAppieSDK.start(appKey: appKey) {
            // Nil in the public samples: the SDK's own API, production.
            if let api = SampleSetup.apiURL { $0.baseURL = api }
        }
        BeeAppiePush.start { $0.askForPermissionAtStartup = false }
        BeeAppieSDK.onPushOpened = { push in
            SampleLog.shared.add("Push opened: conversation \(push.conversationId ?? "-"), data \(push.data)")
        }
        BeeAppieSDK.onUserChanged = { user in SampleLog.shared.add("User changed: \(user.id)") }
    }

    var body: some Scene {
        WindowGroup {
            if started {
                ContentView()
            } else {
                KeyView {
                    Self.startBeeAppie(SampleKey.saved!)
                    started = true
                }
            }
        }
    }
}
