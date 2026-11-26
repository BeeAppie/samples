import BeeAppie
import SwiftUI

struct PollsPage: View {
    var body: some View {
        FeaturePage(.polls) { context in
            ScreenButton(context, "Polls", .polls, kind: .primary)
            ScreenButton(context, "Announcements", .communications)
        }
    }
}
