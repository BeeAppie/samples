import React from 'react';
import BeeAppie, {
  ALL_CONSENT,
  BeeAppieApiError,
  ErrorCodes,
} from '@beeappie/react-native';
import { SampleKey, SetupNeeded } from '../sampleSetup';
import {
  Button,
  SampleButton,
  refreshStatus,
  type Action,
  type FeatureContext,
} from '../sampleUi';
import { setProperties, signIn } from './AccountPage';
import { flush, reportError, trackEvent } from './AnalyticsPage';
import { submitScore } from './LeaderboardsPage';
import { entitlements, refreshConfig } from './RemoteConfigPage';
import { getTips } from './RemoteContentPage';
import { realTime } from './SupportPage';
import { saveSetting } from './UserDataPage';

/** Started means BeeAppie answered: the app key is known and the user is ready (or created when first needed). */
const connection: Action = [
  'Check the connection to BeeAppie',
  async () =>
    (await BeeAppie.ensureStarted())
      ? 'Connected to BeeAppie'
      : 'Not connected: check the internet connection and the app key.',
];

/** The actions that need no screen and leave the user as they are, then polls, announcements and feedback. */
const selfTest: Action[] = [
  [
    'Allow everything',
    async () => {
      await BeeAppie.setConsent(ALL_CONSENT);
      return JSON.stringify(await BeeAppie.consent());
    },
  ],
  signIn,
  trackEvent,
  reportError,
  setProperties,
  submitScore,
  refreshConfig,
  [
    'Sample config',
    async () => {
      const values = await BeeAppie.config();
      const welcome = values.getString('welcome_message');
      if (welcome === undefined)
        throw new SetupNeeded(
          `the app has no welcome_message value. ${SetupNeeded.addContent}`,
        );
      return `welcome_message=${welcome}, max_lives=${values.getNumber(
        'max_lives',
      )}`;
    },
  ],
  entitlements,
  saveSetting,
  getTips,
  realTime,
  flush,
  [
    'Polls',
    async () => {
      const polls = await BeeAppie.client.getPolls();
      if (polls.length === 0)
        throw new SetupNeeded(
          `the app has no open poll. ${SetupNeeded.addContent}`,
        );
      const open = polls.find(p => !p.hasVoted && p.options.length > 0);
      if (!open) return `${polls.length} poll(s), all voted`;
      await BeeAppie.client.vote(open.id, [{ optionId: open.options[0]!.id }]);
      return `Voted in ${open.title}: ${
        (await BeeAppie.client.getPollResults(open.id)).totalVotes
      } vote(s)`;
    },
  ],
  [
    'Announcements',
    async () => {
      const items = await BeeAppie.client.getCommunications();
      if (items.length === 0)
        throw new SetupNeeded(
          `the app has no announcement. ${SetupNeeded.addContent}`,
        );
      if (items[0]) {
        await BeeAppie.client.markCommunicationViewed(items[0].id);
        await BeeAppie.client.markCommunicationAcknowledged(items[0].id);
      }
      return `${items.length}, first read and acknowledged`;
    },
  ],
  [
    'Feedback',
    async () =>
      `conversation ${
        (
          await BeeAppie.client.submitFeedback(
            'Idea',
            'Sent from the React Native sample',
            { rating: 5 },
          )
        ).id
      }`,
  ],
];

/**
 * Each action in turn; a failure is reported and the rest still run. A step that needs something set up in the dashboard
 * first (the sample's content, sign-in) says what, as SETUP, without failing.
 */
export async function runSelfTest(report: (line: string) => void) {
  report('Self test started');
  if (SampleKey.inUse) report(`KEY  ${SampleKey.inUse}`);
  let failed = 0;
  for (const [title, work] of selfTest) {
    try {
      report(await work());
    } catch (error) {
      if (error instanceof SetupNeeded)
        report(`SETUP ${title}: ${error.message}`);
      else if (
        error instanceof BeeAppieApiError &&
        error.code === ErrorCodes.notFound
      )
        report(`SETUP ${title}: ${error.message} ${SetupNeeded.addContent}`);
      else {
        failed++;
        report(
          `${title} failed: ${
            error instanceof Error ? error.message : String(error)
          }`,
        );
      }
    }
  }
  await refreshStatus();
  report(
    failed === 0
      ? 'Self test finished'
      : `Self test finished: ${failed} failed`,
  );
}

export function SelfTestPage({ page }: { page: FeatureContext }) {
  return (
    <>
      <SampleButton
        title="Run the self test"
        kind="primary"
        onPress={() => runSelfTest(page.log)}
      />
      <Button action={connection} page={page} />
    </>
  );
}
