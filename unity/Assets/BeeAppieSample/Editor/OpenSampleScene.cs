#nullable enable
using UnityEditor;
using UnityEditor.SceneManagement;

namespace BeeAppieSample.Editor
{
    /// <summary>
    /// Play always starts the sample, whatever scene is open (Unity opens an empty one the first time the project is opened),
    /// and the sample scene is opened instead of an empty, unsaved one.
    /// </summary>
    [InitializeOnLoad]
    public static class OpenSampleScene
    {
        static OpenSampleScene()
        {
            EditorApplication.delayCall += () =>
            {
                if (AssetDatabase.LoadAssetAtPath<SceneAsset>(SampleSetup.ScenePath) is not { } scene)
                    return;
                EditorSceneManager.playModeStartScene = scene;
                var active = EditorSceneManager.GetActiveScene();
                if (!EditorApplication.isPlayingOrWillChangePlaymode && string.IsNullOrEmpty(active.path) && !active.isDirty)
                    EditorSceneManager.OpenScene(SampleSetup.ScenePath);
            };
        }
    }
}
