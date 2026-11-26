// A stand-in for BeeAppie's native module, which only exists in a built app: every call succeeds and returns nothing much.
const { NativeModules } = require('react-native');

const answers = {
  ensureStarted: true,
  getToken: 'token',
  currentUser: null,
  consent: '{}',
  config: '{}',
  refreshConfig: '{}',
  chatIsConnected: false,
};

NativeModules.BeeAppie = new Proxy(
  { addListener: jest.fn(), removeListeners: jest.fn() },
  {
    get: (target, name) =>
      name in target ? target[name] : (target[name] = jest.fn(() => Promise.resolve(answers[name] ?? null))),
  },
);

// No network in tests: calls to the API fail at once, as offline.
global.fetch = jest.fn(() => Promise.reject(new Error('offline in tests')));

// The pasted app key's storage (sampleSetup.tsx): the package's in-memory stand-in.
jest.mock('@react-native-async-storage/async-storage', () => require('@react-native-async-storage/async-storage/jest/async-storage-mock'));
