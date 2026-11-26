package com.beeappie.sample.features

import androidx.compose.foundation.layout.ColumnScope
import androidx.compose.material3.Text
import androidx.compose.runtime.Composable
import androidx.compose.ui.unit.sp
import com.beeappie.BeeAppie
import com.beeappie.sample.FeatureContext
import com.beeappie.sample.Ink
import com.beeappie.sample.SampleState

@Composable
fun ColumnScope.RemoteConfigPage(context: FeatureContext) {
    // The parameters the sample content adds (Setup › Add the sample's content to Test), each with the value to use until the first fetch. New values
    // arrive at start, when the user changes and when the app returns to the foreground (BeeAppie.onConfigChanged).
    SampleState.config?.let {
        Text(
            "welcome_message: ${it.getString("welcome_message", "Welcome!")}\n" +
                "new_shop (on for half of the users): ${if (it.isEnabled("new_shop")) "on" else "off"}\nmax_lives: ${it.getLong("max_lives", 3)}",
            color = Ink, fontSize = 13.sp,
        )
    }
    context.Primary("Refresh the config now") { SampleState.config = BeeAppie.refreshConfig(); "Config refreshed" }
    // Granted in the dashboard (Users › a user) or from store purchases.
    context.Plain("Check my entitlements") {
        val active = BeeAppie.refreshEntitlements().active
        if (active.isEmpty()) "No entitlements: grant \"premium\" to this user in the dashboard, then check again"
        else "premium: ${BeeAppie.hasEntitlement("premium")}; active: ${active.joinToString { it.key }}"
    }
}
