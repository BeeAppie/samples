import { formatScore, isBetterScore } from '@beeappie/react-native';

// Leaderboards where lower is better, and scores shown as times.
test('times read as a race clock, numbers are left to the app', () => {
  expect(formatScore('Time', 83450)).toBe('1:23.45');
  expect(formatScore('Time', 3723459)).toBe('1:02:03.45');
  expect(formatScore('Time', -1500)).toBe('-0:01.50');
  expect(formatScore('Number', 1234.5)).toBeNull();
});

test('on a time leaderboard the lower score is better', () => {
  expect(isBetterScore({ order: 'LowerIsBetter' }, 61200, 65000)).toBe(true);
  expect(isBetterScore({}, 61200, 65000)).toBe(false);
});
