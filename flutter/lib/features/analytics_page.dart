import 'dart:async';
import 'dart:ffi' show Int32, Pointer, Int32Pointer;

import 'package:beeappie_flutter/beeappie_flutter.dart';
import 'package:flutter/material.dart';

import '../sample_ui.dart';

final SampleAction trackEvent = ('Track an event', () async {
  BeeAppie.trackEvent('sample_button_tapped', properties: {'screen': 'analytics'});
  return 'Event queued: it is sent with the next batch';
}, Kind.primary);

final SampleAction reportError = ('Report a handled error (with a trail)', () async {
  // Steps of your own join the trail of screens and events shown with the error in the dashboard.
  BeeAppie.addBreadcrumb('Opened the checkout');
  BeeAppie.addBreadcrumb('Tapped Pay');
  try {
    throw const FormatException('Something went wrong in the sample');
  } catch (error, stack) {
    BeeAppie.reportError(error, stack, {'cart_items': '3'});
  }
  return 'Error reported, with a trail';
}, Kind.plain);

final SampleAction uncaught = ('An uncaught Dart error', () async {
  // Reported by BeeAppie's handler of uncaught errors; the app carries on.
  unawaited(Future<void>(() => throw StateError('Uncaught sample error')));
  await Future<void>.delayed(const Duration(milliseconds: 300));
  return 'Thrown: Flutter reports it and carries on';
}, Kind.plain);

final SampleAction flush = ('Send queued events and reports now', () async {
  await BeeAppie.flush();
  return 'Sent';
}, Kind.plain);

final SampleAction nativeCrash = ('Crash in native code (sent on next launch)', () async {
  crashApp('native');
  return '';
}, Kind.danger);

List<Widget> analyticsPage(FeatureContext page) => [for (final action in [trackEvent, reportError, uncaught, flush, nativeCrash]) page.button(action)];

/// A Dart error ends nothing (Flutter reports it and carries on); `native` writes through a null pointer, as a bug in
/// native code (a plugin, FFI) would, and the app crashes.
void crashApp(String kind) {
  BeeAppie.addBreadcrumb('Crashing: $kind');
  if (kind == 'dart') throw StateError('Sample crash from the Flutter sample');
  Pointer<Int32>.fromAddress(0).value = 42;
}
