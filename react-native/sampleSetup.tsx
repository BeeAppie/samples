import React, { useState } from 'react';
import { ScrollView, Text, TextInput, StyleSheet } from 'react-native';
import AsyncStorage from '@react-native-async-storage/async-storage';
import { APP_KEY } from './sampleConfig';
import {
  LOCAL,
  LOCAL_APP_KEY,
  LOCAL_KEY_SOURCE,
  localSignInToken,
} from './sampleMode';
import {
  SampleButton,
  cardBorder,
  cream,
  danger,
  ink,
  muted,
} from './sampleUi';

/**
 * The app key the developer pastes when the sample first opens (from the dashboard: their app's settings › Setup › App keys), kept in
 * the sample's own storage on this device. The same texts in every sample.
 */
export const SampleKey = {
  title: 'Connect the sample to your app',
  message:
    "Paste your app's test key. In the BeeAppie dashboard: your app's settings (the gear next to its name) › Setup › App keys. It is kept on this device only. Or build it in: APP_KEY in sampleConfig.ts. " +
    '"Add the sample\'s content to Test" on the same page gives the sample its leaderboard, achievements and remote config.',
  placeholder: 'bak_test_…',
  storageKey: 'beeappie-sample-key',

  /** The app the sample reports to: sampleConfig.ts's, else the one pasted here. */
  async appKey(): Promise<string | undefined> {
    if (APP_KEY) return APP_KEY;
    const saved = (await AsyncStorage.getItem(SampleKey.storageKey))?.trim();
    return saved || LOCAL_APP_KEY;
  },

  /** Why the text is not an app key, or undefined when it is one. */
  check(key: string): string | undefined {
    key = key.trim();
    if (!key) return 'Paste the key first.';
    if (key.startsWith('sk_') || key.startsWith('bu_'))
      return "That is a secret server or upload key: never put it in an app. Paste the app's test key (bak_test_…).";
    if (!key.startsWith('bak_') || key.length < 12 || /\s/.test(key))
      return "That doesn't look like an app key. They start with bak_test_ (or bak_live_).";
    return undefined;
  },

  /** Keeps the key on this device. Returns check's message, or undefined when saved. */
  async save(key: string): Promise<string | undefined> {
    const problem = SampleKey.check(key);
    if (problem) return problem;
    await AsyncStorage.setItem(SampleKey.storageKey, key.trim());
    return undefined;
  },

  /** The button that forgets a pasted key (canChange). */
  change: 'Use another key',

  /** After change: BeeAppie started with the old key, so the new one needs the next launch. */
  forgotten:
    'Key forgotten. Close the sample and open it again to paste another one.',

  /**
   * Which key the sample uses and where it came from, for the home page and the self test, e.g.
   * "Test key bak_test_5fb5…5802 · pasted on this device". Undefined before a key is given; set by remember.
   */
  inUse: undefined as string | undefined,

  /** Whether change applies: the key was pasted, not built in. */
  canChange: false,

  /** Remembers which key BeeAppie started with, for inUse. */
  remember(key: string) {
    const kind = key.startsWith('bak_live_') ? 'Live key' : 'Test key';
    const local = !APP_KEY && LOCAL && key === LOCAL_APP_KEY;
    const source = APP_KEY
      ? 'built in (rebuild to change it)'
      : local
      ? LOCAL_KEY_SOURCE
      : 'pasted on this device';
    SampleKey.inUse = `${kind} ${SampleKey.short(key)} · ${source}`;
    SampleKey.canChange = !APP_KEY && !local;
  },

  /** The start and end of a key, enough to match it with the dashboard's. */
  short: (key: string) =>
    key.length > 21 ? `${key.slice(0, 13)}…${key.slice(-4)}` : key,

  /** Forgets the pasted key: the sample asks again at the next launch. */
  forget: () => AsyncStorage.removeItem(SampleKey.storageKey),
};

/**
 * Signing in, which needs a token only your backend or a sign-in provider (Apple, Google, Firebase…) can make. The samples
 * leave it out (https://beeappie.com/docs/sign-in shows how).
 */
export const SampleSignIn = {
  howTo:
    "Signing in needs a token from your backend or a sign-in provider (Apple, Google, Firebase…), which a sample can't make. " +
    'See https://beeappie.com/docs/sign-in.',
  available: LOCAL,
  tokenFor(player: string): string {
    if (!SampleSignIn.available) throw new SetupNeeded(SampleSignIn.howTo);
    return localSignInToken(player);
  },
};

/** A step that needs something set up first (the sample's content, sign-in): the self test says it as SETUP, not as a failure. */
export class SetupNeeded extends Error {
  static readonly addContent =
    'In the dashboard: your app\'s settings › Setup › "Add the sample\'s content to Test" (or create it yourself).';
}

/** Shown at the first launch without an app key: the developer pastes their app's test key, kept on the device. */
export function KeyScreen({ connected }: { connected: (key: string) => void }) {
  const [key, setKey] = useState('');
  const [problem, setProblem] = useState<string>();
  return (
    <ScrollView contentContainerStyle={styles.page}>
      <Text style={styles.title}>{SampleKey.title}</Text>
      <Text style={styles.message}>{SampleKey.message}</Text>
      <TextInput
        style={styles.input}
        value={key}
        onChangeText={setKey}
        placeholder={SampleKey.placeholder}
        autoCapitalize="none"
        autoCorrect={false}
      />
      <SampleButton
        title="Connect"
        kind="primary"
        onPress={async () => {
          const found = await SampleKey.save(key);
          setProblem(found);
          if (!found) connected(key.trim());
        }}
      />
      {problem ? <Text style={styles.problem}>{problem}</Text> : null}
    </ScrollView>
  );
}

const styles = StyleSheet.create({
  page: { padding: 24, gap: 16, backgroundColor: cream, flexGrow: 1 },
  title: { fontSize: 22, fontWeight: 'bold', color: ink },
  message: { fontSize: 14, color: muted },
  input: {
    borderWidth: 1,
    borderColor: cardBorder,
    borderRadius: 8,
    padding: 12,
    backgroundColor: 'white',
    color: ink,
  },
  problem: { fontSize: 14, color: danger },
});
