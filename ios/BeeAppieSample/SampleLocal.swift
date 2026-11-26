import Foundation

/// The sample reports to BeeAppie's production API with your app's own test key: pasted when the sample first opens, or
/// built in with `BEEAPPIE_APP_KEY=bak_test_…` (see SampleSetup.swift).
enum SampleLocal {
    nonisolated static let enabled = false

    /// No built-in key: the sample asks for your app's test key.
    nonisolated static var appKey: String? { nil }

    nonisolated static let appKeySource = ""

    /// Nil: the SDK's own API, production.
    nonisolated static var apiURL: URL? { nil }

    /// Signing in needs a token from your backend or a sign-in provider, which a sample can't make (see ``SampleSignIn``).
    static var signInAvailable: Bool { false }

    static func token(for player: String) throws -> String { throw SampleSetupNeeded(message: SampleSignIn.howTo) }
}
