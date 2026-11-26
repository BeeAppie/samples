import BeeAppie
import SwiftUI

extension SampleActions {
    static let allowAll = SampleAction(title: "Allow analytics, sessions and crash reports") {
        await BeeAppieSDK.setConsent(.all)
        return "Analytics, sessions and crash reports allowed"
    }
    /// A ZIP of everything BeeAppie stores about the user, in the app's temporary folder: share it, or save it.
    static let export = SampleAction(title: "Download my data") {
        let file = try await BeeAppieSDK.exportUserData()
        let size = (try? FileManager.default.attributesOfItem(atPath: file.path)[.size] as? Int) ?? 0
        return "Your data: \(file.lastPathComponent) (\(size / 1024) KB)"
    }
    static let erase = SampleAction(title: "Erase my analytics (keep the account)") {
        try await BeeAppieSDK.client.deleteMyEvents()
        try await BeeAppieSDK.client.deleteMySessions()
        try await BeeAppieSDK.client.deleteMyIssues()
        return "Events, sessions and error reports erased; the account stays"
    }
    static let deleteUser = SampleAction(title: "Delete my data") {
        try await BeeAppieSDK.deleteUser()
        return "Deleted: continuing as a new anonymous user"
    }
}

struct PrivacyPage: View {
    @ObservedObject private var state = SampleState.shared
    @State private var confirmDelete = false

    var body: some View {
        FeaturePage(.privacy) { context in
            Text(state.status).font(.footnote).foregroundStyle(Color.ink)
            ScreenButton(context, "Ask for consent", .consent, kind: .primary)
            ActionButtons(context, SampleActions.allowAll)
            // The ready-made profile screen: name, photo, and the consent switches.
            ScreenButton(context, "Profile and privacy", .profile)
            ActionButtons(context, SampleActions.export, SampleActions.erase)
            SampleButton("Delete my data", .danger) { confirmDelete = true }
                .confirmationDialog("Everything BeeAppie stores about you is deleted, on the server and on this device.", isPresented: $confirmDelete,
                                    titleVisibility: .visible) {
                    Button("Delete my data", role: .destructive) { context.run(SampleActions.deleteUser) }
                }
        }
    }
}
