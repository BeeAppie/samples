import React from 'react';
import BeeAppie from '@beeappie/react-native';
import { Button, type Action, type FeatureContext } from '../sampleUi';

export const trackEvent: Action = [
  'Track an event',
  async () => {
    BeeAppie.trackEvent('sample_button_tapped', { screen: 'analytics' });
    return 'Event queued: it is sent with the next batch';
  },
  'primary',
];

export const reportError: Action = [
  'Report a handled error (with a trail)',
  async () => {
    // Steps of your own join the trail of screens and events shown with the error in the dashboard.
    BeeAppie.addBreadcrumb('Opened the checkout');
    BeeAppie.addBreadcrumb('Tapped Pay');
    try {
      JSON.parse('{not json');
    } catch (error) {
      BeeAppie.reportError(error, { cart_items: '3' });
    }
    return 'Error reported, with a trail';
  },
];

export const flush: Action = [
  'Send queued events and reports now',
  async () => {
    await BeeAppie.flush();
    return 'Sent';
  },
];

const crashAction: Action = [
  'Crash the app (sent on next launch)',
  async () => {
    crash();
    return '';
  },
  'danger',
];

/** An error nothing catches: React Native ends the app, and BeeAppie reports it as a crash on the next launch. */
export function crash() {
  BeeAppie.addBreadcrumb('About to crash on purpose');
  setTimeout(() => {
    throw new TypeError('Sample crash from the React Native sample');
  }, 300);
}

export function AnalyticsPage({ page }: { page: FeatureContext }) {
  return (
    <>
      {[trackEvent, reportError, flush, crashAction].map(action => (
        <Button key={action[0]} action={action} page={page} />
      ))}
    </>
  );
}
