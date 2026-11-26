import BeeAppie
import BeeAppieUI
import SwiftUI

/// Every feature, by group: the same groups, names and order in every BeeAppie sample. Each has its page in Features/.
enum Feature: String, CaseIterable, Identifiable {
    case account, privacy, userData, analytics, remoteConfig, remoteContent, leaderboards, polls, surveys, push, promos, support, selfTest, activity

    var id: String { rawValue }

    var group: String {
        switch self {
        case .account, .privacy, .userData: "Users"
        case .analytics, .remoteConfig, .remoteContent: "Measure"
        case .leaderboards, .polls, .surveys, .push, .promos: "Engage"
        case .support: "Support"
        case .selfTest, .activity: "Tools"
        }
    }

    var icon: String {
        switch self {
        case .account: "👤"
        case .privacy: "🔒"
        case .userData: "💾"
        case .analytics: "📈"
        case .remoteConfig: "🎛️"
        case .remoteContent: "📰"
        case .leaderboards: "🏆"
        case .polls: "🗳️"
        case .surveys: "⭐"
        case .push: "🔔"
        case .promos: "📣"
        case .support: "💬"
        case .selfTest: "🧪"
        case .activity: "📜"
        }
    }

    var title: String {
        switch self {
        case .account: "Account"
        case .privacy: "Privacy"
        case .userData: "User data"
        case .analytics: "Analytics and errors"
        case .remoteConfig: "Remote config and entitlements"
        case .remoteContent: "Remote content"
        case .leaderboards: "Leaderboards and achievements"
        case .polls: "Polls and announcements"
        case .surveys: "Feature surveys"
        case .push: "Push notifications"
        case .promos: "Promos"
        case .support: "Support and feedback"
        case .selfTest: "Self test"
        case .activity: "Activity"
        }
    }

    /// The line under the title on the home page.
    var line: String {
        switch self {
        case .account: "Sign in, link accounts, user properties"
        case .privacy: "Consent, download or delete my data"
        case .userData: "Private settings and saves, synced"
        case .analytics: "Events, handled errors, crashes, freezes"
        case .remoteConfig: "Values, flags and unlocks from the dashboard"
        case .remoteContent: "Lists your team edits in the dashboard"
        case .leaderboards: "Scores, rankings, unlocks"
        case .polls: "Votes and news from your team"
        case .surveys: "One question, inline or over the screen"
        case .push: "Permission, opt-out, opening the right page"
        case .promos: "Your other apps: card, fullscreen, banner"
        case .support: "Chat with your team, feedback"
        case .selfTest: "Try every feature at once, check the connection"
        case .activity: "Everything the sample did this session"
        }
    }

    /// What the feature does, at the top of its page.
    var about: String {
        switch self {
        case .account: "Users start anonymous on each device. Sign in with the same player name on another device: both share scores, chats and votes."
        case .privacy: "Nothing is collected until the user allows it. The profile screen lets them change their mind."
        case .userData: "Private JSON per user, kept on the device and synced, e.g. settings or saved games. Needs a signed-in user and the app's \"User data\" switch."
        case .analytics: "Events are sent together, every 30 seconds or when the app goes to the background. Screens and steps form the trail shown with each error. A crash is sent on the next launch; run without the debugger."
        case .remoteConfig: "Values and flags change from the dashboard without a new release. Entitlements unlock paid features: store purchases, or grants made in the dashboard."
        case .remoteContent: "Lists your team writes in the dashboard (Remote content) and the app downloads when it asks: everything the first time, then only what changed."
        case .leaderboards: "Scores come from your app's code: this submits a random score to \"high-score\", unlocks \"First score\" and moves \"Five games\" along (all created by Setup › Add the sample's content to Test, in the dashboard)."
        case .polls: "Ready-made screens for what your team posts in the dashboard: polls the users vote in, and news and announcements."
        case .surveys: "One question about a feature, set up in the dashboard (Surveys) and shown by key: inline here, or as a card over the screen. Each install is asked once (these two again a day later); a low answer with a comment arrives under Feedback."
        case .push: "Replies in support chat are pushed automatically; send your own from the dashboard. Needs the Push Notifications capability and an APNs key in the dashboard."
        case .promos: "Your company's other apps, once their promo is approved in the dashboard (App › Promos). The card takes no space when there is nothing to show; a fullscreen shows at most every few minutes, never on the first launch."
        case .support: "Ready-made support chat and feedback, or the client API under them: start a conversation with a message, rename it, close it."
        case .selfTest: "Every feature without a screen, in turn: the results say which worked. Or just check that the app reaches BeeAppie."
        case .activity: "Every result of this session, newest first, whichever page it came from."
        }
    }

    /// The page's file, under BeeAppieSample/.
    var file: String? {
        // account → Features/AccountPage.swift
        self == .activity ? nil : "Features/\(rawValue.prefix(1).uppercased())\(rawValue.dropFirst())Page.swift"
    }

    @MainActor @ViewBuilder
    var page: some View {
        switch self {
        case .account: AccountPage()
        case .privacy: PrivacyPage()
        case .userData: UserDataPage()
        case .analytics: AnalyticsPage()
        case .remoteConfig: RemoteConfigPage()
        case .remoteContent: RemoteContentPage()
        case .leaderboards: LeaderboardsPage()
        case .polls: PollsPage()
        case .surveys: SurveysPage()
        case .push: PushPage()
        case .promos: PromosPage()
        case .support: SupportPage()
        case .selfTest: SelfTestPage()
        case .activity: ActivityPage()
        }
    }
}

/// The home page: who the user is, then every feature by group.
struct ContentView: View {
    @ObservedObject private var state = SampleState.shared
    /// A screen the launch arguments ask for (below).
    @State private var screen: BeeAppieDestination?
    /// With `-screenshots`, the screen fills the window instead of a sheet over the sample.
    @State private var coverScreen: BeeAppieDestination?
    /// The open feature page; `-feature <name>` (e.g. account, userData) opens one at launch.
    @State private var selection: Feature?
    /// "Use another key" was tapped: the next launch asks for a key.
    @State private var keyForgotten = false

    var body: some View {
        NavigationView {
            home
        }
        #if os(iOS)
        .navigationViewStyle(.stack)
        #endif
        .tint(.ink)
        .environment(\.colorScheme, .light)
        .sheet(item: $screen) { destination in BeeAppieScreens(destination) { screen = nil } }
        #if os(iOS)
        .fullScreenCover(item: $coverScreen) { destination in BeeAppieScreens(destination) { coverScreen = nil } }
        #endif
        .onAppear {
            BeeAppieSDK.onUserChanged = { _ in state.refresh() }
            BeeAppieSDK.onSuspended = { _ in state.refresh() }
            // New values arrive at start, when the user changes and when the app returns to the foreground.
            BeeAppieSDK.onConfigChanged = { state.config = $0 }
        }
        .task {
            _ = await BeeAppieSDK.ensureStarted()
            state.config = BeeAppieSDK.config
            state.refresh()
            await runLaunchArguments()
        }
    }

    private var home: some View {
        ScrollView {
            VStack(alignment: .leading, spacing: 12) {
                header
                statusCard
                ForEach(groups, id: \.0) { group, features in
                    Text(group.uppercased()).font(.footnote.weight(.semibold)).foregroundStyle(Color.muted).padding(.leading, 4).padding(.top, 8)
                    VStack(spacing: 0) {
                        ForEach(Array(features.enumerated()), id: \.element) { index, feature in
                            if index > 0 { Rectangle().fill(Color.cardBorder).frame(height: 1).padding(.leading, 60) }
                            NavigationLink(destination: feature.page, tag: feature, selection: $selection) { row(feature) }.buttonStyle(.plain)
                        }
                    }
                    .background(Color.white, in: RoundedRectangle(cornerRadius: 12))
                    .overlay(RoundedRectangle(cornerRadius: 12).stroke(Color.cardBorder))
                }
            }
            .padding(16)
        }
        .background(Color.cream.ignoresSafeArea())
        // A banner at the bottom, as where an ad banner would go.
        .safeAreaInset(edge: .bottom, spacing: 0) { PromoBanner().background(Color.white.ignoresSafeArea()) }
        .navigationTitle("BeeAppie")
        #if os(iOS)
        .navigationBarHidden(true)
        #endif
        // The screen goes into the trail sent with errors and crashes.
        .onAppear { BeeAppieSDK.screen("Home") }
    }

    private var groups: [(String, [Feature])] {
        var result: [(String, [Feature])] = []
        for feature in Feature.allCases {
            if result.last?.0 == feature.group { result[result.count - 1].1.append(feature) } else { result.append((feature.group, [feature])) }
        }
        return result
    }

    private var header: some View {
        HStack(spacing: 12) {
            BeeAppieLogo().frame(width: 40, height: 40)
            VStack(alignment: .leading) {
                Text("BeeAppie").font(.title2.bold()).foregroundStyle(Color.ink)
                Text("iOS sample (Swift)").font(.footnote).foregroundStyle(Color.muted)
            }
            Spacer()
        }
        .padding(.top, 8)
        .padding(.bottom, 4)
    }

    private var statusCard: some View {
        SampleCard {
            // Remote config: values the dashboard changes without a new release.
            Text(state.config.string("welcome_message", default: "Welcome!") ?? "").font(.headline).foregroundStyle(Color.ink)
            Text(state.status).font(.footnote).foregroundStyle(Color.muted)
            // The app's status, set in the dashboard (App status).
            if let message = appStatus { banner(message, Color(red: 1, green: 0.96, blue: 0.84), Color(red: 0.36, green: 0.24, blue: 0)) }
            // Suspended from the dashboard (Users): nothing works for the user until it ends, so the app says why.
            if let suspension = BeeAppieSDK.suspension {
                banner((suspension.until.map { "Suspended until \($0.formatted())." } ?? "Banned.") + (suspension.reason.map { " \($0)" } ?? ""),
                       .dangerLight, Color(red: 0.48, green: 0.1, blue: 0.08))
            }
            // Which app key the sample uses, in case you don't remember; a pasted one can be swapped.
            Text(keyForgotten ? SampleKey.forgotten : SampleKey.inUse ?? "").font(.caption).foregroundStyle(Color.muted)
            if SampleKey.canChange && !keyForgotten {
                SampleButton(SampleKey.change) {
                    SampleKey.forget()
                    keyForgotten = true
                }
            }
        }
    }

    private func row(_ feature: Feature) -> some View {
        HStack(spacing: 12) {
            Text(feature.icon).font(.system(size: 18)).frame(width: 36, height: 36).background(Color.sand, in: RoundedRectangle(cornerRadius: 8))
            VStack(alignment: .leading, spacing: 2) {
                Text(feature.title).font(.subheadline.weight(.semibold)).foregroundStyle(Color.ink)
                Text(feature.line).font(.caption).foregroundStyle(Color.muted)
            }
            Spacer()
            Text("›").font(.title2).foregroundStyle(Color.muted)
        }
        .padding(.horizontal, 12)
        .padding(.vertical, 10)
        .contentShape(Rectangle())
    }

    private var appStatus: String? {
        let status = state.config.status
        if let maintenance = status.maintenanceMessage, !maintenance.isEmpty { return "Maintenance: \(maintenance)" }
        if status.updateRequired { return "Please update to version \(status.minimumVersion ?? "-") to keep using the app." }
        if status.updateAvailable { return "Version \(status.latestVersion ?? "-") is available." }
        return nil
    }

    private func banner(_ text: String, _ background: Color, _ color: Color) -> some View {
        Text(text).foregroundStyle(color).padding(12).frame(maxWidth: .infinity, alignment: .leading)
            .background(background, in: RoundedRectangle(cornerRadius: 8))
    }

    /// Runs an action outside a page (launch arguments): its result goes to the Activity page and the system log.
    private func perform(_ action: SampleAction) async {
        do { SampleLog.shared.add(try await action.run()) } catch { SampleLog.shared.add("\(action.title) failed: \(error.localizedDescription)") }
        state.refresh()
    }

    /// `-selfTest` runs the self test; `-crash nil|exception|hang` crashes (or hangs) once started;
    /// `-caught` (macOS) throws an exception AppKit catches, so the app carries on.
    private func runLaunchArguments() async {
        let arguments = ProcessInfo.processInfo.arguments
        let log = SampleLog.shared
        if let index = arguments.firstIndex(of: "-feature"), index + 1 < arguments.count { selection = Feature(rawValue: arguments[index + 1]) }
        // `-signInAs <id>` signs in first as that user (local development builds only).
        if let index = arguments.firstIndex(of: "-signInAs"), index + 1 < arguments.count {
            _ = await BeeAppieSDK.ensureStarted()
            do {
                _ = try await BeeAppieSDK.signIn(idToken: SampleSignIn.token(for: arguments[index + 1]))
            } catch {
                log.add("Sign in as \(arguments[index + 1]) failed: \(error.localizedDescription)")
            }
        }
        // `-screen support|feedback|rankings|achievements|polls|communications|profile|consent` opens one of BeeAppie's screens;
        // `chat`, `leaderboard` and `poll` open the first conversation, leaderboard or open poll itself.
        if let index = arguments.firstIndex(of: "-screen"), index + 1 < arguments.count {
            let all: [String: BeeAppieDestination] = ["support": .support, "feedback": .feedback, "rankings": .rankings, "polls": .polls,
                                                      "communications": .communications, "profile": .profile,
                                                      "achievements": .achievements, "consent": .consent]
            _ = await BeeAppieSDK.ensureStarted()
            if arguments[index + 1] == "chat", let first = try? await BeeAppieSDK.client.getConversations().first {
                // `-say "text"` writes a message first, e.g. to see how a long one wraps.
                if let say = arguments.firstIndex(of: "-say"), say + 1 < arguments.count {
                    _ = try? await BeeAppieSDK.client.sendMessage(conversationId: first.id, text: arguments[say + 1])
                }
                screen = .conversation(first.id)
            } else if arguments[index + 1] == "leaderboard", let first = try? await BeeAppieSDK.client.getRankings().first {
                // The first leaderboard itself, rather than the list.
                screen = .leaderboard(first.id)
            } else if arguments[index + 1] == "poll", let polls = try? await BeeAppieSDK.client.getPolls(), let first = polls.first(where: { !$0.hasVoted }) ?? polls.first {
                // A poll to vote in, rather than the list.
                screen = .poll(first.id)
            } else {
                screen = all[arguments[index + 1]]
            }
            if arguments.contains("-screenshots") {
                (coverScreen, screen) = (screen, nil)
            }
        }
        // `-tips` gets the "tips" remote content once started (`-tipsRefresh` checks even if checked lately).
        if arguments.contains("-tips") { await perform(SampleActions.tips) }
        if arguments.contains("-tipsRefresh") { await perform(SampleActions.tipsRefresh) }
        // `-game <n>` plays n games ("Submit a random score"), a few seconds apart: achievements also offline.
        if let index = arguments.firstIndex(of: "-game"), index + 1 < arguments.count, let games = Int(arguments[index + 1]) {
            for game in 0..<games {
                if game > 0 { try? await Task.sleep(nanoseconds: 4_000_000_000) }
                await perform(SampleActions.score)
            }
        }
        if arguments.contains("-selfTest") { await SampleActions.runSelfTest { log.add($0) } }
        #if os(macOS)
        if arguments.contains("-caught") {
            _ = await BeeAppieSDK.ensureStarted()
            Crashes.caughtByAppKit()
            try? await Task.sleep(nanoseconds: 3_000_000_000)
            log.add("Still running after an exception AppKit caught")
        }
        #endif
        if let index = arguments.firstIndex(of: "-crash"), index + 1 < arguments.count {
            _ = await BeeAppieSDK.ensureStarted()
            BeeAppieSDK.addBreadcrumb("About to crash on purpose")
            try? await Task.sleep(nanoseconds: 500_000_000) // the trail is saved in the background
            switch arguments[index + 1] {
            case "exception": Crashes.exception()
            case "hang": Crashes.hang()
            default: Crashes.nilValue()
            }
        }
    }
}

/// Every result of this session, whichever page it came from.
struct ActivityPage: View {
    @ObservedObject private var log = SampleLog.shared

    var body: some View {
        ScrollView {
            VStack(alignment: .leading, spacing: 16) {
                Text(Feature.activity.about).font(.footnote).foregroundStyle(Color.muted)
                SampleCard {
                    Text(log.lines.isEmpty ? "Nothing yet: what the feature pages do shows up here." : log.lines.joined(separator: "\n"))
                        .font(.caption.monospaced()).foregroundStyle(Color.ink).frame(maxWidth: .infinity, alignment: .leading)
                }
            }
            .padding(16)
        }
        .background(Color.cream.ignoresSafeArea())
        .navigationTitle(Feature.activity.title)
        #if os(iOS)
        .navigationBarTitleDisplayMode(.inline)
        #endif
    }
}
