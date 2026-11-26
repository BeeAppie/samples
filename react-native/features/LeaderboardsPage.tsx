import React from 'react';
import BeeAppie from '@beeappie/react-native';
import { Button, screen, type Action, type FeatureContext } from '../sampleUi';

export const submitScore: Action = [
  'Submit a random score',
  async () => {
    // Achievements and the score: on the device at once (also offline) and sent in batches with the time each happened;
    // the native UI shows "Achievement unlocked" by itself.
    await BeeAppie.achievements.unlock('first-score');
    await BeeAppie.achievements.increment('five-games');
    // By key, not id, so the same code works with the test and live app keys (all created by Setup › Add the sample's content to Test, in the dashboard).
    const score = Math.floor(Math.random() * 1000) + 1;
    await BeeAppie.leaderboards.submitScore('high-score', score);
    const games = await BeeAppie.achievements.get('five-games');
    const progress = `${games ? `; five games: ${games.progress} of ${games.goal}` : ''}; achievement changes waiting: ${await BeeAppie.achievements.pendingWrites()}`;
    // Only to show the position here: a game would just submit and move on.
    if (!(await BeeAppie.leaderboards.sendNow())) {
      return `Scored ${score}: kept on the device, sent once BeeAppie can be reached (${await BeeAppie.leaderboards.pendingScores()} waiting)${progress}`;
    }
    const best = (await BeeAppie.client.getMyEntries('high-score')).sort((a, b) => a.position - b.position)[0];
    return `Scored ${score}${best ? `: your best is ${best.score}, position ${best.position}` : ''}${progress}`;
  },
  'primary',
];

const removeScore: Action = [
  'Remove my lowest score',
  async () => {
    const lowest = (await BeeAppie.client.getMyEntries('high-score')).sort((a, b) => a.score - b.score)[0];
    if (!lowest) return 'No score to remove';
    await BeeAppie.client.deleteEntry('high-score', lowest.id);
    return `Removed the score ${lowest.score}`;
  },
];

const highScore: Action = [
  'High score leaderboard',
  async () => {
    await BeeAppie.openLeaderboard('high-score');
    return '';
  },
];

export function LeaderboardsPage({ page }: { page: FeatureContext }) {
  // The ready-made screens: every leaderboard, one by key, and the achievements.
  return (
    <>
      {[submitScore, removeScore, screen('Leaderboards', 'rankings'), highScore, screen('Achievements', 'achievements')].map(action => (
        <Button key={action[0]} action={action} page={page} />
      ))}
    </>
  );
}
