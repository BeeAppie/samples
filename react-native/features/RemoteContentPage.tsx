import React from 'react';
import BeeAppie from '@beeappie/react-native';
import { Button, type Action, type FeatureContext } from '../sampleUi';

/**
 * The "tips" collection (create and publish it under Remote content in the dashboard): the device copy, offline or within 5 minutes of the
 * last check. An app would describe its items, e.g. `BeeAppie.content.get<Tip>('tips')`.
 */
async function tips(forceRefresh = false): Promise<string> {
  const result = await BeeAppie.content.get<unknown>('tips', { timeout: 5000, forceRefresh });
  if (result.items.length === 0)
    return result.isUpToDate
      ? '"tips" has no items: add some under Remote content, then publish'
      : 'No tips on the device yet (offline, or "tips" not published in the dashboard)';
  const texts = result.items.map(({ value }) =>
    typeof value === 'string'
      ? value
      : typeof value === 'object' && value !== null && typeof (value as { text?: unknown }).text === 'string'
      ? (value as { text: string }).text
      : JSON.stringify(value),
  );
  return `${result.items.length} tips, version ${result.version} (${
    result.isUpToDate ? 'checked with BeeAppie' : 'the copy on the device'
  }): ${texts.join(' · ')}${
    // nextAt: an item scheduled in the dashboard (Available from) arrives then; BeeAppie doesn't send it, or say what it is, before.
    result.nextAt ? ` Next tip due ${result.nextAt.toLocaleString()}.` : ''
  }`;
}

export const getTips: Action = ['Get the tips', () => tips(), 'primary'];
const checkAgain: Action = ['Check again now', () => tips(true)];

export function RemoteContentPage({ page }: { page: FeatureContext }) {
  return (
    <>
      <Button action={getTips} page={page} />
      <Button action={checkAgain} page={page} />
    </>
  );
}
