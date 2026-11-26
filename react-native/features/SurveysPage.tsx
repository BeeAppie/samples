import React from 'react';
import BeeAppie, { SurveyView, type SurveyResult } from '@beeappie/react-native';
import { Button, type Action, type FeatureContext } from '../sampleUi';

// Over the screen: a card at the bottom, closed by an answer or a tap outside.
const askOverScreen: Action = [
  'Ask a survey over the screen',
  async () => surveyText(await BeeAppie.showSurvey('sample-helpful', 'bottom')),
  'primary',
];

// Create both surveys under Surveys in the dashboard, with the keys below.
export function SurveysPage({ page }: { page: FeatureContext }) {
  return (
    <>
      {/* Inline: the view asks its survey where it sits, and takes no space when there is none to ask. */}
      <SurveyView
        surveyKey="sample-value"
        onNoSurvey={() => page.log(`${surveyText('notShown')} (inline)`)}
        onFinished={result => page.log(`${surveyText(result)} (inline)`)}
      />
      <Button action={askOverScreen} page={page} />
    </>
  );
}

function surveyText(result: SurveyResult): string {
  switch (result) {
    case 'answered':
      return 'Survey answered';
    case 'dismissed':
      return 'Survey closed without an answer (counts as asked)';
    default:
      return 'No survey to ask now (not live, answered already, offline, or a plan without surveys)';
  }
}
