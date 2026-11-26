package com.beeappie.sample.features

import androidx.compose.foundation.layout.ColumnScope
import androidx.compose.material3.AlertDialog
import androidx.compose.material3.Text
import androidx.compose.material3.TextButton
import androidx.compose.runtime.Composable
import androidx.compose.runtime.getValue
import androidx.compose.runtime.mutableStateOf
import androidx.compose.runtime.remember
import androidx.compose.runtime.setValue
import androidx.compose.ui.unit.sp
import com.beeappie.BeeAppie
import com.beeappie.Consent
import com.beeappie.sample.Danger
import com.beeappie.sample.FeatureContext
import com.beeappie.sample.Ink
import com.beeappie.sample.SampleState
import com.beeappie.ui.BeeAppieDestination

@Composable
fun ColumnScope.PrivacyPage(context: FeatureContext) {
    var confirmDelete by remember { mutableStateOf(false) }
    Text(SampleState.status, fontSize = 13.sp, color = Ink)
    context.Screen("Ask for consent", BeeAppieDestination.Consent, primary = true)
    context.Plain("Allow analytics, sessions and crash reports") {
        BeeAppie.setConsent(Consent(eventPermission = true, issuesPermission = true, sessionPermission = true))
        "Analytics, sessions and crash reports allowed"
    }
    // The ready-made profile screen: name, photo, and the consent switches.
    context.Screen("Profile and privacy", BeeAppieDestination.Profile)
    // A ZIP of everything BeeAppie stores about the user, in the app's cache folder: share it, or save it.
    context.Plain("Download my data") { BeeAppie.exportUserData().let { "Your data: ${it.name} (${it.length() / 1024} KB)" } }
    context.Plain("Erase my analytics (keep the account)") {
        BeeAppie.client.deleteMyEvents()
        BeeAppie.client.deleteMySessions()
        BeeAppie.client.deleteMyIssues()
        "Events, sessions and error reports erased; the account stays"
    }
    context.Destructive("Delete my data") { confirmDelete = true }

    if (confirmDelete) {
        AlertDialog(
            onDismissRequest = { confirmDelete = false },
            title = { Text("Delete my data") },
            text = { Text("Everything BeeAppie stores about you is deleted, on the server and on this device.") },
            confirmButton = {
                TextButton({
                    confirmDelete = false
                    context.run { BeeAppie.deleteUser(); "Deleted: continuing as a new anonymous user" }
                }) { Text("Delete", color = Danger) }
            },
            dismissButton = { TextButton({ confirmDelete = false }) { Text("Cancel", color = Ink) } },
        )
    }
}
