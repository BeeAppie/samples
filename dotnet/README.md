# BeeAppie .NET samples

All of them share their feature pages and self test (`BeeAppieSamples.Shared`) and use the BeeAppie packages 1.0.3 from nuget.org.

| Project | What it is | Run it |
| --- | --- | --- |
| `BeeAppieSampleMaui` | .NET MAUI with the ready-made pages (BeeAppie.Maui.UI) and push | `dotnet build -t:Run -f net10.0-android` (iOS and Mac Catalyst: add `-p:BeeAppieApple=true`) |
| `BeeAppieSampleAvalonia` | Avalonia on the desktop (BeeAppie.Desktop + BeeAppie.Avalonia.UI) | `dotnet run --project BeeAppieSampleAvalonia` |
| `BeeAppieSampleAvalonia.Android`, `.iOS` | the same Avalonia app on Android and iOS (BeeAppie.Mobile) | `dotnet build -t:Run` in the folder |
| `BeeAppieSampleUno` | Uno Platform on the desktop, Android and iOS (BeeAppie.Uno.UI) | `dotnet run -f net10.0-desktop` |
| `BeeAppieSampleWpf` | WPF (BeeAppie.Wpf.UI), Windows only | `dotnet run --project BeeAppieSampleWpf` |
| `BeeAppieSampleMobile`, `BeeAppieSampleMobileIos` | plain .NET for Android and iOS on BeeAppie.Mobile | `dotnet build -t:Run` in the folder |
| `BeeAppieSampleDesktop` | a console app: the self test of every feature | `dotnet run --project BeeAppieSampleDesktop` |

Needs the .NET 10 SDK, and the `maui`, `android` or `ios` workloads for those projects.

Each sample asks for your app's test key when it first opens (see the [main README](../README.md)). To build it in:
`dotnet build -p:BeeAppieAppKey=bak_test_…`. `-p:BeeAppieSelfTest=true` runs every feature once at launch.
