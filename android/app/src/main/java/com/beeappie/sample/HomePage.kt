package com.beeappie.sample

import androidx.compose.foundation.Image
import androidx.compose.foundation.ScrollState
import androidx.compose.foundation.background
import androidx.compose.foundation.clickable
import androidx.compose.foundation.layout.Arrangement
import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.Row
import androidx.compose.foundation.layout.fillMaxSize
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.height
import androidx.compose.foundation.layout.navigationBarsPadding
import androidx.compose.foundation.layout.padding
import androidx.compose.foundation.layout.size
import androidx.compose.foundation.layout.statusBarsPadding
import androidx.compose.foundation.layout.PaddingValues
import androidx.compose.foundation.verticalScroll
import androidx.compose.material3.Text
import androidx.compose.runtime.Composable
import androidx.compose.runtime.getValue
import androidx.compose.runtime.mutableStateOf
import androidx.compose.runtime.remember
import androidx.compose.runtime.setValue
import androidx.compose.ui.platform.LocalContext
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.res.painterResource
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import com.beeappie.ui.PromoBanner

/** Every feature, by group: the same groups, names and order in every BeeAppie sample. Each has its page in features/. */
enum class Feature(val group: String, val icon: String, val title: String, val line: String, val about: String, val file: String?) {
    Account("Users", "👤", "Account", "Sign in, link accounts, user properties",
        "Users start anonymous on each device. Sign in with the same player name on another device: both share scores, chats and votes.",
        "features/AccountPage.kt"),
    Privacy("Users", "🔒", "Privacy", "Consent, download or delete my data",
        "Nothing is collected until the user allows it. The profile screen lets them change their mind.", "features/PrivacyPage.kt"),
    UserData("Users", "💾", "User data", "Private settings and saves, synced",
        "Private JSON per user, kept on the device and synced, e.g. settings or saved games. Needs a signed-in user and the app's \"User data\" switch.",
        "features/UserDataPage.kt"),
    Analytics("Measure", "📈", "Analytics and errors", "Events, handled errors, crashes, freezes",
        "Events are sent together, every 30 seconds or when the app goes to the background. Screens and steps form the trail shown with each error.",
        "features/AnalyticsPage.kt"),
    RemoteConfig("Measure", "🎛️", "Remote config and entitlements", "Values, flags and unlocks from the dashboard",
        "Values and flags change from the dashboard without a new release. Entitlements unlock paid features: store purchases, or grants made in the dashboard.",
        "features/RemoteConfigPage.kt"),
    RemoteContent("Measure", "📰", "Remote content", "Lists your team edits in the dashboard",
        "Lists your team writes in the dashboard (Remote content) and the app downloads when it asks: everything the first time, then only what changed.",
        "features/RemoteContentPage.kt"),
    Leaderboards("Engage", "🏆", "Leaderboards and achievements", "Scores, rankings, unlocks",
        "Scores come from your app's code: this submits a random score to \"high-score\", unlocks \"First score\" and moves \"Five games\" along (all created by Setup › Add the sample's content to Test, in the dashboard).",
        "features/LeaderboardsPage.kt"),
    Polls("Engage", "🗳️", "Polls and announcements", "Votes and news from your team",
        "Ready-made screens for what your team posts in the dashboard: polls the users vote in, and news and announcements.", "features/PollsPage.kt"),
    Surveys("Engage", "⭐", "Feature surveys", "One question, inline or over the screen",
        "One question about a feature, set up in the dashboard (Surveys) and shown by key: inline here, or as a card over the screen. Each install is asked once (these two again a day later); a low answer with a comment arrives under Feedback.",
        "features/SurveysPage.kt"),
    Push("Engage", "🔔", "Push notifications", "Permission, opt-out, opening the right page",
        "Replies in support chat are pushed automatically; send your own from the dashboard. Needs the app's google-services.json for a token.",
        "features/PushPage.kt"),
    Promos("Engage", "📣", "Promos", "Your other apps: card, fullscreen, banner",
        "Your company's other apps, once their promo is approved in the dashboard (App › Promos). The card takes no space when there is nothing to show; a fullscreen shows at most every few minutes, never on the first launch.",
        "features/PromosPage.kt"),
    Support("Support", "💬", "Support and feedback", "Chat with your team, feedback, screenshots",
        "Ready-made support chat and feedback, or the client API under them: start a conversation with a message and a screenshot, rename it, close it.",
        "features/SupportPage.kt"),
    SelfTest("Tools", "🧪", "Self test", "Try every feature at once, check the connection",
        "Every feature without a screen, in turn: the results say which worked. Or just check that the app reaches BeeAppie.",
        "features/SelfTestPage.kt"),
    Activity("Tools", "📜", "Activity", "Everything the sample did this session",
        "Every result of this session, newest first, whichever page it came from.", null),
}

/** The home page: who the user is, then every feature by group. */
@Composable
fun HomePage(scroll: ScrollState, open: (Feature) -> Unit) {
    Column(Modifier.fillMaxSize().background(Cream)) {
        Column(
            // Clear of the status bar before scrolling, so scrolled content doesn't run under it.
            Modifier.weight(1f).statusBarsPadding().verticalScroll(scroll).padding(16.dp),
            verticalArrangement = Arrangement.spacedBy(12.dp),
        ) {
            Row(Modifier.padding(top = 8.dp, bottom = 4.dp), verticalAlignment = Alignment.CenterVertically) {
                // BeeAppie's logo, the app icon's foreground.
                Image(painterResource(R.drawable.beeappie_icon_foreground), null, Modifier.size(64.dp))
                Column {
                    Text("BeeAppie", fontSize = 22.sp, fontWeight = FontWeight.Bold, color = Ink)
                    Text("Android sample", fontSize = 13.sp, color = Muted)
                }
            }
            StatusCard()
            Feature.entries.groupBy { it.group }.forEach { (group, features) ->
                Text(group.uppercase(), fontSize = 13.sp, fontWeight = FontWeight.SemiBold, color = Muted, modifier = Modifier.padding(start = 4.dp, top = 8.dp))
                SampleCard(padding = PaddingValues(0.dp)) {
                    features.forEachIndexed { index, feature ->
                        if (index > 0) Row(Modifier.fillMaxWidth().padding(start = 60.dp).height(1.dp).background(CardBorder)) {}
                        FeatureRow(feature) { open(feature) }
                    }
                }
            }
        }
        // A banner at the bottom, as where an ad banner would go.
        PromoBanner(Modifier.navigationBarsPadding())
    }
}

@Composable
private fun StatusCard() = SampleCard {
    val config = SampleState.config
    // Remote config: values the dashboard changes without a new release.
    config?.let { Text(it.getString("welcome_message", "Welcome!") ?: "", fontSize = 16.sp, fontWeight = FontWeight.SemiBold, color = Ink) }
    Text(SampleState.status, fontSize = 13.sp, color = Muted)
    // The app's status, set in the dashboard (App status).
    config?.status?.let { appStatus ->
        val message = when {
            !appStatus.maintenanceMessage.isNullOrEmpty() -> "Maintenance: ${appStatus.maintenanceMessage}"
            appStatus.updateRequired -> "Please update to version ${appStatus.minimumVersion} to keep using the app."
            appStatus.updateAvailable -> "Version ${appStatus.latestVersion} is available."
            else -> null
        }
        message?.let { Banner(it, Color(0xFFFFF4D6), Color(0xFF5C3D00)) }
    }
    // Suspended from the dashboard (Users): nothing works for the user until it ends, so the app says why.
    SampleState.suspension?.let { Banner(it, DangerLight, Color(0xFF7A1A14)) }
    // Which app key the sample uses, in case you don't remember; a pasted one can be swapped.
    val context = LocalContext.current
    var keyForgotten by remember { mutableStateOf(false) }
    Text(if (keyForgotten) SampleKey.FORGOTTEN else SampleKey.inUse(context).orEmpty(), fontSize = 12.sp, color = Muted)
    if (!keyForgotten && SampleKey.canChange(context)) {
        Tap(SampleKey.CHANGE, Sand, Ink) {
            SampleKey.forget(context)
            keyForgotten = true
        }
    }
}

@Composable
private fun FeatureRow(feature: Feature, onClick: () -> Unit) {
    Row(
        Modifier.fillMaxWidth().clickable(onClick = onClick).padding(horizontal = 12.dp, vertical = 10.dp),
        verticalAlignment = Alignment.CenterVertically,
        horizontalArrangement = Arrangement.spacedBy(12.dp),
    ) {
        FeatureIcon(feature.icon)
        Column(Modifier.weight(1f)) {
            Text(feature.title, fontSize = 15.sp, lineHeight = 20.sp, fontWeight = FontWeight.SemiBold, color = Ink)
            Text(feature.line, fontSize = 12.sp, lineHeight = 16.sp, color = Muted)
        }
        Text("›", fontSize = 22.sp, color = Muted)
    }
}
