import 'package:beeappie_flutter/beeappie_flutter.dart';
import 'package:flutter/material.dart';

import '../sample_ui.dart';

final SampleAction saveSetting = ('Save a setting (counts launches)', () async {
  final saved = await BeeAppie.userData.get('settings', 'sample');
  final launches = ((saved?['launches'] as num?)?.toInt() ?? 0) + 1;
  await BeeAppie.userData.put('settings', 'sample', {'theme': 'dark', 'launches': launches});
  final sent = await BeeAppie.userData.refresh();
  return 'settings/sample: launches = $launches, '
      '${sent ? 'stored on BeeAppie' : '${await BeeAppie.userData.pendingWrites()} write(s) waiting (signed in? "User data" on?)'}';
}, Kind.primary);

List<Widget> userDataPage(FeatureContext page) => [page.button(saveSetting)];
