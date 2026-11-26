import 'package:beeappie_flutter/beeappie_flutter.dart';
import 'package:flutter/material.dart';

import '../sample_ui.dart';

// Create two surveys under Surveys in the dashboard, with the keys sample-value and sample-helpful, to see them here.
List<Widget> surveysPage(FeatureContext page) => [
      // Inline: the view asks its survey where it sits, and takes no space when there is none to ask.
      BeeAppieSurveyView(
          surveyKey: 'sample-value',
          onNoSurvey: () => page.log('${surveyText(SurveyResult.notShown)} (inline)'),
          onFinished: (result) => page.log('${surveyText(result)} (inline)')),
      // Over the screen: a card at the bottom, closed by an answer or a tap outside.
      page.button(('Ask a survey over the screen', () async => surveyText(await BeeAppie.showSurvey('sample-helpful', position: SurveyPosition.bottom)),
          Kind.primary)),
    ];

String surveyText(SurveyResult result) => switch (result) {
      SurveyResult.answered => 'Survey answered',
      SurveyResult.dismissed => 'Survey closed without an answer (counts as asked)',
      SurveyResult.notShown => 'No survey to ask now (not live, answered already, offline, or a plan without surveys)',
    };
