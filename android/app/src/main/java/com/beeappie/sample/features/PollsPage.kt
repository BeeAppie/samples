package com.beeappie.sample.features

import androidx.compose.foundation.layout.ColumnScope
import androidx.compose.runtime.Composable
import com.beeappie.sample.FeatureContext
import com.beeappie.ui.BeeAppieDestination

@Composable
fun ColumnScope.PollsPage(context: FeatureContext) {
    context.Screen("Polls", BeeAppieDestination.Polls, primary = true)
    context.Screen("Announcements", BeeAppieDestination.Communications)
}
