// The sample reports to the production API with your app's own test key: see sample_setup.dart.

/// Whether the sample uses a local development API instead of production: never in the published sample.
const local = false;

/// No built-in key: the sample asks for your app's test key when it first opens.
const localAppKey = '';

const localKeySource = '';

/// Null: the SDK's own API, production.
String? localApiUrl() => null;

/// Signing in needs a token from your backend or a sign-in provider, which a sample can't make (see [SampleSignIn]).
String localSignInToken(String player) => throw UnsupportedError('Sign-in needs your backend: https://beeappie.com/docs/sign-in');
