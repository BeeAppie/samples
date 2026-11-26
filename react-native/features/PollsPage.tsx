import React from 'react';
import { Button, screen, type FeatureContext } from '../sampleUi';

export function PollsPage({ page }: { page: FeatureContext }) {
  return (
    <>
      <Button action={screen('Polls', 'polls', 'primary')} page={page} />
      <Button action={screen('Announcements', 'communications')} page={page} />
    </>
  );
}
