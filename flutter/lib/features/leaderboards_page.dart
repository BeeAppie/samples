import 'package:beeappie_flutter/beeappie_flutter.dart';
import 'package:flutter/material.dart';

import '../sample_ui.dart';

final SampleAction submitScore = ('Submit a random score', () async {
  // Achievements and the score: on the device at once (also offline) and sent in batches with the time each happened; the
  // native UI shows "Achievement unlocked" by itself.
  await BeeAppie.achievements.unlock('first-score');
  await BeeAppie.achievements.increment('five-games');
  // By key, not id, so the same code works with the test and live app keys (the dashboard's "Add the sample's content to Test" creates them).
  final score = DateTime.now().millisecond + 1;
  await BeeAppie.leaderboards.submitScore('high-score', score.toDouble());
  final games = await BeeAppie.achievements.get('five-games');
  final progress = '${games == null ? '' : '; five games: ${games.progress} of ${games.goal}'}'
      '; achievement changes waiting: ${await BeeAppie.achievements.pendingWrites()}';
  // Only to show the position here: a game would just submit and move on.
  if (!await BeeAppie.leaderboards.sendNow()) {
    return 'Scored $score: kept on the device, sent once BeeAppie can be reached '
        '(${await BeeAppie.leaderboards.pendingScores()} waiting)$progress';
  }
  final mine = await BeeAppie.client.getMyEntries('high-score');
  final best = mine.isEmpty ? null : mine.reduce((a, b) => a.position <= b.position ? a : b);
  return 'Scored $score${best == null ? '' : ': your best is ${best.score.toInt()}, position ${best.position}'}$progress';
}, Kind.primary);

final SampleAction removeScore = ('Remove my lowest score', () async {
  final entries = await BeeAppie.client.getMyEntries('high-score');
  if (entries.isEmpty) return 'No score to remove';
  final lowest = entries.reduce((a, b) => a.score <= b.score ? a : b);
  await BeeAppie.client.deleteEntry('high-score', lowest.id);
  return 'Removed the score ${lowest.score.toInt()}';
}, Kind.plain);

List<Widget> leaderboardsPage(FeatureContext page) => [
      page.button(submitScore),
      page.button(removeScore),
      // The ready-made screens: every leaderboard, one by key, and the achievements.
      page.button(screen('Leaderboards', BeeAppieScreen.rankings)),
      page.button(('High score leaderboard', () async {
        await BeeAppie.openLeaderboard('high-score');
        return '';
      }, Kind.plain)),
      page.button(screen('Achievements', BeeAppieScreen.achievements)),
    ];
