package com.beeappie.sample.features

import androidx.compose.foundation.layout.ColumnScope
import androidx.compose.runtime.Composable
import com.beeappie.BeeAppie
import com.beeappie.sample.FeatureContext
import kotlinx.serialization.json.JsonObject
import kotlinx.serialization.json.JsonPrimitive
import kotlinx.serialization.json.contentOrNull
import java.time.Duration

@Composable
fun ColumnScope.RemoteContentPage(context: FeatureContext) {
    context.Primary("Get the tips") { tipsText(forceRefresh = false) }
    context.Plain("Check again now") { tipsText(forceRefresh = true) }
}

/** Downloads the "tips" collection you publish under Remote content in the dashboard (or uses the device copy, offline or within 5 minutes of the last check). */
suspend fun tipsText(forceRefresh: Boolean): String {
    // Raw JSON here; an app passes its own @Serializable type: BeeAppie.content.get("tips", Tip.serializer()).
    val tips = BeeAppie.content.get("tips", timeout = Duration.ofSeconds(5), forceRefresh = forceRefresh)
    if (tips.items.isEmpty())
        return if (tips.isUpToDate) "\"tips\" has no items: add some under Remote content, then publish"
        else "No tips on the device yet (offline, or \"tips\" not published in the dashboard)"
    val texts = tips.items.map { (_, value) ->
        ((value as? JsonObject)?.get("text") as? JsonPrimitive ?: value as? JsonPrimitive)?.contentOrNull ?: value.toString()
    }
    return "${tips.items.size} tips, version ${tips.version} (${if (tips.isUpToDate) "checked with BeeAppie" else "the copy on the device"}): " +
        texts.joinToString(" · ") +
        // nextAt: an item scheduled in the dashboard (Available from) arrives then; BeeAppie doesn't send it, or say what it is, before.
        (tips.nextAt?.let { " Next tip due ${java.time.format.DateTimeFormatter.ofLocalizedDateTime(java.time.format.FormatStyle.SHORT)
            .format(it.atZone(java.time.ZoneId.systemDefault()))}." } ?: "")
}
