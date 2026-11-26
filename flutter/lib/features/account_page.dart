import 'package:beeappie_flutter/beeappie_flutter.dart';
import 'package:flutter/material.dart';

import '../sample_setup.dart';
import '../sample_ui.dart';

/// The player name typed on the Account page.
final player = TextEditingController(text: 'alice');

final SampleAction signIn = ('Sign in as this test player', () async {
  // In a real app: the id token from your login SDK (Sign in with Apple, Google, Firebase…), or a token from your backend.
  final result = await BeeAppie.signIn(SampleSignIn.tokenFor(player.text.trim()));
  return result.merged ? 'Signed in as ${player.text}: this device\'s data was merged into the account' : 'Signed in as ${player.text}';
}, Kind.primary);

final SampleAction signOut = ('Sign out', () async {
  if ((await BeeAppie.currentUser())?.isAnonymous != false) return 'Not signed in';
  return 'Signed out, now ${(await BeeAppie.signOut()).user.username}';
}, Kind.plain);

/// A second account (e.g. Apple and Google) for the same user, so either signs in to the same data.
final SampleAction link = ('Link the player above as a second account', () async {
  final user = await BeeAppie.client.linkIdentity(SampleSignIn.tokenFor(player.text.trim()));
  return 'Linked: ${user.identities.length} account(s) now sign in to this user';
}, Kind.plain);

final SampleAction unlink = ('Unlink the newest account', () async {
  // The last account cannot be unlinked while signed in (sign out instead).
  final identities = [...?(await BeeAppie.currentUser())?.identities]
    ..sort((a, b) => (b.createdAt ?? DateTime(0)).compareTo(a.createdAt ?? DateTime(0)));
  if (identities.isEmpty) return 'No account linked';
  await BeeAppie.client.unlinkIdentity(identities.first.id);
  return 'Unlinked ${identities.first.subject}';
}, Kind.plain);

/// Describe the user, to target announcements and push in the dashboard.
final SampleAction setProperties = ('Set user properties (plan, level)', () async {
  await BeeAppie.setUserProperties({'plan': 'gold', 'level': 7});
  return 'User properties saved: plan = gold, level = 7';
}, Kind.plain);

List<Widget> accountPage(FeatureContext page) => [
      ValueListenableBuilder(valueListenable: status, builder: (_, text, _) => Text(text, style: const TextStyle(fontSize: 13, color: ink))),
      if (!SampleSignIn.available) const Text(SampleSignIn.howTo, style: TextStyle(fontSize: 13, color: danger)),
      TextField(controller: player, decoration: const InputDecoration(labelText: 'Player name', border: OutlineInputBorder())),
      for (final action in [signIn, signOut, link, unlink, setProperties]) page.button(action),
    ];
