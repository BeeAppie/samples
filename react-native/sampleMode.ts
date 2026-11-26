/**
 * Where the sample reports to: BeeAppie's production API with your app's own test key (pasted when the sample opens, or
 * APP_KEY in sampleConfig.ts).
 */
import type { Platform } from 'react-native';

/** Whether the sample uses a local development API instead of production: never in the public samples. */
export const LOCAL: boolean = false;

/** No built-in key: the sample asks for your app's test key when it first opens. */
export const LOCAL_APP_KEY: string | undefined = undefined;

export const LOCAL_KEY_SOURCE = '';

/** Undefined: the SDK's own API, production. */
export const localApiUrl = (_os: typeof Platform.OS): string | undefined =>
  undefined;

/** Signing in needs a token from your backend or a sign-in provider, which a sample can't make (see SampleSignIn). */
export const localSignInToken = (_player: string): string => {
  throw new Error('Sign-in needs your backend: https://beeappie.com/docs/sign-in');
};
