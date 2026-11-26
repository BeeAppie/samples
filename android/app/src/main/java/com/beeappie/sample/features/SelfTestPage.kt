package com.beeappie.sample.features

import androidx.compose.foundation.layout.ColumnScope
import androidx.compose.runtime.Composable
import com.beeappie.BeeAppie
import com.beeappie.Consent
import com.beeappie.FeedbackCategory
import com.beeappie.PollChoice
import com.beeappie.BeeAppieApiException
import com.beeappie.ErrorCodes
import com.beeappie.sample.SampleKey
import com.beeappie.sample.SampleSignIn
import androidx.compose.ui.platform.LocalContext
import com.beeappie.sample.FeatureContext
import com.beeappie.sample.SampleState
import kotlinx.serialization.json.JsonPrimitive
import kotlinx.serialization.json.buildJsonObject
import kotlinx.serialization.json.intOrNull
import kotlinx.serialization.json.put

@Composable
fun ColumnScope.SelfTestPage(context: FeatureContext) {
    val keyInUse = SampleKey.inUse(LocalContext.current)
    context.Primary("Run the self test") { keyInUse?.let { context.log("KEY  $it") }; tryEverything(context::log) }
    context.Plain("Check the connection to BeeAppie") { BeeAppie.client.getStatus().let { "BeeAppie ${it.version}, server clock ${it.serverTime}" } }
}

private const val ADD_CONTENT = "In the dashboard: your app's settings › Setup › \"Add the sample's content to Test\" (or create it yourself)."

/** A step that needs something set up first: said as SETUP, not counted as failed. */
private class SetupNeeded(message: String) : Exception(message)

/**
 * Each feature in turn, as an app would use it; a failure is logged and the rest still run. A step that needs something set
 * up in the dashboard first (the sample's content, the User data switch) says what, as SETUP, without failing.
 */
suspend fun tryEverything(log: (String) -> Unit): String {
    var failed = 0
    suspend fun step(name: String, action: suspend () -> Any?) {
        log(try {
            "OK   $name: ${action()}"
        } catch (e: kotlinx.coroutines.CancellationException) {
            throw e
        } catch (e: SetupNeeded) {
            "SETUP $name: ${e.message}"
        } catch (e: BeeAppieApiException) {
            if (e.code == ErrorCodes.NOT_FOUND) "SETUP $name: ${e.message} $ADD_CONTENT"
            else { failed++; "FAIL $name: $e" }
        } catch (e: Exception) {
            failed++
            "FAIL $name: $e"
        })
    }
    step("start") { BeeAppie.ensureStarted() }
    step("consent") { BeeAppie.setConsent(Consent(eventPermission = true, issuesPermission = true, sessionPermission = true)); BeeAppie.client.getConsent() }
    step("status") { BeeAppie.client.getStatus().version }
    step("screen + events") { BeeAppie.screen("Everything"); BeeAppie.trackEvent("everything_run", mapOf("sdk" to "android")); "tracked" }
    step("sign in") {
        if (!SampleSignIn.available) throw SetupNeeded(SampleSignIn.HOW_TO)
        BeeAppie.signIn(SampleSignIn.tokenFor("sample-player-1")).user.id
    }
    step("profile") { BeeAppie.client.updateMe("android-player", null).username }
    step("user properties") { BeeAppie.setUserProperties(mapOf("plan" to "gold", "level" to 7, "beta" to true)); "set" }
    step("user data") {
        // Needs a signed-in user and the app's "User data" switch; nothing here throws, so the result says whether it arrived.
        val launches = (BeeAppie.userData.get("settings", "sample")?.get("launches") as? JsonPrimitive)?.intOrNull ?: 0
        BeeAppie.userData.put("settings", "sample", buildJsonObject { put("theme", "dark"); put("launches", launches + 1) })
        val sent = BeeAppie.userData.refresh()
        if (!sent && BeeAppie.currentUser?.isAnonymous != false) throw SetupNeeded("user data is kept for signed-in users only (see sign in)")
        "launches ${launches + 1}, " + if (sent) "stored on BeeAppie"
        else "${BeeAppie.userData.pendingWrites} write(s) waiting (is User data on? A paid plan's switch, in the app's settings)"
    }
    step("entitlements") {
        val active = BeeAppie.refreshEntitlements().active
        if (active.isEmpty()) "none (grant \"premium\" to this user in the dashboard, then run again)"
        else "premium=${BeeAppie.hasEntitlement("premium")}, active: ${active.joinToString { it.key }}"
    }
    step("remote config") {
        val config = BeeAppie.refreshConfig()
        if (config.getString("welcome_message") == null) throw SetupNeeded("the app has no welcome_message value. $ADD_CONTENT")
        "${config.getString("welcome_message")} / max_lives=${config.getLong("max_lives")}"
    }
    step("game") { playGame() }
    step("rankings") { BeeAppie.client.getRankings().size.toString() + " rankings, top: " + BeeAppie.client.getTopEntries("high-score", 3).map { it.score } }
    step("achievements") {
        // Queued, then sent with their times: nothing may wait once BeeAppie answered.
        val achievements = BeeAppie.achievements
        achievements.unlock("first-score")
        check(achievements.refresh()) { "not sent: ${achievements.pendingWrites} waiting" }
        if (achievements.current.isEmpty()) throw SetupNeeded("the app has no achievements. $ADD_CONTENT")
        check(achievements.pendingWrites == 0) { "${achievements.pendingWrites} still waiting (consent mode?)" }
        check(achievements.isUnlocked("first-score")) { "first-score not unlocked in the copy" }
        achievements.current.joinToString { "${it.key}=${it.progress}${if (it.unlocked) " ✓" else ""}" }
    }
    step("polls") {
        val polls = BeeAppie.client.getPolls()
        if (polls.isEmpty()) throw SetupNeeded("the app has no open poll. $ADD_CONTENT")
        val poll = polls.firstOrNull { !it.hasVoted } ?: return@step "${polls.size} poll(s), all voted"
        BeeAppie.client.vote(poll.id, listOf(PollChoice(poll.options.first().id)))
        "voted in ${poll.title}: ${BeeAppie.client.getPollResults(poll.id).totalVotes} vote(s)"
    }
    step("communications") {
        val news = BeeAppie.client.getCommunications().firstOrNull() ?: throw SetupNeeded("the app has no announcement. $ADD_CONTENT")
        BeeAppie.client.markCommunicationViewed(news.id)
        BeeAppie.client.markCommunicationAcknowledged(news.id)
        news.title
    }
    step("feedback") { BeeAppie.client.submitFeedback(FeedbackCategory.Idea, "Feedback from the Android sample", rating = 5).id }
    step("chat") { runChat() }
    step("handled error") {
        BeeAppie.addBreadcrumb("About to parse a bad number")
        try { "12a".toInt() } catch (e: NumberFormatException) { BeeAppie.reportException(e, mapOf("where" to "everything")) }
        "reported"
    }
    step("custom issue") { BeeAppie.reportIssue("PaymentDeclined", "The card was declined", null, method = "Checkout.pay", properties = mapOf("code" to "51")); "reported" }
    step("export") { "${BeeAppie.exportUserData().length()} bytes" }
    step("flush") { BeeAppie.flush(); "sent" }
    SampleState.refresh()
    return if (failed == 0) "Everything OK" else "Everything: $failed failed"
}
