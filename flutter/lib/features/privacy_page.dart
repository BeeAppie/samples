import 'package:beeappie_flutter/beeappie_flutter.dart';
import 'package:flutter/material.dart';

import '../sample_ui.dart';

final SampleAction allowAll = ('Allow analytics, sessions and crash reports', () async {
  await BeeAppie.setConsent(Consent.all);
  return 'Analytics, sessions and crash reports allowed';
}, Kind.plain);

/// A ZIP of everything BeeAppie stores about the user, in the app's cache folder: share it, or save it.
final SampleAction export = ('Download my data', () async => 'Your data: ${(await BeeAppie.exportUserData()).split('/').last}', Kind.plain);

final SampleAction erase = ('Erase my analytics (keep the account)', () async {
  await BeeAppie.client.deleteMyEvents();
  await BeeAppie.client.deleteMySessions();
  await BeeAppie.client.deleteMyIssues();
  return 'Events, sessions and error reports erased; the account stays';
}, Kind.plain);

final SampleAction deleteUser = ('Delete my data', () async {
  await BeeAppie.deleteUser();
  return 'Deleted: continuing as a new anonymous user';
}, Kind.danger);

List<Widget> privacyPage(FeatureContext page) => [
      ValueListenableBuilder(valueListenable: status, builder: (_, text, _) => Text(text, style: const TextStyle(fontSize: 13, color: ink))),
      page.button(screen('Ask for consent', BeeAppieScreen.consent, Kind.primary)),
      page.button(allowAll),
      // The ready-made profile screen: name, photo, and the consent switches.
      page.button(screen('Profile and privacy', BeeAppieScreen.profile)),
      page.button(export),
      page.button(erase),
      SampleButton(deleteUser.$1, Kind.danger, () async {
        final confirmed = await showDialog<bool>(
          context: page.context,
          builder: (context) => AlertDialog(
            title: const Text('Delete my data'),
            content: const Text('Everything BeeAppie stores about you is deleted, on the server and on this device.'),
            actions: [
              TextButton(onPressed: () => Navigator.pop(context, false), child: const Text('Cancel', style: TextStyle(color: ink))),
              TextButton(onPressed: () => Navigator.pop(context, true), child: const Text('Delete', style: TextStyle(color: danger))),
            ],
          ),
        );
        if (confirmed == true) await page.run(deleteUser);
      }),
    ];
