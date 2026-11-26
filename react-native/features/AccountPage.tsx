import React, { useState } from 'react';
import { Text, TextInput } from 'react-native';
import BeeAppie from '@beeappie/react-native';
import { SampleSignIn } from '../sampleSetup';
import {
  Button,
  danger,
  status,
  styles,
  useStore,
  type Action,
  type FeatureContext,
} from '../sampleUi';

/** The player name typed on the Account page. */
let player = 'alice';

export const signIn: Action = [
  'Sign in as this test player',
  async () => {
    // In a real app: the id token from your login SDK, or a token from your backend.
    const result = await BeeAppie.signIn(SampleSignIn.tokenFor(player.trim()));
    return result.merged
      ? `Signed in as ${player}: this device's data was merged into the account`
      : `Signed in as ${player}`;
  },
  'primary',
];

const signOut: Action = [
  'Sign out',
  async () => {
    if (((await BeeAppie.currentUser())?.identities.length ?? 0) === 0)
      return 'Not signed in';
    return `Signed out, now ${(await BeeAppie.signOut()).user.username}`;
  },
];

/** A second account (e.g. Apple and Google) for the same user, so either signs in to the same data. */
const link: Action = [
  'Link the player above as a second account',
  async () =>
    `Linked: ${
      (await BeeAppie.client.linkIdentity(SampleSignIn.tokenFor(player.trim())))
        .identities.length
    } account(s) now sign in to this user`,
];

const unlink: Action = [
  'Unlink the newest account',
  async () => {
    // The last account cannot be unlinked while signed in (sign out instead).
    const newest = [...((await BeeAppie.currentUser())?.identities ?? [])].sort(
      (a, b) => (b.createdAt ?? '').localeCompare(a.createdAt ?? ''),
    )[0];
    if (!newest) return 'No account linked';
    await BeeAppie.client.unlinkIdentity(newest.id);
    return `Unlinked ${newest.subject}`;
  },
];

/** Describe the user, to target announcements and push in the dashboard. */
export const setProperties: Action = [
  'Set user properties (plan, level)',
  async () => {
    await BeeAppie.setUserProperties({ plan: 'gold', level: 7 });
    return 'User properties saved: plan = gold, level = 7';
  },
];

export function AccountPage({ page }: { page: FeatureContext }) {
  const [name, setName] = useState(player);
  return (
    <>
      <Text style={styles.text}>{useStore(status)}</Text>
      {SampleSignIn.available ? null : (
        <Text style={[styles.text, { color: danger }]}>
          {SampleSignIn.howTo}
        </Text>
      )}
      <TextInput
        value={name}
        onChangeText={text => {
          player = text;
          setName(text);
        }}
        placeholder="Player name, e.g. alice"
        style={styles.input}
      />
      {[signIn, signOut, link, unlink, setProperties].map(action => (
        <Button key={action[0]} action={action} page={page} />
      ))}
    </>
  );
}
