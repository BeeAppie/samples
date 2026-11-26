package com.beeappie.sample.features

import android.app.Activity
import androidx.compose.foundation.layout.ColumnScope
import androidx.compose.runtime.Composable
import com.beeappie.BeeAppie
import com.beeappie.sample.FeatureContext

@Composable
fun ColumnScope.AnalyticsPage(context: FeatureContext) {
    context.Primary("Track an event") {
        BeeAppie.trackEvent("sample_button_tapped", mapOf("screen" to "analytics"))
        "Event queued: it is sent with the next batch"
    }
    context.Plain("Report a handled error (with a trail)") {
        // Steps of your own join the trail of screens and events shown with the error in the dashboard.
        BeeAppie.addBreadcrumb("Opened the checkout")
        BeeAppie.addBreadcrumb("Tapped Pay")
        try {
            divide(1, 0)
        } catch (e: ArithmeticException) {
            BeeAppie.reportException(e, mapOf("cart_items" to "3"))
        }
        "Error reported, with a trail"
    }
    // Not an exception: a problem of your own, grouped by its type in the dashboard.
    context.Plain("Report a custom issue") {
        BeeAppie.reportIssue("PaymentDeclined", "The card was declined", null, method = "Checkout.pay", properties = mapOf("code" to "51"))
        "Issue reported"
    }
    context.Plain("Send queued events and reports now") { BeeAppie.flush(); "Sent" }
    // Nothing to set up: BeeAppie.start catches the crash, and it is sent when the app starts again.
    context.Destructive("Crash the app (sent on next launch)") { throw IllegalStateException("Sample crash from the BeeAppie Android sample") }
    context.Destructive("Freeze the app (ANR)") { freeze() }
    context.Destructive("Crash in native code") { crashNatively(context.activity) }
}

/** Blocks the main thread; touch the screen and Android reports the app as not responding. */
fun freeze() {
    BeeAppie.addBreadcrumb("About to freeze the main thread")
    Thread.sleep(60_000)
}

/** SIGSEGV without an NDK build: the system records it as a native crash, with a tombstone. */
fun crashNatively(activity: Activity) {
    BeeAppie.addBreadcrumb("About to crash in native code")
    // Give the trail a moment to reach the disk, as a real app's earlier steps would have.
    activity.window.decorView.postDelayed({ android.os.Process.sendSignal(android.os.Process.myPid(), 11) }, 500)
}

fun divide(a: Int, b: Int) = a / b
