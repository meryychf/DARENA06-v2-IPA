using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

public static class Setup
{
    [MenuItem("DARENA06/Setup Project")]
    public static void Run()
    {
        Directory.CreateDirectory("Assets/Resources");
        Directory.CreateDirectory("Assets/Scenes");

        bool useUrp = GraphicsSettings.defaultRenderPipeline != null;
        Shader shader = useUrp
            ? Shader.Find("Universal Render Pipeline/Lit")
            : Shader.Find("Standard");
        if (shader == null)
            shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        if (shader == null)
        {
            Debug.LogError("Could not find URP/Lit or Standard shader.");
            return;
        }

        if (!File.Exists("Assets/Resources/Base.mat"))
            AssetDatabase.CreateAsset(new Material(shader), "Assets/Resources/Base.mat");

        if (!File.Exists("Assets/Scenes/Main.unity"))
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            EditorSceneManager.SaveScene(scene, "Assets/Scenes/Main.unity");
        }

        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene("Assets/Scenes/Main.unity", true) };
        PlayerSettings.companyName = "DARENA06";
        PlayerSettings.productName = "DARENA06";
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("DARENA06 ready (" + shader.name + "). Press Play.");
    }
}
