using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
public static class FlappyBirdPackageExport
{
    private const string Request = "Temp/FlappyBirdPackageExport.request";
    private const string Report = "Temp/FlappyBirdPackageExport.txt";

    static FlappyBirdPackageExport() => EditorApplication.update += ExportRequestedPackage;

    private static void ExportRequestedPackage()
    {
        if (!File.Exists(Request) || EditorApplication.isCompiling || EditorApplication.isUpdating) return;
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorApplication.isPlaying = false;
            return;
        }
        File.Delete(Request);
        try
        {
            var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            if (scene.IsValid() && scene.isLoaded && scene.isDirty) EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            var scenes = AssetDatabase.FindAssets("t:Scene", new[] { "Assets/Scenes" })
                .Select(AssetDatabase.GUIDToAssetPath).ToArray();
            if (scenes.Length == 0) throw new IOException("No saved scene was found in Assets/Scenes.");
            var selected = AssetDatabase.FindAssets("", new[] { "Assets/Flappy Bird" })
                .Select(AssetDatabase.GUIDToAssetPath)
                .Where(path => !AssetDatabase.IsValidFolder(path))
                .Concat(scenes).Distinct().ToArray();
            var assets = selected.Concat(AssetDatabase.GetDependencies(selected, true))
                .Where(path => path.StartsWith("Assets/", StringComparison.Ordinal) && !AssetDatabase.IsValidFolder(path))
                .Distinct().OrderBy(path => path).ToArray();
            Directory.CreateDirectory("Exports");
            foreach (var path in assets)
                if (!File.Exists(path) || string.IsNullOrEmpty(AssetDatabase.AssetPathToGUID(path)))
                    throw new IOException("Asset cannot be exported: " + path);
            var output = Path.GetFullPath("Exports/FlappyBird.unitypackage");
            AssetDatabase.ExportPackage(assets, output, ExportPackageOptions.Default);
            var file = new FileInfo(output);
            if (!file.Exists || file.Length == 0) throw new IOException("Unity did not produce a package.");
            File.WriteAllText(Report, "PASS\n" + output + "\nBytes: " + file.Length + "\nAssets: " + assets.Length + "\n" + string.Join("\n", assets));
            Debug.Log("Exported FlappyBird.unitypackage: " + file.Length + " bytes.");
        }
        catch (Exception error)
        {
            File.WriteAllText(Report, "FAIL: " + error);
            Debug.LogException(error);
        }
    }
}
