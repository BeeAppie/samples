// Not part of BeeAppie: the sample's look and frame, shared by the home page and the feature pages (features/).
import React, { useEffect, useState, useSyncExternalStore } from 'react';
import { Platform, Pressable, ScrollView, StyleSheet, Text, View } from 'react-native';
import BeeAppie, { type BeeAppieScreen, type RemoteConfig } from '@beeappie/react-native';

// BeeAppie's colors, as on the website.
export const honey = '#F5B301';
export const ink = '#1F1B16';
export const muted = '#6E6758';
export const cream = '#FAF8F3';
export const sand = '#F3EFE6';
export const cardBorder = '#ECE6D9';
export const danger = '#B42318';
export const dangerLight = '#FDE2E1';

/** A value the pages read and follow. */
function store<T>(initial: T) {
  let value = initial;
  const listeners = new Set<() => void>();
  return {
    get: () => value,
    set(next: T) {
      value = next;
      listeners.forEach(listener => listener());
    },
    subscribe(listener: () => void) {
      listeners.add(listener);
      return () => {
        listeners.delete(listener);
      };
    },
  };
}

export function useStore<T>(source: ReturnType<typeof store<T>>): T {
  return useSyncExternalStore(source.subscribe, source.get);
}

/** Every result of the session, newest first, for the Activity page. */
export const lines = store<string[]>([]);
/** Who the user is, and the remote config: the home page's status card and a few pages show them. */
export const status = store('Connecting…');
export const config = store<RemoteConfig | undefined>(undefined);

/** What the sample did, on screen and in the console (`[BeeAppieSample]`, to check runs from the command line). */
export function log(message: string): string {
  if (!message) return '';
  console.log(`[BeeAppieSample] ${message}`);
  const line = `${new Date().toTimeString().slice(0, 8)} ${message}`;
  lines.set([line, ...lines.get()]);
  return line;
}

export async function refreshStatus() {
  // No user until one is needed (consent, sign-in, chat…): not a connection problem by itself.
  const user = await BeeAppie.currentUser();
  const consent = await BeeAppie.consent();
  const onOff = (value?: boolean) => (value ? 'on' : 'off');
  status.set(
    !user
      ? 'No user yet: allow analytics, sign in or open a screen'
      : `${user.username} · ${
          user.identities.length === 0
            ? 'anonymous'
            : `signed in as ${user.identities.map(i => i.subject).join(', ')}`
        }\n` +
          `Analytics ${onOff(consent.eventPermission)} · Sessions ${onOff(
            consent.sessionPermission,
          )} · Crash reports ${onOff(consent.issuesPermission)}`,
  );
}

export type Kind = 'primary' | 'plain' | 'danger';
/** A button: what it says, what it does (its result shows under the buttons), and how it looks. */
export type Action = [string, () => Promise<string>, Kind?];

/** Opens one of BeeAppie's ready-made screens. */
export const screen = (
  label: string,
  name: BeeAppieScreen,
  kind: Kind = 'plain',
): Action => [
  label,
  async () => {
    await BeeAppie.openScreen(name);
    return '';
  },
  kind,
];

/** Runs one action: its result, or what went wrong, goes to `report`. */
export async function run([title, work]: Action, report: (line: string) => void) {
  try {
    report(await work());
  } catch (error) {
    report(`${title} failed: ${error instanceof Error ? error.message : String(error)}`);
  }
}

/** What a feature page's buttons use: run an action and show its result under the buttons (and in Activity). */
export type FeatureContext = {
  log: (message: string) => void;
  run: (action: Action) => Promise<void>;
};

/** A feature of the home page, with its page. */
export type Feature = {
  group: string;
  icon: string;
  title: string;
  /** The line under the title on the home page. */
  line: string;
  /** What the feature does, at the top of its page. */
  about: string;
  /** The page's file, under example/ (none for Activity). */
  file?: string;
  /** What the page's card holds. */
  Page: (props: { page: FeatureContext }) => React.ReactElement;
};

/** A feature's page: a back row with its title, what it does, a card with its buttons, their results, and its code's file. */
export function FeaturePage({ feature, onBack }: { feature: Feature; onBack: () => void }) {
  const [results, setResults] = useState<string[]>([]);
  useEffect(() => {
    // The screen goes into the trail sent with errors and crashes.
    BeeAppie.screen(feature.title);
  }, [feature]);
  const page: FeatureContext = {
    log: message => {
      const line = log(message);
      if (line) setResults(previous => [line, ...previous]);
    },
    run: async action => {
      await run(action, page.log);
      await refreshStatus();
    },
  };
  return (
    <View style={styles.page}>
      <View style={styles.bar}>
        <Pressable onPress={onBack} hitSlop={12} style={styles.back}>
          <Text style={styles.backText}>←</Text>
        </Pressable>
        <Text style={styles.barTitle} numberOfLines={1}>
          {feature.title}
        </Text>
      </View>
      <ScrollView contentContainerStyle={styles.content}>
        <Text style={styles.about}>{feature.about}</Text>
        <Card>
          <feature.Page page={page} />
        </Card>
        {results.length > 0 && (
          <Card>
            <Text style={styles.resultsTitle}>Results</Text>
            <Text style={styles.results}>{results.join('\n')}</Text>
          </Card>
        )}
        {feature.file && (
          <Text style={styles.code}>Code: {feature.file}</Text>
        )}
      </ScrollView>
    </View>
  );
}

export function Card({ children, flush }: { children: React.ReactNode; flush?: boolean }) {
  return <View style={[styles.card, flush && styles.cardFlush]}>{children}</View>;
}

export function Button({ action, page }: { action: Action; page: FeatureContext }) {
  return <SampleButton title={action[0]} kind={action[2]} onPress={() => page.run(action)} />;
}

export function SampleButton({ title, kind = 'plain', onPress }: { title: string; kind?: Kind; onPress: () => void }) {
  return (
    <Pressable
      onPress={onPress}
      style={({ pressed }) => [
        styles.button,
        kind === 'primary' && styles.primary,
        kind === 'danger' && styles.danger,
        pressed && styles.pressed,
      ]}
    >
      <Text style={[styles.buttonText, kind === 'danger' && { color: danger }]}>{title}</Text>
    </Pressable>
  );
}

/** BeeAppie's logo: a honey hexagon (three turned bars, so the sample needs no SVG library) with three lines. */
export function Logo() {
  return (
    <View style={styles.logo}>
      {[0, 60, -60].map(angle => (
        <View key={angle} style={[styles.hexagonBar, { transform: [{ rotate: `${angle}deg` }] }]} />
      ))}
      <View style={[styles.logoLine, { width: 15 }]} />
      <View style={[styles.logoLine, { width: 15 }]} />
      <View style={[styles.logoLine, { width: 10 }]} />
    </View>
  );
}

export const styles = StyleSheet.create({
  page: { flex: 1, backgroundColor: cream },
  content: { padding: 16, gap: 16 },
  bar: { flexDirection: 'row', alignItems: 'center', paddingHorizontal: 8, paddingVertical: 8, gap: 8 },
  back: { padding: 8 },
  backText: { fontSize: 24, color: ink },
  barTitle: { flex: 1, fontSize: 19, fontWeight: '600', color: ink },
  logo: { width: 40, height: 40, alignItems: 'center', justifyContent: 'center', gap: 3 },
  hexagonBar: { position: 'absolute', width: 36, height: 21, backgroundColor: honey, borderRadius: 2 },
  logoLine: { height: 3.5, borderRadius: 2, backgroundColor: ink },
  card: {
    backgroundColor: 'white',
    borderColor: cardBorder,
    borderWidth: 1,
    borderRadius: 12,
    padding: 16,
    gap: 8,
  },
  cardFlush: { padding: 0, gap: 0 },
  about: { fontSize: 13, color: muted },
  text: { fontSize: 13, color: ink },
  centered: { alignSelf: 'center' },
  resultsTitle: { fontSize: 15, fontWeight: '600', color: ink },
  results: { fontSize: 12, color: ink },
  code: { fontSize: 12, color: muted, paddingHorizontal: 4 },
  input: {
    borderColor: '#DDD5C4',
    borderWidth: 1,
    borderRadius: 8,
    paddingHorizontal: 12,
    paddingVertical: 10,
    color: ink,
  },
  button: {
    backgroundColor: sand,
    borderRadius: 8,
    paddingVertical: 12,
    paddingHorizontal: 12,
    alignItems: 'center',
  },
  primary: { backgroundColor: honey },
  danger: { backgroundColor: dangerLight },
  pressed: { opacity: 0.7 },
  buttonText: { color: ink, fontSize: 15, fontWeight: '500', textAlign: 'center' },
  log: { fontFamily: Platform.OS === 'ios' ? 'Menlo' : 'monospace', fontSize: 11, color: ink },
});
