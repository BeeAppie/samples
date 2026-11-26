import BeeAppie
import SwiftUI

extension SampleActions {
    static let event = SampleAction(title: "Track an event", kind: .primary) {
        BeeAppieSDK.trackEvent("sample_button_tapped", properties: ["screen": "analytics"])
        return "Event queued: it is sent with the next batch"
    }
    static let error = SampleAction(title: "Report a handled error (with a trail)") {
        // Steps of your own join the trail of screens and events shown with the error in the dashboard.
        BeeAppieSDK.addBreadcrumb("Opened the checkout")
        BeeAppieSDK.addBreadcrumb("Tapped Pay")
        BeeAppieSDK.reportError(SampleError.somethingFailed(code: 42), properties: ["cart_items": "3"])
        return "Error reported, with a trail"
    }
    /// Not an error: a problem of your own, grouped by its type in the dashboard.
    static let issue = SampleAction(title: "Report a custom issue") {
        BeeAppieSDK.reportIssue(type: "PaymentDeclined", message: "The card was declined", stackTrace: nil, method: "Checkout.pay",
                                properties: ["code": "51"])
        return "Issue reported"
    }
    static let flush = SampleAction(title: "Send queued events and reports now") {
        await BeeAppieSDK.flush()
        return "Sent"
    }
}

struct AnalyticsPage: View {
    var body: some View {
        FeaturePage(.analytics) { context in
            ActionButtons(context, SampleActions.event, SampleActions.error, SampleActions.issue, SampleActions.flush)
            // Nothing to set up: BeeAppieSDK.start catches the crash, and it is sent when the app starts again.
            SampleButton("Crash with a nil", .danger) { Crashes.nilValue() }
            SampleButton("Crash with an exception", .danger) { Crashes.exception() }
            SampleButton("Freeze for 5 seconds (a hang, from MetricKit on a device)", .danger) { Crashes.hang() }
        }
    }
}

enum SampleError: Error {
    case somethingFailed(code: Int)
}

enum Crashes {
    static func nilValue() {
        let missing: String? = ProcessInfo.processInfo.environment["NOT_SET_\(UUID())"]
        _ = missing!.count
    }

    static func hang() {
        BeeAppieSDK.addBreadcrumb("About to block the main thread")
        Thread.sleep(forTimeInterval: 5)
    }

    static func exception() {
        NSException(name: .invalidArgumentException, reason: "Sample exception", userInfo: nil).raise()
    }

    #if os(macOS)
    /// An action AppKit sends, as for a menu item or a button: AppKit catches what it throws.
    @MainActor
    static func caughtByAppKit() {
        NSApplication.shared.sendAction(#selector(Thrower.fail), to: Thrower.shared, from: nil)
    }

    @MainActor final class Thrower: NSObject {
        static let shared = Thrower()
        @objc func fail() {
            NSException(name: .rangeException, reason: "Sample exception caught by AppKit", userInfo: nil).raise()
        }
    }
    #endif
}
