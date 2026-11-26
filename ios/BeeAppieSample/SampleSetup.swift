import Foundation
import SwiftUI

/// Where the sample reports to: the production API and your app's own test key, pasted when the sample opens (``SampleKey``)
/// or built in: `xcodebuild … BEEAPPIE_APP_KEY=bak_test_…`.
enum SampleSetup {
    /// A local development build (SampleLocal.swift): never in the public samples.
    nonisolated static var local: Bool { SampleLocal.enabled }

    /// The app the sample reports to: the build's key, else the one pasted on this device. Nil until the developer gives one:
    /// the sample then asks for it.
    nonisolated static var appKey: String? {
        builtInAppKey ?? SampleKey.saved ?? SampleLocal.appKey
    }

    /// The key the build gave (`BEEAPPIE_APP_KEY`), which only a rebuild changes.
    nonisolated static var builtInAppKey: String? { setting("BeeAppieAppKey") }

    /// The API to use: the build's, else a local build's; nil leaves the SDK's own, production.
    nonisolated static var apiURL: URL? {
        setting("BeeAppieApiUrl").flatMap(URL.init(string:)) ?? SampleLocal.apiURL
    }

    nonisolated static func setting(_ key: String) -> String? {
        (Bundle.main.object(forInfoDictionaryKey: key) as? String).flatMap { $0.isEmpty ? nil : $0 }
    }
}

/// The app key the developer pastes when the sample first opens (from the dashboard: their app's settings › Setup › App keys), kept in
/// the sample's own settings on this device. The same texts in every sample.
enum SampleKey {
    static let title = "Connect the sample to your app"
    static let message = "Paste your app's test key. In the BeeAppie dashboard: your app's settings (the gear next to its name) › Setup › App keys. It is kept on this device only. Or build it in: BEEAPPIE_APP_KEY=bak_test_… in the target's build settings or on the xcodebuild line. "
        + "\"Add the sample's content to Test\" on the same page gives the sample its leaderboard, achievements and remote config."
    static let placeholder = "bak_test_…"

    private static let defaultsKey = "beeappie-sample-key"

    nonisolated static var saved: String? {
        UserDefaults.standard.string(forKey: defaultsKey).map { $0.trimmingCharacters(in: .whitespacesAndNewlines) }.flatMap { $0.isEmpty ? nil : $0 }
    }

    /// Why the text is not an app key, or nil when it is one.
    static func check(_ key: String) -> String? {
        let key = key.trimmingCharacters(in: .whitespacesAndNewlines)
        if key.isEmpty { return "Paste the key first." }
        if key.hasPrefix("sk_") || key.hasPrefix("bu_") {
            return "That is a secret server or upload key: never put it in an app. Paste the app's test key (bak_test_…)."
        }
        if !key.hasPrefix("bak_") || key.count < 12 || key.contains(where: \.isWhitespace) {
            return "That doesn't look like an app key. They start with bak_test_ (or bak_live_)."
        }
        return nil
    }

    /// Keeps the key on this device. Returns ``check(_:)``'s message, or nil when saved.
    static func save(_ key: String) -> String? {
        if let problem = check(key) { return problem }
        UserDefaults.standard.set(key.trimmingCharacters(in: .whitespacesAndNewlines), forKey: defaultsKey)
        return nil
    }

    /// The button that forgets a pasted key (``canChange``).
    static let change = "Use another key"
    /// After ``change``: BeeAppie started with the old key, so the new one needs the next launch.
    static let forgotten = "Key forgotten. Close the sample and open it again to paste another one."

    /// Which key the sample uses and where it came from, for the home page and the self test, e.g.
    /// "Test key bak_test_5fb5…5802 · pasted on this device". Nil before a key is given.
    nonisolated static var inUse: String? {
        guard let key = SampleSetup.appKey else { return nil }
        let kind = key.hasPrefix("bak_live_") ? "Live key" : "Test key"
        let source = SampleSetup.builtInAppKey != nil ? "built in (rebuild to change it)" : saved != nil ? "pasted on this device" : SampleLocal.appKeySource
        return "\(kind) \(short(key)) · \(source)"
    }

    /// Whether ``change`` applies: the key was pasted, not built in.
    nonisolated static var canChange: Bool { SampleSetup.builtInAppKey == nil && saved != nil }

    /// The start and end of a key, enough to match it with the dashboard's.
    nonisolated static func short(_ key: String) -> String {
        key.count > 21 ? "\(key.prefix(13))…\(key.suffix(4))" : key
    }

    /// Forgets the pasted key: the sample asks again at the next launch.
    static func forget() { UserDefaults.standard.removeObject(forKey: defaultsKey) }
}

/// Signing in, which needs a token only your backend or a sign-in provider (Apple, Google, Firebase…) can make. The samples
/// leave it out (https://beeappie.com/docs/sign-in shows how).
enum SampleSignIn {
    static let howTo = "Signing in needs a token from your backend or a sign-in provider (Apple, Google, Firebase…), which a sample can't make. "
        + "See https://beeappie.com/docs/sign-in."

    static var available: Bool { SampleLocal.signInAvailable }

    static func token(for player: String) throws -> String {
        guard available else { throw SampleSetupNeeded(message: howTo) }
        return try SampleLocal.token(for: player)
    }
}

/// A step that needs something set up first (the sample's content, sign-in): the self test says it as SETUP, not as a failure.
struct SampleSetupNeeded: Error, LocalizedError {
    let message: String
    var errorDescription: String? { message }

    static let addContent = "In the dashboard: your app's settings › Setup › \"Add the sample's content to Test\" (or create it yourself)."
}

/// Shown at the first launch without an app key: the developer pastes their app's test key, kept on the device.
struct KeyView: View {
    let connected: () -> Void
    @State private var key = ""
    @State private var problem: String?

    var body: some View {
        VStack(alignment: .leading, spacing: 16) {
            Text(SampleKey.title).font(.title2.bold()).foregroundStyle(Color.ink)
            Text(SampleKey.message).font(.subheadline).foregroundStyle(Color.muted)
            TextField(SampleKey.placeholder, text: $key)
                .textFieldStyle(.roundedBorder)
                .autocorrectionDisabled()
                #if os(iOS)
                .textInputAutocapitalization(.never)
                #endif
            SampleButton("Connect", .primary) {
                problem = SampleKey.save(key)
                if problem == nil { connected() }
            }
            if let problem { Text(problem).font(.subheadline).foregroundStyle(Color.danger) }
            Spacer()
        }
        .padding(24)
        .frame(maxWidth: .infinity, alignment: .leading)
        .background(Color.cream.ignoresSafeArea())
    }
}
