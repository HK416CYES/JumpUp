using System.IO;
using UnityEditor;
using UnityEngine;

public static class AssetBundleBuildMenu
{
    private const string OutputPath = "Assets/StreamingAssets/PC";

    [MenuItem("Tools/JumpUp/Build AssetBundles (Windows)")]
    public static void BuildWindowsAssetBundles()
    {
        Directory.CreateDirectory(OutputPath);
        var manifest = BuildPipeline.BuildAssetBundles(
            OutputPath,
            BuildAssetBundleOptions.ChunkBasedCompression,
            BuildTarget.StandaloneWindows64);

        if (manifest == null)
        {
            Debug.LogError("AssetBundle 构建失败。");
            return;
        }

        AssetDatabase.Refresh();
        Debug.Log($"AssetBundle 构建完成：{OutputPath}");
    }
}
