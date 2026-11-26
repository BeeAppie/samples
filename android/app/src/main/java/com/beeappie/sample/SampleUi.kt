package com.beeappie.sample

import androidx.activity.ComponentActivity
import androidx.compose.foundation.BorderStroke
import androidx.compose.foundation.background
import androidx.compose.foundation.clickable
import androidx.compose.foundation.layout.Arrangement
import androidx.compose.foundation.layout.Box
import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.ColumnScope
import androidx.compose.foundation.layout.PaddingValues
import androidx.compose.foundation.layout.Row
import androidx.compose.foundation.layout.fillMaxSize
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.padding
import androidx.compose.foundation.layout.size
import androidx.compose.foundation.layout.statusBarsPadding
import androidx.compose.foundation.rememberScrollState
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.foundation.verticalScroll
import androidx.compose.material3.Button
import androidx.compose.material3.ButtonDefaults
import androidx.compose.material3.Card
import androidx.compose.material3.CardDefaults
import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.Text
import androidx.compose.material3.lightColorScheme
import androidx.compose.runtime.Composable
import androidx.compose.runtime.getValue
import androidx.compose.runtime.mutableStateListOf
import androidx.compose.runtime.mutableStateOf
import androidx.compose.runtime.setValue
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import com.beeappie.BeeAppie
import com.beeappie.RemoteConfig
import com.beeappie.ui.BeeAppieDestination
import com.beeappie.ui.BeeAppieUI
import kotlinx.coroutines.CoroutineScope
import kotlinx.coroutines.launch
import java.time.LocalTime
import java.time.temporal.ChronoUnit

// Not part of BeeAppie: the sample's look and frame, shared by the home page and the feature pages (features/).

val Honey = Color(0xFFF5B301)
val Ink = Color(0xFF1F1B16)
val Muted = Color(0xFF6E6758)
val Cream = Color(0xFFFAF8F3)
val Sand = Color(0xFFF3EFE6)
val CardBorder = Color(0xFFECE6D9)
val Danger = Color(0xFFB42318)
val DangerLight = Color(0xFFFDE2E1)

@Composable
fun SampleTheme(content: @Composable () -> Unit) = MaterialTheme(
    colorScheme = lightColorScheme(primary = Honey, onPrimary = Ink, background = Cream, surface = Color.White, onSurface = Ink),
    content = content,
)

@Composable
fun SampleCard(padding: PaddingValues = PaddingValues(16.dp), content: @Composable ColumnScope.() -> Unit) = Card(
    Modifier.fillMaxWidth(),
    shape = RoundedCornerShape(12.dp),
    colors = CardDefaults.cardColors(containerColor = Color.White),
    border = BorderStroke(1.dp, CardBorder),
) {
    Column(Modifier.padding(padding), verticalArrangement = Arrangement.spacedBy(8.dp), content = content)
}

@Composable
fun Banner(text: String, background: Color, color: Color) =
    Text(text, color = color, modifier = Modifier.fillMaxWidth().background(background, RoundedCornerShape(8.dp)).padding(12.dp))

@Composable
fun Tap(label: String, background: Color, color: Color, onClick: () -> Unit) = Button(
    onClick,
    Modifier.fillMaxWidth(),
    shape = RoundedCornerShape(8.dp),
    colors = ButtonDefaults.buttonColors(containerColor = background, contentColor = color),
    contentPadding = PaddingValues(12.dp),
    elevation = null,
) { Text(label) }

/** Every result of the session, newest first, for the Activity page (and logcat, tag BeeAppieSample). */
object SampleLog {
    val lines = mutableStateListOf<String>()

    fun add(message: String): String {
        android.util.Log.i("BeeAppieSample", message)
        val line = "${LocalTime.now().truncatedTo(ChronoUnit.SECONDS)} $message"
        lines.add(0, line)
        return line
    }
}

/** Who the user is, the remote config and a suspension: the home page's status card and a few pages show them. */
object SampleState {
    var status by mutableStateOf("Connecting…")
    var config by mutableStateOf<RemoteConfig?>(null)
    var suspension by mutableStateOf<String?>(null)

    fun refresh() {
        // No user until one is needed (consent, sign-in, chat…): not a connection problem by itself.
        val user = BeeAppie.currentUser
        val consent = BeeAppie.consent
        fun onOff(value: Boolean) = if (value) "on" else "off"
        status = if (user == null) "No user yet: allow analytics, sign in or open a screen" else
            "${user.username} · ${if (user.isAnonymous) "anonymous" else "signed in as " + user.identities.joinToString { it.subject }}\n" +
                "Analytics ${onOff(consent.eventPermission)} · Sessions ${onOff(consent.sessionPermission)} · Crash reports ${onOff(consent.issuesPermission)}"
        suspension = BeeAppie.suspension?.let { s ->
            (if (s.until != null) "Suspended until ${s.until}." else "Banned.") + (s.reason?.let { " $it" } ?: "")
        }
    }
}

/** What a feature page's buttons use: run an action and show its result under the buttons (and in Activity). */
class FeatureContext(val activity: ComponentActivity, private val scope: CoroutineScope) {
    val results = mutableStateListOf<String>()

    fun log(message: String) {
        if (message.isNotEmpty()) results.add(0, SampleLog.add(message))
    }

    /** Runs one feature: its result, or what went wrong, goes under the buttons. */
    fun run(action: suspend () -> String) {
        scope.launch {
            log(try {
                action()
            } catch (e: kotlinx.coroutines.CancellationException) {
                throw e // the screen went (e.g. rotated): not a failure, and nothing to show it on
            } catch (e: Exception) {
                "Failed: ${e.message}"
            })
            SampleState.refresh()
        }
    }

    @Composable
    fun Primary(label: String, action: suspend () -> String) = Tap(label, Honey, Ink) { run(action) }

    @Composable
    fun Plain(label: String, action: suspend () -> String) = Tap(label, Sand, Ink) { run(action) }

    @Composable
    fun Destructive(label: String, onClick: () -> Unit) = Tap(label, DangerLight, Danger, onClick)

    /** Opens one of BeeAppie's ready-made screens (beeappie-ui). */
    @Composable
    fun Screen(label: String, destination: BeeAppieDestination, primary: Boolean = false) =
        Tap(label, if (primary) Honey else Sand, Ink) { BeeAppieUI.open(activity, destination) }
}

/** A feature's page: a back row with its title, what it does, a card with its buttons, their results, and its code's file. */
@Composable
fun FeaturePage(feature: Feature, context: FeatureContext, onBack: () -> Unit, content: @Composable ColumnScope.() -> Unit) {
    Column(Modifier.fillMaxSize().background(Cream).statusBarsPadding()) {
        Row(Modifier.fillMaxWidth().padding(horizontal = 4.dp, vertical = 4.dp), verticalAlignment = Alignment.CenterVertically) {
            Text("←", fontSize = 24.sp, color = Ink, modifier = Modifier.clickable(onClick = onBack).padding(12.dp))
            Text(feature.title, fontSize = 20.sp, fontWeight = FontWeight.SemiBold, color = Ink, maxLines = 1)
        }
        Column(
            Modifier.weight(1f).verticalScroll(rememberScrollState()).padding(start = 16.dp, end = 16.dp, bottom = 24.dp),
            verticalArrangement = Arrangement.spacedBy(16.dp),
        ) {
            Text(feature.about, fontSize = 13.sp, color = Muted)
            SampleCard(content = content)
            if (context.results.isNotEmpty()) {
                SampleCard {
                    Text("Results", fontSize = 15.sp, fontWeight = FontWeight.SemiBold, color = Ink)
                    Text(context.results.joinToString("\n"), fontSize = 12.sp, color = Ink)
                }
            }
            feature.file?.let { Text("Code: sample/src/main/java/com/beeappie/sample/$it", fontSize = 12.sp, color = Muted, modifier = Modifier.padding(horizontal = 4.dp)) }
        }
    }
}

/** An emoji in a sand tile, for the home page's rows. */
@Composable
fun FeatureIcon(icon: String) = Box(
    Modifier.size(36.dp).background(Sand, RoundedCornerShape(8.dp)),
    contentAlignment = Alignment.Center,
) { Text(icon, fontSize = 18.sp) }
