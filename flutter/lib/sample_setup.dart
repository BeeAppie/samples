import 'package:flutter/material.dart';
import 'package:shared_preferences/shared_preferences.dart';

import 'local_mode.dart';
import 'sample_ui.dart';

/// Where the sample reports to: the production API and the developer's own test key, pasted when the sample opens
/// ([SampleKey]) or built in: `flutter run --dart-define=APP_KEY=bak_test_…`.
const builtInAppKey = String.fromEnvironment('APP_KEY', defaultValue: local ? localAppKey : '');

/// The app key the developer pastes when the sample first opens (from the dashboard: their app's settings › Setup › App keys), kept in
/// the sample's own preferences on this device. The same texts in every sample.
class SampleKey {
  static const title = 'Connect the sample to your app';
  static const message = "Paste your app's test key. In the BeeAppie dashboard: your app's settings (the gear next to its name) › Setup › App keys. It is kept on this device only. Or build it in: flutter run --dart-define=APP_KEY=bak_test_… "
      '"Add the sample\'s content to Test" on the same page gives the sample its leaderboard, achievements and remote config.';
  static const placeholder = 'bak_test_…';
  static const _preference = 'beeappie-sample-key';

  /// The app the sample reports to: the build's key, else the one pasted on this device. Null until the developer gives one.
  static Future<String?> appKey() async {
    if (builtInAppKey.isNotEmpty) return builtInAppKey;
    final saved = (await SharedPreferences.getInstance()).getString(_preference)?.trim();
    return saved == null || saved.isEmpty ? null : saved;
  }

  /// Why the text is not an app key, or null when it is one.
  static String? check(String key) {
    key = key.trim();
    if (key.isEmpty) return 'Paste the key first.';
    if (key.startsWith('sk_') || key.startsWith('bu_')) {
      return "That is a secret server or upload key: never put it in an app. Paste the app's test key (bak_test_…).";
    }
    if (!key.startsWith('bak_') || key.length < 12 || key.contains(RegExp(r'\s'))) {
      return "That doesn't look like an app key. They start with bak_test_ (or bak_live_).";
    }
    return null;
  }

  /// Keeps the key on this device. Returns [check]'s message, or null when saved.
  static Future<String?> save(String key) async {
    final problem = check(key);
    if (problem != null) return problem;
    await (await SharedPreferences.getInstance()).setString(_preference, key.trim());
    return null;
  }

  /// The button that forgets a pasted key ([canChange]).
  static const change = 'Use another key';

  /// After [change]: BeeAppie started with the old key, so the new one needs the next launch.
  static const forgotten = 'Key forgotten. Close the sample and open it again to paste another one.';

  /// Which key the sample uses and where it came from, for the home page and the self test, e.g.
  /// "Test key bak_test_5fb5…5802 · pasted on this device". Null before a key is given; set by [use].
  static final inUse = ValueNotifier<String?>(null);

  /// Whether [change] applies: the key was pasted, not built in.
  static bool get canChange => builtInAppKey.isEmpty && inUse.value != null && inUse.value != forgotten;

  /// Remembers which key BeeAppie started with, for [inUse].
  static void use(String key) {
    final kind = key.startsWith('bak_live_') ? 'Live key' : 'Test key';
    final source = local && key == localAppKey
        ? localKeySource
        : builtInAppKey.isNotEmpty ? 'built in (rebuild to change it)' : 'pasted on this device';
    inUse.value = '$kind ${short(key)} · $source';
  }

  /// The start and end of a key, enough to match it with the dashboard's.
  static String short(String key) => key.length > 21 ? '${key.substring(0, 13)}…${key.substring(key.length - 4)}' : key;

  /// Forgets the pasted key: the sample asks again at the next launch.
  static Future<void> forget() async => (await SharedPreferences.getInstance()).remove(_preference);
}

/// Signing in, which needs a token only your backend or a sign-in provider (Apple, Google, Firebase…) can make. The samples
/// leave it out (https://beeappie.com/docs/sign-in shows how).
class SampleSignIn {
  static const howTo = "Signing in needs a token from your backend or a sign-in provider (Apple, Google, Firebase…), which a sample can't make. "
      'See https://beeappie.com/docs/sign-in.';

  static const available = local;

  static String tokenFor(String player) => available ? localSignInToken(player) : throw SetupNeeded(howTo);
}

/// A step that needs something set up first (the sample's content, sign-in): the self test says it as SETUP, not as a failure.
class SetupNeeded implements Exception {
  SetupNeeded(this.message);
  final String message;

  static const addContent = 'In the dashboard: your app\'s settings › Setup › "Add the sample\'s content to Test" (or create it yourself).';

  @override
  String toString() => message;
}

/// Shown at the first launch without an app key: the developer pastes their app's test key, kept on the device.
class KeyPage extends StatefulWidget {
  const KeyPage({required this.connected, super.key});

  /// Called with the saved key.
  final void Function(String key) connected;

  @override
  State<KeyPage> createState() => _KeyPageState();
}

class _KeyPageState extends State<KeyPage> {
  final _key = TextEditingController();
  String? _problem;

  @override
  Widget build(BuildContext context) => Scaffold(
        body: SafeArea(
          child: ListView(padding: const EdgeInsets.all(24), children: [
            const Text(SampleKey.title, style: TextStyle(fontSize: 22, fontWeight: FontWeight.bold, color: ink)),
            const SizedBox(height: 16),
            const Text(SampleKey.message, style: TextStyle(fontSize: 14, color: muted)),
            const SizedBox(height: 16),
            TextField(
              controller: _key,
              autocorrect: false,
              decoration: const InputDecoration(hintText: SampleKey.placeholder, border: OutlineInputBorder()),
            ),
            const SizedBox(height: 16),
            SampleButton('Connect', Kind.primary, () async {
              final problem = await SampleKey.save(_key.text);
              setState(() => _problem = problem);
              if (problem == null) widget.connected(_key.text.trim());
            }),
            if (_problem != null) ...[
              const SizedBox(height: 16),
              Text(_problem!, style: const TextStyle(fontSize: 14, color: danger)),
            ],
          ]),
        ),
      );
}
