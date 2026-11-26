package com.beeappie.sample.features

import androidx.compose.foundation.layout.ColumnScope
import androidx.compose.runtime.Composable
import com.beeappie.BeeAppie
import com.beeappie.sample.FeatureContext
import kotlinx.serialization.json.JsonPrimitive
import kotlinx.serialization.json.buildJsonObject
import kotlinx.serialization.json.intOrNull
import kotlinx.serialization.json.put

@Composable
fun ColumnScope.UserDataPage(context: FeatureContext) {
    context.Primary("Save a setting (counts launches)") {
        val launches = (BeeAppie.userData.get("settings", "sample")?.get("launches") as? JsonPrimitive)?.intOrNull ?: 0
        BeeAppie.userData.put("settings", "sample", buildJsonObject { put("theme", "dark"); put("launches", launches + 1) })
        val sent = BeeAppie.userData.refresh()
        "settings/sample: launches = ${launches + 1}, " +
            if (sent) "stored on BeeAppie" else "${BeeAppie.userData.pendingWrites} write(s) waiting (signed in? \"User data\" on?)"
    }
}
