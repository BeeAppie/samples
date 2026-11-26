import 'package:beeappie_flutter/beeappie_flutter.dart';
import 'package:flutter/material.dart';

import '../sample_ui.dart';

final SampleAction refreshConfig = ('Refresh the config now', () async {
  config.value = await BeeAppie.refreshConfig();
  return 'Config refreshed';
}, Kind.primary);

/// Granted in the dashboard (Users › a user) or from store purchases.
final SampleAction entitlements = ('Check my entitlements', () async {
  final active = (await BeeAppie.refreshEntitlements()).active;
  if (active.isEmpty) return 'No entitlements: grant "premium" to this user in the dashboard, then check again';
  return 'premium: ${await BeeAppie.hasEntitlement('premium')}; active: ${active.map((e) => e.key).join(', ')}';
}, Kind.plain);

List<Widget> remoteConfigPage(FeatureContext page) => [
      // The sample's parameters (the dashboard's "Add the sample's content to Test" creates them), each with the value to use until the first fetch. New values
      // arrive at start, when the user changes and when the app returns to the foreground (BeeAppie.onConfigChanged).
      ValueListenableBuilder(
        valueListenable: config,
        builder: (_, values, _) => Text(
          values == null
              ? 'No config yet'
              : 'welcome_message: ${values.getString('welcome_message', fallback: 'Welcome!')}\n'
                  'new_shop (on for half of the users): ${values.isEnabled('new_shop') ? 'on' : 'off'}\n'
                  'max_lives: ${values.getInt('max_lives', fallback: 3)}',
          style: const TextStyle(fontSize: 13, color: ink),
        ),
      ),
      page.button(refreshConfig),
      page.button(entitlements),
    ];
