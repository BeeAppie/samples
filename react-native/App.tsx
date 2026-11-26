import React, { useEffect, useRef, useState } from 'react';
import {
  BackHandler,
  Platform,
  Pressable,
  ScrollView,
  StatusBar,
  StyleSheet,
  Text,
  View,
} from 'react-native';
import { SafeAreaProvider, SafeAreaView } from 'react-native-safe-area-context';
import BeeAppie, { PromoBanner } from '@beeappie/react-native';
import {
  API_URL,
  CRASH_AFTER_SELF_TEST,
  SELF_TEST_AT_LAUNCH,
} from './sampleConfig';
import { localApiUrl } from './sampleMode';
import { KeyScreen, SampleKey } from './sampleSetup';
import {
  Card,
  FeaturePage,
  Logo,
  SampleButton,
  cardBorder,
  config,
  ink,
  lines,
  log,
  muted,
  refreshStatus,
  sand,
  status,
  styles as ui,
  useStore,
  type Feature,
  type FeatureContext,
} from './sampleUi';
import { AccountPage } from './features/AccountPage';
import { AnalyticsPage, crash } from './features/AnalyticsPage';
import { LeaderboardsPage } from './features/LeaderboardsPage';
import { PollsPage } from './features/PollsPage';
import { PrivacyPage } from './features/PrivacyPage';
import { PromosPage } from './features/PromosPage';
import { RemoteConfigPage } from './features/RemoteConfigPage';
import { RemoteContentPage } from './features/RemoteContentPage';
import { SelfTestPage, runSelfTest } from './features/SelfTestPage';
import { SupportPage } from './features/SupportPage';
import { SurveysPage } from './features/SurveysPage';
import { UserDataPage } from './features/UserDataPage';

/** That is the whole integration: the user, sessions and crash capture start automatically. */
function startBeeAppie(appKey: string) {
  // Undefined in the public samples: the SDK's own API, production.
  const baseUrl = API_URL || localApiUrl(Platform.OS);
  SampleKey.remember(appKey);
  BeeAppie.start(appKey, baseUrl ? { baseUrl } : {});
}

/** Every result of this session, whichever page it came from. */
function ActivityPage(_: { page: FeatureContext }) {
  const entries = useStore(lines);
  return (
    <Text style={ui.log}>
      {entries.length
        ? entries.join('\n')
        : 'Nothing yet: what the feature pages do shows up here.'}
    </Text>
  );
}

/** Every feature, by group: the same groups, names and order in every BeeAppie sample. Each has its page in features/. */
const features: Feature[] = [
  {
    group: 'Users',
    icon: '👤',
    title: 'Account',
    line: 'Sign in, link accounts, user properties',
    about:
      'Users start anonymous on each device. Sign in with the same player name on another device: both share scores, chats and votes.',
    file: 'features/AccountPage.tsx',
    Page: AccountPage,
  },
  {
    group: 'Users',
    icon: '🔒',
    title: 'Privacy',
    line: 'Consent, download or delete my data',
    about:
      'Nothing is collected until the user allows it. The profile screen lets them change their mind.',
    file: 'features/PrivacyPage.tsx',
    Page: PrivacyPage,
  },
  {
    group: 'Users',
    icon: '💾',
    title: 'User data',
    line: 'Private settings and saves, synced',
    about:
      'Private JSON per user, kept on the device and synced, e.g. settings or saved games. Needs a signed-in user and the app\'s "User data" switch.',
    file: 'features/UserDataPage.tsx',
    Page: UserDataPage,
  },
  {
    group: 'Measure',
    icon: '📈',
    title: 'Analytics and errors',
    line: 'Events, handled errors, crashes',
    about:
      'Events are sent together, every 30 seconds or when the app goes to the background. Screens and steps form the trail shown with each error.',
    file: 'features/AnalyticsPage.tsx',
    Page: AnalyticsPage,
  },
  {
    group: 'Measure',
    icon: '🎛️',
    title: 'Remote config and entitlements',
    line: 'Values, flags and unlocks from the dashboard',
    about:
      'Values and flags change from the dashboard without a new release. Entitlements unlock paid features: store purchases, or grants made in the dashboard.',
    file: 'features/RemoteConfigPage.tsx',
    Page: RemoteConfigPage,
  },
  {
    group: 'Measure',
    icon: '📰',
    title: 'Remote content',
    line: 'Lists your team edits in the dashboard',
    about:
      'Lists your team writes in the dashboard (Remote content) and the app downloads when it asks: everything the first time, then only what changed.',
    file: 'features/RemoteContentPage.tsx',
    Page: RemoteContentPage,
  },
  {
    group: 'Engage',
    icon: '🏆',
    title: 'Leaderboards and achievements',
    line: 'Scores, rankings, unlocks',
    about:
      'Scores come from your app\'s code: this submits a random score to "high-score", unlocks "First score" and moves "Five games" along (all created by Setup › Add the sample\'s content to Test, in the dashboard).',
    file: 'features/LeaderboardsPage.tsx',
    Page: LeaderboardsPage,
  },
  {
    group: 'Engage',
    icon: '🗳️',
    title: 'Polls and announcements',
    line: 'Votes and news from your team',
    about:
      'Ready-made screens for what your team posts in the dashboard: polls the users vote in, and news and announcements.',
    file: 'features/PollsPage.tsx',
    Page: PollsPage,
  },
  {
    group: 'Engage',
    icon: '⭐',
    title: 'Feature surveys',
    line: 'One question, inline or over the screen',
    about:
      'One question about a feature, set up in the dashboard (Surveys) and shown by key: inline here, or as a card over the screen. Each install is asked once (these two again a day later); a low answer with a comment arrives under Feedback.',
    file: 'features/SurveysPage.tsx',
    Page: SurveysPage,
  },
  {
    group: 'Engage',
    icon: '📣',
    title: 'Promos',
    line: 'Your other apps: card, fullscreen, banner',
    about:
      "Your company's other apps, once their promo is approved in the dashboard (App › Promos). The card takes no space when there is nothing to show; a fullscreen shows at most every few minutes, never on the first launch.",
    file: 'features/PromosPage.tsx',
    Page: PromosPage,
  },
  {
    group: 'Support',
    icon: '💬',
    title: 'Support and feedback',
    line: 'Chat with your team, feedback',
    about:
      'Ready-made support chat and feedback, or the client API under them: start a conversation with a message, rename it, close it.',
    file: 'features/SupportPage.tsx',
    Page: SupportPage,
  },
  {
    group: 'Tools',
    icon: '🧪',
    title: 'Self test',
    line: 'Try every feature at once, check the connection',
    about:
      'Every feature without a screen, in turn: the results say which worked. Or just check that the app reaches BeeAppie.',
    file: 'features/SelfTestPage.tsx',
    Page: SelfTestPage,
  },
  {
    group: 'Tools',
    icon: '📜',
    title: 'Activity',
    line: 'Everything the sample did this session',
    about:
      'Every result of this session, newest first, whichever page it came from.',
    Page: ActivityPage,
  },
];

/**
 * Your app's test key: in sampleConfig.ts, or pasted when the sample first opens (KeyScreen).
 */
export default function App() {
  // Undefined while the saved key is read; null when there is none yet.
  const [appKey, setAppKey] = useState<string | null>();
  useEffect(() => {
    SampleKey.appKey().then(key => {
      if (key) startBeeAppie(key);
      setAppKey(key ?? null);
    });
  }, []);
  if (appKey === undefined) return null;
  return (
    <SafeAreaProvider>
      {appKey ? (
        <Sample />
      ) : (
        <SafeAreaView style={ui.page} edges={['top', 'bottom']}>
          <StatusBar barStyle="dark-content" />
          <KeyScreen
            connected={key => {
              startBeeAppie(key);
              setAppKey(key);
            }}
          />
        </SafeAreaView>
      )}
    </SafeAreaProvider>
  );
}

function Sample() {
  const [open, setOpen] = useState<Feature>();
  const homeScroll = useRef(0);

  useEffect(() => {
    BeeAppie.onUserChanged = () => {
      refreshStatus();
    };
    // New values arrive at start, when the user changes and when the app returns to the foreground.
    BeeAppie.onConfigChanged = values => config.set(values);
    (async () => {
      await BeeAppie.ensureStarted();
      config.set(await BeeAppie.config());
      await refreshStatus();
      if (SELF_TEST_AT_LAUNCH || CRASH_AFTER_SELF_TEST) await runSelfTest(log);
      if (CRASH_AFTER_SELF_TEST) crash();
    })();
  }, []);

  // Android's back button closes the page before it leaves the app.
  useEffect(() => {
    if (!open) {
      // The screen goes into the trail sent with errors and crashes.
      BeeAppie.screen('Home');
      return;
    }
    const subscription = BackHandler.addEventListener(
      'hardwareBackPress',
      () => {
        setOpen(undefined);
        return true;
      },
    );
    return () => subscription.remove();
  }, [open]);

  return (
    <SafeAreaView style={ui.page} edges={['top', 'bottom']}>
      <StatusBar barStyle="dark-content" />
      {open ? (
        <FeaturePage feature={open} onBack={() => setOpen(undefined)} />
      ) : (
        <>
          <ScrollView
            contentContainerStyle={styles.content}
            contentOffset={{ x: 0, y: homeScroll.current }}
            onScroll={event =>
              (homeScroll.current = event.nativeEvent.contentOffset.y)
            }
            scrollEventThrottle={100}
          >
            <View style={styles.header}>
              <Logo />
              <View>
                <Text style={styles.brand}>BeeAppie</Text>
                <Text style={styles.subtitle}>React Native sample</Text>
              </View>
            </View>
            <StatusCard />
            {[...new Set(features.map(f => f.group))].map(group => (
              <View key={group} style={styles.group}>
                <Text style={styles.groupTitle}>{group.toUpperCase()}</Text>
                <Card flush>
                  {features
                    .filter(f => f.group === group)
                    .map((feature, index) => (
                      <View key={feature.title}>
                        {index > 0 && <View style={styles.divider} />}
                        <Pressable
                          onPress={() => setOpen(feature)}
                          style={({ pressed }) => [
                            styles.row,
                            pressed && { opacity: 0.6 },
                          ]}
                        >
                          <View style={styles.icon}>
                            <Text style={styles.iconText}>{feature.icon}</Text>
                          </View>
                          <View style={styles.rowText}>
                            <Text style={styles.rowTitle}>{feature.title}</Text>
                            <Text style={styles.rowLine}>{feature.line}</Text>
                          </View>
                          <Text style={styles.chevron}>›</Text>
                        </Pressable>
                      </View>
                    ))}
                </Card>
              </View>
            ))}
          </ScrollView>
          {/* A banner at the bottom, as where an ad banner would go. */}
          <PromoBanner />
        </>
      )}
    </SafeAreaView>
  );
}

function StatusCard() {
  const text = useStore(status);
  const [keyForgotten, setKeyForgotten] = useState(false);
  const values = useStore(config);
  // The app's status, set in the dashboard (App status).
  const appStatus = values?.status.maintenanceMessage
    ? `Maintenance: ${values.status.maintenanceMessage}`
    : values?.status.updateRequired
    ? `Please update to version ${values.status.minimumVersion} to keep using the app.`
    : values?.status.updateAvailable
    ? `Version ${values.status.latestVersion} is available.`
    : undefined;
  return (
    <Card>
      {/* Remote config: values the dashboard changes without a new release. */}
      {values && (
        <Text style={styles.welcome}>
          {values.getString('welcome_message') ?? 'Welcome!'}
        </Text>
      )}
      <Text style={styles.status}>{text}</Text>
      {appStatus && <Text style={styles.banner}>{appStatus}</Text>}
      {/* Which app key the sample uses, in case you don't remember; a pasted one can be swapped. */}
      <Text style={styles.key}>
        {keyForgotten ? SampleKey.forgotten : SampleKey.inUse}
      </Text>
      {SampleKey.canChange && !keyForgotten && (
        <SampleButton
          title={SampleKey.change}
          onPress={() => {
            SampleKey.forget();
            setKeyForgotten(true);
          }}
        />
      )}
    </Card>
  );
}

const styles = StyleSheet.create({
  content: { padding: 16, gap: 12 },
  header: {
    flexDirection: 'row',
    alignItems: 'center',
    gap: 12,
    marginTop: 8,
    marginBottom: 4,
  },
  brand: { fontSize: 22, fontWeight: '700', color: ink },
  subtitle: { fontSize: 13, color: muted },
  welcome: { fontSize: 16, fontWeight: '600', color: ink },
  status: { fontSize: 13, color: muted },
  key: { fontSize: 12, color: muted },
  banner: {
    backgroundColor: '#FFF4D6',
    color: '#5C3D00',
    padding: 12,
    borderRadius: 8,
    overflow: 'hidden',
  },
  group: { gap: 8, marginTop: 8 },
  groupTitle: { fontSize: 13, fontWeight: '600', color: muted, marginLeft: 4 },
  divider: { height: 1, marginLeft: 60, backgroundColor: cardBorder },
  row: {
    flexDirection: 'row',
    alignItems: 'center',
    gap: 12,
    paddingHorizontal: 12,
    paddingVertical: 10,
  },
  icon: {
    width: 36,
    height: 36,
    borderRadius: 8,
    backgroundColor: sand,
    alignItems: 'center',
    justifyContent: 'center',
  },
  iconText: { fontSize: 18 },
  rowText: { flex: 1 },
  rowTitle: { fontSize: 15, fontWeight: '600', color: ink },
  rowLine: { fontSize: 12, color: muted },
  chevron: { fontSize: 22, color: muted },
});
