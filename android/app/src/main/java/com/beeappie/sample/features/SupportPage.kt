package com.beeappie.sample.features

import android.app.Activity
import android.graphics.Bitmap
import android.graphics.Canvas
import androidx.compose.foundation.layout.ColumnScope
import androidx.compose.runtime.Composable
import com.beeappie.BeeAppie
import com.beeappie.ConversationStatus
import com.beeappie.sample.FeatureContext
import com.beeappie.ui.BeeAppieDestination
import com.beeappie.ui.BeeAppieUI
import java.io.ByteArrayOutputStream

@Composable
fun ColumnScope.SupportPage(context: FeatureContext) {
    // The ready-made screens: the user's conversations with the team, and the feedback form.
    context.Screen("Support chat", BeeAppieDestination.Support, primary = true)
    context.Screen("Send feedback", BeeAppieDestination.Feedback)
    context.Plain("Report a problem with a screenshot") {
        val conversation = BeeAppie.client.createConversation("Problem in the sample")
        BeeAppie.client.sendMessage(conversation.id, "The checkout button does nothing.", screenshot(context.activity))
        BeeAppieUI.open(context.activity, BeeAppieDestination.Conversation(conversation.id))
        "Conversation started, with a screenshot"
    }
    context.Plain("Rename and close my latest conversation") {
        val latest = BeeAppie.client.getConversations().filter { it.status != ConversationStatus.Closed }
            .maxByOrNull { it.lastMessageAt ?: it.createdAt ?: java.time.Instant.MIN }
        if (latest == null) "No open conversation" else {
            BeeAppie.client.renameConversation(latest.id, "${latest.title ?: "Conversation"} (solved)")
            BeeAppie.client.closeConversation(latest.id)
            "Renamed and closed: the team sees it as solved"
        }
    }
    context.Plain("Test the real-time connection") { runChat() }
}

/** The app as it looks now, as a JPEG, to attach to a support message. */
private fun screenshot(activity: Activity): ByteArray? = try {
    val view = activity.window.decorView
    val bitmap = Bitmap.createBitmap(view.width, view.height, Bitmap.Config.ARGB_8888)
    view.draw(Canvas(bitmap))
    ByteArrayOutputStream().also { bitmap.compress(Bitmap.CompressFormat.JPEG, 60, it) }.toByteArray()
} catch (e: Exception) {
    null
}

/** Support chat end to end: a message sent over REST comes back over the live connection. */
suspend fun runChat(): String = try {
    val chat = BeeAppie.getChat()
    val received = kotlinx.coroutines.CompletableDeferred<String>()
    chat.onMessage = { received.complete(it.text ?: "") }
    val conversation = BeeAppie.client.createConversation("Sample chat")
    chat.joinConversation(conversation.id)
    BeeAppie.client.sendMessage(conversation.id, "Hello from Android")
    val echoed = kotlinx.coroutines.withTimeout(10_000) { received.await() }
    "Chat OK: live message \"$echoed\" in ${conversation.id}, state ${chat.state}"
} catch (e: kotlinx.coroutines.CancellationException) {
    throw e
} catch (e: Exception) {
    "Chat failed: $e"
}
