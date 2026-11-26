import React from 'react';
import { Alert, Text } from 'react-native';
import BeeAppie, { ALL_CONSENT } from '@beeappie/react-native';
import { Button, SampleButton, screen, status, styles, useStore, type Action, type FeatureContext } from '../sampleUi';

export const allowAll: Action = [
  'Allow analytics, sessions and crash reports',
  async () => {
    await BeeAppie.setConsent(ALL_CONSENT);
    return 'Analytics, sessions and crash reports allowed';
  },
];

/** A ZIP of everything BeeAppie stores about the user, in the app's cache folder: share it, or save it. */
const exportData: Action = [
  'Download my data',
  async () => `Your data: ${(await BeeAppie.exportUserData()).split('/').pop()}`,
];

const erase: Action = [
  'Erase my analytics (keep the account)',
  async () => {
    await BeeAppie.client.deleteMyEvents();
    await BeeAppie.client.deleteMySessions();
    await BeeAppie.client.deleteMyIssues();
    return 'Events, sessions and error reports erased; the account stays';
  },
];

const deleteUser: Action = [
  'Delete my data',
  async () => {
    await BeeAppie.deleteUser();
    return 'Deleted: continuing as a new anonymous user';
  },
  'danger',
];

export function PrivacyPage({ page }: { page: FeatureContext }) {
  return (
    <>
      <Text style={styles.text}>{useStore(status)}</Text>
      <Button action={screen('Ask for consent', 'consent', 'primary')} page={page} />
      <Button action={allowAll} page={page} />
      {/* The ready-made profile screen: name, photo, and the consent switches. */}
      <Button action={screen('Profile and privacy', 'profile')} page={page} />
      <Button action={exportData} page={page} />
      <Button action={erase} page={page} />
      <SampleButton
        title={deleteUser[0]}
        kind="danger"
        onPress={() =>
          Alert.alert('Delete my data', 'Everything BeeAppie stores about you is deleted, on the server and on this device.', [
            { text: 'Cancel', style: 'cancel' },
            { text: 'Delete', style: 'destructive', onPress: () => page.run(deleteUser) },
          ])
        }
      />
    </>
  );
}
