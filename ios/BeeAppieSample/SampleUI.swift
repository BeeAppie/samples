import BeeAppie
import BeeAppieUI
import SwiftUI
import os

// Not part of BeeAppie: the sample's look and frame, shared by the home page and the feature pages (Features/).

/// What the sample did, newest first, for the Activity page and the system log (to check runs from the command line).
@MainActor
final class SampleLog: ObservableObject {
    static let shared = SampleLog()
    @Published private(set) var lines: [String] = []
    private let logger = Logger(subsystem: "com.beeappie.sample", category: "Sample")

    @discardableResult
    func add(_ message: String) -> String {
        guard !message.isEmpty else { return "" }
        logger.notice("\(message, privacy: .public)")
        let line = "\(Date().formatted(date: .omitted, time: .standard)) \(message)"
        lines.insert(line, at: 0)
        return line
    }
}

/// Who the user is and the remote config: the home page's status card and a few pages show them.
@MainActor
final class SampleState: ObservableObject {
    static let shared = SampleState()
    @Published var status = "Connecting…"
    @Published var config = BeeAppieSDK.config

    func refresh() {
        // No user until one is needed (consent, sign-in, chat…): not a connection problem by itself.
        guard let user = BeeAppieSDK.currentUser else {
            status = "No user yet: allow analytics, sign in or open a screen"
            return
        }
        let consent = BeeAppieSDK.consent
        func onOff(_ value: Bool) -> String { value ? "on" : "off" }
        status = "\(user.username) · \(user.isAnonymous ? "anonymous" : "signed in as \(user.identities.map(\.subject).joined(separator: ", "))")\n" +
            "Analytics \(onOff(consent.eventPermission)) · Sessions \(onOff(consent.sessionPermission)) · Crash reports \(onOff(consent.issuesPermission))"
    }
}

/// BeeAppie's colors, as on the website.
extension Color {
    static let honey = Color(red: 0xF5 / 255, green: 0xB3 / 255, blue: 0x01 / 255)
    static let ink = Color(red: 0x1F / 255, green: 0x1B / 255, blue: 0x16 / 255)
    static let muted = Color(red: 0x6E / 255, green: 0x67 / 255, blue: 0x58 / 255)
    static let cream = Color(red: 0xFA / 255, green: 0xF8 / 255, blue: 0xF3 / 255)
    static let sand = Color(red: 0xF3 / 255, green: 0xEF / 255, blue: 0xE6 / 255)
    static let cardBorder = Color(red: 0xEC / 255, green: 0xE6 / 255, blue: 0xD9 / 255)
    static let danger = Color(red: 0xB4 / 255, green: 0x23 / 255, blue: 0x18 / 255)
    static let dangerLight = Color(red: 0xFD / 255, green: 0xE2 / 255, blue: 0xE1 / 255)
}

/// Something the sample does with BeeAppie, returning what happened.
struct SampleAction {
    enum Kind { case primary, plain, danger }
    let title: String
    var kind = Kind.plain
    let run: @MainActor () async throws -> String
}

/// The sample's actions; each feature page adds its own (Features/).
enum SampleActions {}

extension BeeAppieDestination: @retroactive Identifiable {
    public var id: String { "\(self)" }
}

/// What a feature page's buttons use: run an action, show its result under the buttons (and in Activity), open a screen.
@MainActor
final class FeatureContext: ObservableObject {
    @Published private(set) var results: [String] = []
    @Published var screen: BeeAppieDestination?

    func log(_ message: String) {
        let line = SampleLog.shared.add(message)
        if !line.isEmpty { results.insert(line, at: 0) }
    }

    func run(_ action: SampleAction) {
        Task { await perform(action) }
    }

    func perform(_ action: SampleAction) async {
        do { log(try await action.run()) } catch { log("\(action.title) failed: \(error.localizedDescription)") }
        SampleState.shared.refresh()
    }
}

/// A feature's page: what it does, a card with its buttons, their results, and its code's file.
struct FeaturePage<Content: View>: View {
    let feature: Feature
    @StateObject private var context = FeatureContext()
    private let content: (FeatureContext) -> Content

    init(_ feature: Feature, @ViewBuilder content: @escaping (FeatureContext) -> Content) {
        self.feature = feature
        self.content = content
    }

    var body: some View {
        ScrollView {
            VStack(alignment: .leading, spacing: 16) {
                Text(feature.about).font(.footnote).foregroundStyle(Color.muted)
                SampleCard { content(context) }
                if !context.results.isEmpty {
                    SampleCard {
                        Text("Results").font(.subheadline.weight(.semibold)).foregroundStyle(Color.ink)
                        Text(context.results.joined(separator: "\n")).font(.caption).foregroundStyle(Color.ink)
                            .frame(maxWidth: .infinity, alignment: .leading)
                    }
                }
                if let file = feature.file {
                    Text("Code: BeeAppieSample/\(file)").font(.caption).foregroundStyle(Color.muted).padding(.horizontal, 4)
                }
            }
            .padding(16)
        }
        .background(Color.cream.ignoresSafeArea())
        .navigationTitle(feature.title)
        #if os(iOS)
        .navigationBarTitleDisplayMode(.inline)
        #endif
        .sheet(item: $context.screen) { destination in BeeAppieScreens(destination) { context.screen = nil } }
        // The screen goes into the trail sent with errors and crashes.
        .onAppear { BeeAppieSDK.screen(feature.title) }
    }
}

struct SampleCard<Content: View>: View {
    @ViewBuilder let content: Content

    var body: some View {
        VStack(alignment: .leading, spacing: 8) { content }
            .padding(16)
            .frame(maxWidth: .infinity, alignment: .leading)
            .background(Color.white, in: RoundedRectangle(cornerRadius: 12))
            .overlay(RoundedRectangle(cornerRadius: 12).stroke(Color.cardBorder))
    }
}

/// A full-width button in the sample's colors.
struct SampleButton: View {
    let title: String
    var kind = SampleAction.Kind.plain
    let action: () -> Void

    init(_ title: String, _ kind: SampleAction.Kind = .plain, action: @escaping () -> Void) {
        self.title = title
        self.kind = kind
        self.action = action
    }

    var body: some View {
        let (background, color): (Color, Color) = switch kind {
        case .primary: (.honey, .ink)
        case .plain: (.sand, .ink)
        case .danger: (.dangerLight, .danger)
        }
        Button(action: action) {
            Text(title).multilineTextAlignment(.center).frame(maxWidth: .infinity).padding(12)
                .foregroundStyle(color).background(background, in: RoundedRectangle(cornerRadius: 8))
        }
        .buttonStyle(.plain)
    }
}

/// A button per action: tapping one runs it and shows its result.
struct ActionButtons: View {
    let context: FeatureContext
    let actions: [SampleAction]

    init(_ context: FeatureContext, _ actions: SampleAction...) {
        self.context = context
        self.actions = actions
    }

    var body: some View {
        ForEach(actions, id: \.title) { action in SampleButton(action.title, action.kind) { context.run(action) } }
    }
}

/// Opens one of BeeAppie's ready-made screens (BeeAppieUI).
struct ScreenButton: View {
    let context: FeatureContext
    let title: String
    let destination: BeeAppieDestination
    var kind = SampleAction.Kind.plain

    init(_ context: FeatureContext, _ title: String, _ destination: BeeAppieDestination, kind: SampleAction.Kind = .plain) {
        self.context = context
        self.title = title
        self.destination = destination
        self.kind = kind
    }

    var body: some View {
        SampleButton(title, kind) { context.screen = destination }
    }
}

/// BeeAppie's logo, as on the website: a honey hexagon with three lines.
struct BeeAppieLogo: View {
    var body: some View {
        Canvas { context, size in
            context.scaleBy(x: size.width / 28, y: size.height / 28)
            var hexagon = Path()
            hexagon.addLines([CGPoint(x: 14, y: 1.5), CGPoint(x: 25, y: 7.75), CGPoint(x: 25, y: 20.25), CGPoint(x: 14, y: 26.5),
                              CGPoint(x: 3, y: 20.25), CGPoint(x: 3, y: 7.75)])
            hexagon.closeSubpath()
            context.fill(hexagon, with: .color(.honey))
            var lines = Path()
            for (x1, x2, y) in [(9.0, 19.0, 11.5), (9.0, 19.0, 15.0), (10.5, 17.5, 18.5)] {
                lines.move(to: CGPoint(x: x1, y: y))
                lines.addLine(to: CGPoint(x: x2, y: y))
            }
            context.stroke(lines, with: .color(.ink), style: StrokeStyle(lineWidth: 2.2, lineCap: .round))
        }
    }
}
