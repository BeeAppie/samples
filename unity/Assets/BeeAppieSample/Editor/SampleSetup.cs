#nullable enable
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace BeeAppieSample.Editor
{
    /// <summary>
    /// Makes the sample's scene (one object with <see cref="SampleApp"/>, which builds the screen in code), its player settings
    /// and its builds. From the menu (BeeAppie › …) or the command line:
    /// <c>Unity -batchmode -projectPath <this folder> -executeMethod BeeAppieSample.Editor.SampleSetup.BuildMac -quit</c>.
    /// </summary>
    public static class SampleSetup
    {
        public const string ScenePath = "Assets/Scenes/BeeAppieSample.unity";
        private const string IconPath = "Assets/BeeAppieSample/Resources/BeeAppieIcon.png";

        [MenuItem("BeeAppie/Set up the sample scene")]
        public static void SetUp()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var camera = new GameObject("Main Camera", typeof(Camera)).GetComponent<Camera>();
            (camera.clearFlags, camera.backgroundColor, camera.tag) = (CameraClearFlags.SolidColor, new Color(0.98f, 0.97f, 0.95f), "MainCamera");
            new GameObject("BeeAppie Sample", typeof(SampleApp));
            Directory.CreateDirectory(Path.GetDirectoryName(ScenePath)!);
            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };

            PlayerSettings.companyName = "BeeAppie";
            PlayerSettings.productName = "BeeAppie Sample";
            PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Standalone, "com.beeappie.sample.unity");
            PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android, "com.beeappie.sample.unity");
            PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.iOS, "com.beeappie.sample.unity");
            // A phone-shaped window on desktop, like the other samples.
            (PlayerSettings.fullScreenMode, PlayerSettings.defaultScreenWidth, PlayerSettings.defaultScreenHeight, PlayerSettings.resizableWindow) =
                (FullScreenMode.Windowed, 480, 900, true);
            PlayerSettings.runInBackground = true;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            // The local API is plain http in development.
            PlayerSettings.insecureHttpOption = InsecureHttpOption.DevelopmentOnly;

            var importer = (TextureImporter)AssetImporter.GetAtPath(IconPath);
            (importer.isReadable, importer.mipmapEnabled, importer.textureCompression) = (true, false, TextureImporterCompression.Uncompressed);
            importer.SaveAndReimport();
            PlayerSettings.SetIcons(UnityEditor.Build.NamedBuildTarget.Unknown, new[] { AssetDatabase.LoadAssetAtPath<Texture2D>(IconPath) }, IconKind.Any);
            AssetDatabase.SaveAssets();
            Debug.Log($"BeeAppie sample scene saved to {ScenePath}");
        }

        /// <summary>A development build for this Mac, in Builds/ (it can then reach the local API over http).</summary>
        [MenuItem("BeeAppie/Build for macOS")]
        public static void BuildMac()
        {
            if (!File.Exists(ScenePath))
                SetUp();
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = "Builds/BeeAppie Sample.app",
                target = BuildTarget.StandaloneOSX,
                options = BuildOptions.Development
            });
            Debug.Log($"BeeAppie sample build: {report.summary.result}, {report.summary.totalErrors} error(s)");
            if (Application.isBatchMode && report.summary.result != BuildResult.Succeeded)
                EditorApplication.Exit(1);
        }
    }
}
