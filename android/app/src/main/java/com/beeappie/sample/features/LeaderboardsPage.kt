package com.beeappie.sample.features

import androidx.compose.foundation.layout.ColumnScope
import androidx.compose.runtime.Composable
import com.beeappie.BeeAppie
import com.beeappie.sample.FeatureContext
import com.beeappie.ui.BeeAppieDestination

@Composable
fun ColumnScope.LeaderboardsPage(context: FeatureContext) {
    context.Primary("Submit a random score") { playGame() }
    context.Plain("Remove my lowest score") {
        val lowest = BeeAppie.client.getMyEntries("high-score").minByOrNull { it.score }
        if (lowest == null) "No score to remove" else {
            BeeAppie.client.deleteEntry("high-score", lowest.id)
            "Removed the score ${lowest.score.toInt()}"
        }
    }
    // The ready-made screens: every leaderboard, one by key, and the achievements.
    context.Screen("Leaderboards", BeeAppieDestination.Rankings)
    context.Screen("High score leaderboard", BeeAppieDestination.Leaderboard("high-score"))
    context.Screen("Achievements", BeeAppieDestination.Achievements)
}

/** A finished game, as a game would report it: a score, achievement progress, user properties and remote config. */
suspend fun playGame(): String {
    // Achievements and the score: on the device at once (also offline) and sent in batches with the time each happened;
    // beeappie-ui shows "Achievement unlocked" by itself.
    BeeAppie.achievements.unlock("first-score")
    BeeAppie.achievements.increment("five-games")
    val score = (100..5000).random().toDouble()
    // By key, not id, so the same code works with the test and live app keys (all created by Setup › Add the sample's content to Test, in the dashboard).
    BeeAppie.leaderboards.submitScore("high-score", score)
    BeeAppie.trackEvent("game_finished", mapOf("score" to score.toInt().toString(), "mode" to "classic"))
    val games = BeeAppie.achievements.get("five-games")
    val progress = (games?.let { "; five games: ${it.progress} of ${it.goal}" } ?: "") +
        "; achievement changes waiting: ${BeeAppie.achievements.pendingWrites}"
    // Only to show the position here: a game would just submit and move on.
    if (!BeeAppie.leaderboards.sendNow())
        return "Scored ${score.toInt()}: kept on the device, sent once BeeAppie can be reached (${BeeAppie.leaderboards.pendingScores} waiting)$progress"
    BeeAppie.client.setProperties(mapOf("favourite_mode" to "classic", "device" to android.os.Build.MODEL))
    BeeAppie.flush()
    val best = BeeAppie.client.getMyEntries("high-score").minByOrNull { it.position }
    return "Scored ${score.toInt()}" + (best?.let { ": your best is ${it.score.toInt()}, position ${it.position}" } ?: "") + progress
}
