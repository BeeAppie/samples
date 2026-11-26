import 'dart:convert';

import 'package:beeappie_flutter/beeappie_flutter.dart';
import 'package:flutter/material.dart';

import '../sample_ui.dart';

/// A "tips" collection (create and publish it under Remote content in the dashboard): the device copy, offline or within 5 minutes of the
/// last check. Raw JSON values here; an app would pass its own fromJson, e.g. `BeeAppie.content.get('tips', Tip.fromJson)`.
Future<String> tips({bool forceRefresh = false}) async {
  final tips = await BeeAppie.content.getValues<Object?>('tips', timeout: const Duration(seconds: 5), forceRefresh: forceRefresh);
  if (tips.items.isEmpty) {
    return tips.isUpToDate
        ? '"tips" has no items: add some under Remote content, then publish'
        : 'No tips on the device yet (offline, or "tips" not published in the dashboard)';
  }
  final texts = tips.items.map((i) => switch (i.value) { String text => text, {'text': String text} => text, final other => jsonEncode(other) });
  return '${tips.items.length} tips, version ${tips.version} (${tips.isUpToDate ? 'checked with BeeAppie' : 'the copy on the device'}): '
      '${texts.join(' · ')}'
      // nextAt: an item scheduled in the dashboard (Available from) arrives then; BeeAppie doesn't send it, or say what it is, before.
      '${tips.nextAt == null ? '' : ' Next tip due ${tips.nextAt!.toLocal()}.'}';
}

List<Widget> remoteContentPage(FeatureContext page) => [
      page.button(('Get the tips', () => tips(), Kind.primary)),
      page.button(('Check again now', () => tips(forceRefresh: true), Kind.plain)),
    ];
