# BeeAppie Android sample

Kotlin and Jetpack Compose, with `com.beeappie:beeappie`, `beeappie-ui` (the ready-made screens) and `beeappie-push` 1.0.0
from maven.beeappie.com (see `settings.gradle.kts`).

    ./gradlew :app:installDebug

The sample asks for your app's test key when it first opens (see the [main README](../README.md)). To build it in:
`./gradlew :app:installDebug -PbeeappieAppKey=bak_test_…`.

Push notifications need your Firebase project's `google-services.json` in `app/` and the Google services plugin; without
them the rest works as usual. Release builds (`./gradlew :app:assembleRelease`) are shrunk by R8 and upload the mapping
with the app's upload key in `BEEAPPIE_UPLOAD_KEY`, so crash reports show your code's names.
