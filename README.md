# BeeAppie samples

Sample apps for [BeeAppie](https://beeappie.com): users, analytics, crash reports, support chat, leaderboards,
achievements, polls, announcements, remote config and content, push notifications and more, without a backend of your
own. Every sample has the same pages, one per feature, each showing the code it runs.

| Folder | Platform | SDK |
| --- | --- | --- |
| [`dotnet`](dotnet) | .NET MAUI, Avalonia, Uno Platform, WPF, .NET for Android and iOS, console | [NuGet](https://www.nuget.org/packages?q=BeeAppie) 1.0.3 |
| [`android`](android) | Android (Kotlin, Jetpack Compose) | `com.beeappie:beeappie` 1.0.0 on maven.beeappie.com |
| [`ios`](ios) | iOS and macOS (SwiftUI) | [beeappie-ios](https://github.com/beeappie/beeappie-ios) 1.0.0 |
| [`flutter`](flutter) | Flutter | [beeappie_flutter](https://pub.dev/packages/beeappie_flutter) 1.0.0 |
| [`react-native`](react-native) | React Native | [@beeappie/react-native](https://www.npmjs.com/package/@beeappie/react-native) 1.0.0 |
| [`unity`](unity) | Unity | [beeappie-unity](https://github.com/beeappie/beeappie-unity) 1.0.1 |

## Connect a sample to your app

The samples report to your own BeeAppie app, so what you do in them shows up in your dashboard.

1. Create a free account at [dashboard.beeappie.com](https://dashboard.beeappie.com) and add an app.
2. On its settings (the gear next to its name) › **Setup** › **App keys**, copy the **test** key (`bak_test_…`). Use the
   test key, never the live one: the sample's data then stays in your app's Test environment.
3. Optional: **Add the sample's content to Test** on the same page gives the sample a leaderboard, achievements, a poll,
   an announcement and remote config values to show.
4. Run a sample and paste the key when it asks. It is kept on that device only. Each folder's README also shows how to
   build the key in instead.

Sign-in is left out: it needs a token from your backend or a sign-in provider (Apple, Google, Firebase…), which a
sample can't make. See [Sign-in](https://beeappie.com/docs/sign-in).

## Documentation

[beeappie.com/docs](https://beeappie.com/docs) has the guides and the API reference, and [beeappie.com/sdks](https://beeappie.com/sdks)
how to add each SDK to your own app.

## License and terms

The samples are part of the BeeAppie SDK and under the [BeeAppie SDK License](LICENSE.md): you may copy their code into
your own apps that use BeeAppie. Using BeeAppie itself, from a sample or your own app, is governed by the
[Terms of Service](https://dashboard.beeappie.com/Legal/Terms), including the
[Data Processing Agreement](https://dashboard.beeappie.com/Legal/Terms#dpa), and the
[Privacy Policy](https://dashboard.beeappie.com/Legal/Privacy).
