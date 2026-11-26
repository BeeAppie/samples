package com.beeappie.sample

import android.os.Bundle
import androidx.activity.ComponentActivity
import androidx.activity.compose.BackHandler
import androidx.activity.compose.setContent
import androidx.activity.enableEdgeToEdge
import androidx.compose.foundation.background
import androidx.compose.foundation.layout.Arrangement
import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.ColumnScope
import androidx.compose.foundation.layout.fillMaxSize
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.padding
import androidx.compose.foundation.layout.statusBarsPadding
import androidx.compose.material3.OutlinedTextField
import androidx.compose.ui.Modifier
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.unit.dp
import androidx.compose.foundation.rememberScrollState
import androidx.compose.material3.Text
import androidx.compose.runtime.Composable
import androidx.compose.runtime.LaunchedEffect
import androidx.compose.runtime.getValue
import androidx.compose.runtime.remember
import androidx.compose.runtime.saveable.rememberSaveable
import androidx.compose.runtime.mutableStateOf
import androidx.compose.runtime.setValue
import androidx.compose.ui.text.font.FontFamily
import androidx.compose.ui.unit.sp
import com.beeappie.BeeAppie
import com.beeappie.Consent
import com.beeappie.sample.features.AccountPage
import com.beeappie.sample.features.AnalyticsPage
import com.beeappie.sample.features.LeaderboardsPage
import com.beeappie.sample.features.PollsPage
import com.beeappie.sample.features.PrivacyPage
import com.beeappie.sample.features.PromosPage
import com.beeappie.sample.features.PushPage
import com.beeappie.sample.features.RemoteConfigPage
import com.beeappie.sample.features.RemoteContentPage
import com.beeappie.sample.features.SelfTestPage
import com.beeappie.sample.features.SupportPage
import com.beeappie.sample.features.SurveysPage
import com.beeappie.sample.features.UserDataPage
import com.beeappie.sample.features.crashNatively
import com.beeappie.sample.features.divide
import com.beeappie.sample.features.freeze
import com.beeappie.sample.features.playGame
import com.beeappie.sample.features.runChat
import com.beeappie.sample.features.tipsText
import com.beeappie.sample.features.tryEverything
import com.beeappie.ui.BeeAppieDestination
import com.beeappie.ui.BeeAppieUI
import kotlinx.coroutines.CoroutineScope
import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.SupervisorJob
import kotlinx.coroutines.cancel
import kotlinx.coroutines.launch

/** The home page with every feature by group; each feature opens its page (features/). */
class MainActivity : ComponentActivity() {
    private val scope = CoroutineScope(SupervisorJob() + Dispatchers.Main)

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        enableEdgeToEdge()
        // No app key yet (none built in with -PbeeappieAppKey): the developer pastes their test key first.
        if (SampleSettings.appKey(this) == null) {
            setContent { SampleTheme { KeyScreen() } }
            return
        }
        BeeAppie.onUserChanged = { runOnUiThread { SampleState.refresh() } }
        BeeAppie.onSuspended = { runOnUiThread { SampleState.refresh() } }
        // New values arrive at start, when the user changes and when the app returns to the foreground.
        BeeAppie.onConfigChanged = { runOnUiThread { SampleState.config = it } }
        setContent { SampleTheme { Sample() } }
        scope.launch {
            BeeAppie.ensureStarted()
            SampleState.refresh()
            SampleState.config = BeeAppie.config
        }

        // For automated runs: `adb shell am start -n com.beeappie.sample/.MainActivity --ez demo true` (or `--ez crash true`).
        if (intent.getBooleanExtra("demo", false)) scope.launch { runDemo() }
        // `--ez all true`: every feature without a screen, one line each in logcat (tag BeeAppieSample).
        if (intent.getBooleanExtra("all", false)) scope.launch { SampleLog.add(tryEverything { SampleLog.add(it) }) }
        if (intent.getBooleanExtra("chat", false)) scope.launch { SampleLog.add(runChat()) }
        if (intent.getBooleanExtra("game", false)) scope.launch { SampleLog.add(playGame()) }
        if (intent.getBooleanExtra("fullscreen", false)) scope.launch { SampleLog.add("Fullscreen promo shown: ${BeeAppieUI.showFullscreenPromo(this@MainActivity)}") }
        if (intent.getBooleanExtra("crash", false))
            window.decorView.postDelayed({ throw IllegalStateException("Sample crash from the BeeAppie Android sample") }, 1500)
        // `--es screen support` (or feedback, rankings, achievements, polls, news, profile, consent) opens a ready-made screen;
        // `chat`, `leaderboard` and `poll` open the first conversation, leaderboard or open poll itself. `--es signInAs <id>`
        // signs in first as that user (local development builds only).
        intent.getStringExtra("screen")?.let { name -> scope.launch { openScreen(name, intent.getStringExtra("signInAs")) } }
        // `--ez tips true` gets the "tips" remote content once started (`--ez tipsRefresh true` checks even if checked lately).
        if (intent.getBooleanExtra("tips", false) || intent.getBooleanExtra("tipsRefresh", false))
            scope.launch { SampleLog.add(tipsText(forceRefresh = intent.getBooleanExtra("tipsRefresh", false))) }
        if (intent.getBooleanExtra("hang", false)) window.decorView.postDelayed({ freeze() }, 1500)
        if (intent.getBooleanExtra("nativecrash", false)) window.decorView.postDelayed({ crashNatively(this) }, 1500)
    }

    /** Shown at the first launch without an app key: the developer pastes their app's test key, kept on the device. */
    @Composable
    private fun KeyScreen() {
        var key by rememberSaveable { mutableStateOf("") }
        var problem by remember { mutableStateOf<String?>(null) }
        Column(Modifier.fillMaxSize().background(Cream).statusBarsPadding().padding(24.dp), verticalArrangement = Arrangement.spacedBy(16.dp)) {
            Text(SampleKey.TITLE, color = Ink, fontSize = 22.sp, fontWeight = FontWeight.Bold)
            Text(SampleKey.MESSAGE, color = Muted, fontSize = 14.sp)
            OutlinedTextField(key, { key = it }, Modifier.fillMaxWidth(), placeholder = { Text(SampleKey.PLACEHOLDER) }, singleLine = true)
            Tap("Connect", Honey, Ink) {
                problem = SampleKey.save(this@MainActivity, key)
                if (problem == null) {
                    // Started now with the key; recreated, the activity shows the sample.
                    (application as SampleApp).startBeeAppie(SampleKey.saved(this@MainActivity)!!)
                    recreate()
                }
            }
            problem?.let { Text(it, color = Danger, fontSize = 14.sp) }
        }
    }

    @Composable
    private fun Sample() {
        // The open page, kept when the phone rotates; back returns to the list, where it was scrolled to.
        var open by rememberSaveable { mutableStateOf<String?>(null) }
        val homeScroll = rememberScrollState()
        val feature = open?.let { Feature.valueOf(it) }
        if (feature == null) {
            // The screen goes into the trail sent with errors and crashes.
            LaunchedEffect(Unit) { BeeAppie.screen("Home") }
            HomePage(homeScroll) { open = it.name }
        } else {
            BackHandler { open = null }
            LaunchedEffect(feature) { BeeAppie.screen(feature.title) }
            val context = remember(feature) { FeatureContext(this, scope) }
            FeaturePage(feature, context, onBack = { open = null }) { FeatureContent(feature, context) }
        }
    }

    @Composable
    private fun ColumnScope.FeatureContent(feature: Feature, context: FeatureContext) = when (feature) {
        Feature.Account -> AccountPage(context)
        Feature.Privacy -> PrivacyPage(context)
        Feature.UserData -> UserDataPage(context)
        Feature.Analytics -> AnalyticsPage(context)
        Feature.RemoteConfig -> RemoteConfigPage(context)
        Feature.RemoteContent -> RemoteContentPage(context)
        Feature.Leaderboards -> LeaderboardsPage(context)
        Feature.Polls -> PollsPage(context)
        Feature.Surveys -> SurveysPage(context)
        Feature.Push -> PushPage(context)
        Feature.Promos -> PromosPage(context)
        Feature.Support -> SupportPage(context)
        Feature.SelfTest -> SelfTestPage(context)
        Feature.Activity -> Text(SampleLog.lines.joinToString("\n").ifEmpty { "Nothing yet: what the feature pages do shows up here." },
            color = Ink, fontSize = 12.sp, fontFamily = FontFamily.Monospace)
    }

    private val screens = listOf(
        "Support chat" to BeeAppieDestination.Support,
        "Feedback" to BeeAppieDestination.Feedback,
        "Rankings" to BeeAppieDestination.Rankings,
        "Achievements" to BeeAppieDestination.Achievements,
        "Polls" to BeeAppieDestination.Polls,
        "News" to BeeAppieDestination.Communications,
        "Profile" to BeeAppieDestination.Profile,
        "Consent" to BeeAppieDestination.Consent,
    )

    private suspend fun openScreen(name: String, signInAs: String?) {
        try {
            BeeAppie.ensureStarted()
            if (signInAs != null)
                BeeAppie.signIn(SampleSignIn.tokenFor(signInAs))
            val destination = when (name) {
                "chat" -> BeeAppie.client.getConversations().firstOrNull()?.let { BeeAppieDestination.Conversation(it.id) }
                "leaderboard" -> BeeAppie.client.getRankings().firstOrNull()?.let { BeeAppieDestination.Leaderboard(it.id) }
                "poll" -> BeeAppie.client.getPolls().let { polls -> polls.firstOrNull { !it.hasVoted } ?: polls.firstOrNull() }
                    ?.let { BeeAppieDestination.Poll(it.id) }
                "communications" -> BeeAppieDestination.Communications
                else -> screens.firstOrNull { it.first.lowercase().startsWith(name) }?.second
            }
            if (destination == null) SampleLog.add("Nothing to open for $name") else BeeAppieUI.open(this, destination)
        } catch (e: Exception) {
            SampleLog.add("Opening $name failed: $e")
        }
    }

    private suspend fun runDemo() {
        if (!BeeAppie.ensureStarted()) return run { SampleLog.add("Demo: not started") }
        BeeAppie.setConsent(Consent(eventPermission = true, issuesPermission = true, sessionPermission = true))
        BeeAppie.trackEvent("sample_demo", mapOf("step" to "1"))
        try {
            divide(1, 0)
        } catch (e: ArithmeticException) {
            BeeAppie.reportException(e)
        }
        BeeAppie.flush()
        SampleLog.add("Demo done: user ${BeeAppie.currentUser?.id}, session ${BeeAppie.currentSessionId}")
    }

    override fun onDestroy() {
        scope.cancel()
        super.onDestroy()
    }
}
