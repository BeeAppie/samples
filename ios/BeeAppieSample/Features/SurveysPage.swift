import BeeAppie
import BeeAppieUI
import SwiftUI

// Create both surveys under Surveys in the dashboard, with the keys below.
struct SurveysPage: View {
    var body: some View {
        FeaturePage(.surveys) { context in
            // Inline: the view asks its survey where it sits, and takes no space when there is none to ask.
            SurveyView(key: "sample-value", onNoSurvey: { context.log(surveyText(.notShown) + " (inline)") },
                       onFinished: { context.log(surveyText($0) + " (inline)") })
            #if os(iOS)
            // Over the screen: a card at the bottom, closed by an answer or a tap outside.
            ActionButtons(context, SampleAction(title: "Ask a survey over the screen", kind: .primary) {
                surveyText(await BeeAppieUI.showSurvey(key: "sample-helpful", position: .bottom))
            })
            #endif
        }
    }
}

private func surveyText(_ result: SurveyResult) -> String {
    switch result {
    case .answered: return "Survey answered"
    case .dismissed: return "Survey closed without an answer (counts as asked)"
    case .notShown: return "No survey to ask now (not live, answered already, offline, or a plan without surveys)"
    // A newer SDK may add results: the compiled package asks for a default.
    @unknown default: return "Survey: \(result)"
    }
}
