package com.beeappie.sample.features

import androidx.compose.foundation.layout.ColumnScope
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.material3.OutlinedTextField
import androidx.compose.material3.Text
import androidx.compose.runtime.Composable
import androidx.compose.runtime.getValue
import androidx.compose.runtime.saveable.rememberSaveable
import androidx.compose.runtime.mutableStateOf
import androidx.compose.runtime.setValue
import androidx.compose.ui.Modifier
import androidx.compose.ui.unit.sp
import com.beeappie.BeeAppie
import com.beeappie.sample.Danger
import com.beeappie.sample.SampleSignIn
import com.beeappie.sample.FeatureContext
import com.beeappie.sample.Ink
import com.beeappie.sample.SampleState

@Composable
fun ColumnScope.AccountPage(context: FeatureContext) {
    var player by rememberSaveable { mutableStateOf("alice") }
    Text(SampleState.status, fontSize = 13.sp, color = Ink)
    if (!SampleSignIn.available)
        Text(SampleSignIn.HOW_TO, fontSize = 13.sp, color = Danger)
    OutlinedTextField(player, { player = it }, Modifier.fillMaxWidth(), label = { Text("Player name") }, singleLine = true)
    context.Primary("Sign in as this test player") {
        // In a real app: the id token from your login SDK, or a token from your backend.
        val result = BeeAppie.signIn(SampleSignIn.tokenFor(player.trim()))
        if (result.merged) "Signed in as $player: this device's data was merged into the account" else "Signed in as $player"
    }
    context.Plain("Sign out") {
        if (BeeAppie.currentUser?.isAnonymous != false) "Not signed in"
        else "Signed out, now ${BeeAppie.signOut().user.username}"
    }
    // A second account (e.g. Apple and Google) for the same user, so either signs in to the same data.
    context.Plain("Link the player above as a second account") {
        "Linked: ${BeeAppie.client.linkIdentity(SampleSignIn.tokenFor(player.trim())).identities.size} account(s) now sign in to this user"
    }
    context.Plain("Unlink the newest account") {
        // The last account cannot be unlinked while signed in (sign out instead).
        val newest = BeeAppie.currentUser?.identities?.maxByOrNull { it.createdAt ?: java.time.Instant.MIN }
        if (newest == null) "No account linked" else {
            BeeAppie.client.unlinkIdentity(newest.id)
            "Unlinked ${newest.subject}"
        }
    }
    // Describe the user, to target announcements and push in the dashboard.
    context.Plain("Set user properties (plan, level)") {
        val level = (1..50).random()
        BeeAppie.setUserProperties(mapOf("plan" to "gold", "level" to level))
        "User properties saved: plan = gold, level = $level"
    }
}
