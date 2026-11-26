package com.beeappie.sample.features

import androidx.compose.foundation.layout.ColumnScope
import androidx.compose.runtime.Composable
import com.beeappie.SurveyPosition
import com.beeappie.SurveyResult
import com.beeappie.sample.FeatureContext
import com.beeappie.ui.BeeAppieUI
import com.beeappie.ui.SurveyView

// Create both surveys under Surveys in the dashboard, with the keys below.
@Composable
fun ColumnScope.SurveysPage(context: FeatureContext) {
    // Inline: the view asks its survey where it sits, and takes no space when there is none to ask.
    SurveyView("sample-value", onNoSurvey = { context.log(surveyText(SurveyResult.NOT_SHOWN) + " (inline)") },
        onFinished = { context.log(surveyText(it) + " (inline)") })
    // Over the screen: a card at the bottom, closed by an answer or a tap outside.
    context.Primary("Ask a survey over the screen") { surveyText(BeeAppieUI.showSurvey(context.activity, "sample-helpful", SurveyPosition.BOTTOM)) }
}

private fun surveyText(result: SurveyResult): String = when (result) {
    SurveyResult.ANSWERED -> "Survey answered"
    SurveyResult.DISMISSED -> "Survey closed without an answer (counts as asked)"
    SurveyResult.NOT_SHOWN -> "No survey to ask now (not live, answered already, offline, or a plan without surveys)"
}
