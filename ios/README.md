# BeeAppie iOS and macOS sample

SwiftUI, with the BeeAppie Swift package 1.0.0 ([beeappie-ios](https://github.com/beeappie/beeappie-ios)): `BeeAppie`,
`BeeAppieUI` (the ready-made screens) and `BeeAppiePush`.

Open `BeeAppieSample.xcodeproj` in Xcode, choose your team under Signing & Capabilities, and run on a simulator, a
device or "My Mac".

The sample asks for your app's test key when it first opens (see the [main README](../README.md)). To build it in, set
`BEEAPPIE_APP_KEY = bak_test_…` in the target's build settings, or on the command line:
`xcodebuild … BEEAPPIE_APP_KEY=bak_test_…`.

Push notifications need the Push Notifications capability with your team and your APNs key in the dashboard.
