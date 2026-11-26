import React from 'react';
import { Text } from 'react-native';
import BeeAppie from '@beeappie/react-native';
import { Button, config, styles, useStore, type Action, type FeatureContext } from '../sampleUi';

export const refreshConfig: Action = [
  'Refresh the config now',
  async () => {
    config.set(await BeeAppie.refreshConfig());
    return 'Config refreshed';
  },
  'primary',
];

/** Granted in the dashboard (Users › a user) or from store purchases. */
export const entitlements: Action = [
  'Check my entitlements',
  async () => {
    const { active } = await BeeAppie.refreshEntitlements();
    if (active.length === 0) return 'No entitlements: grant "premium" to this user in the dashboard, then check again';
    return `premium: ${await BeeAppie.hasEntitlement('premium')}; active: ${active.map(e => e.key).join(', ')}`;
  },
];

export function RemoteConfigPage({ page }: { page: FeatureContext }) {
  // New values arrive at start, when the user changes and when the app returns to the foreground (BeeAppie.onConfigChanged).
  const values = useStore(config);
  return (
    <>
      {/* The parameters the sample content adds (Setup › Add the sample's content to Test), each with the value to use until the first fetch. */}
      <Text style={styles.text}>
        {values
          ? `welcome_message: ${values.getString('welcome_message') ?? 'Welcome!'}\n` +
            `new_shop (on for half of the users): ${values.isEnabled('new_shop') ? 'on' : 'off'}\n` +
            `max_lives: ${values.getNumber('max_lives') ?? 3}`
          : 'No config yet'}
      </Text>
      <Button action={refreshConfig} page={page} />
      <Button action={entitlements} page={page} />
    </>
  );
}
