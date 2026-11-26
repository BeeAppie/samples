# BeeAppie Unity sample

Every BeeAppie feature in one screen, with the same pages as the other platforms' samples. It uses the BeeAppie package
1.0.1 from [beeappie-unity](https://github.com/beeappie/beeappie-unity) (see `Packages/manifest.json`).

1. Open this folder in Unity Hub (Unity 6000.6 or later).
2. Open `Assets/Scenes/BeeAppieSample.unity` and press Play.
3. Paste your app's test key when the sample asks (see the [main README](../README.md)), or set it on the
   **BeeAppie Sample** object in the scene.

- **BeeAppie › Build for macOS** makes a development build in `Builds/`. Android and iOS builds need those Unity modules.
- A build takes `-appKey bak_test_…` on the command line; `-selfTest` runs every feature once at launch.
- **BeeAppie › Set up the sample scene** makes the scene and player settings again. The scene holds only the
  `SampleApp` object: it builds the screen in code.
