import React from 'react';
import BeeAppie from '@beeappie/react-native';
import { Button, type Action, type FeatureContext } from '../sampleUi';

export const saveSetting: Action = [
  'Save a setting (counts launches)',
  async () => {
    const saved = await BeeAppie.userData.get<{ theme: string; launches: number }>('settings', 'sample');
    const launches = (saved?.launches ?? 0) + 1;
    await BeeAppie.userData.put('settings', 'sample', { theme: 'dark', launches });
    const sent = await BeeAppie.userData.refresh();
    return `settings/sample: launches = ${launches}, ${
      sent ? 'stored on BeeAppie' : `${await BeeAppie.userData.pendingWrites()} write(s) waiting (signed in? "User data" on?)`
    }`;
  },
  'primary',
];

export function UserDataPage({ page }: { page: FeatureContext }) {
  return <Button action={saveSetting} page={page} />;
}
