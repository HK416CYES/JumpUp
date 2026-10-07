using System.IO;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>Stages plaintext Lua beside a player so it can be copied to persistentDataPath on first run.</summary>
public sealed class LuaScriptBuildProcessor : IPreprocessBuildWithReport
{
    public int callbackOrder => 0;
    public void OnPreprocessBuild(BuildReport report)
    {
        var source = Path.Combine(Application.dataPath, "Lua");
        var target = Path.Combine(Application.streamingAssetsPath, "Lua");
        if (!Directory.Exists(source)) throw new BuildFailedException("Assets/Lua 不存在，无法构建本地热更新脚本。");
        Directory.CreateDirectory(target);
        foreach (var file in Directory.GetFiles(source, "*.lua", SearchOption.AllDirectories)) {
            var relative = file.Substring(source.Length).TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            var destination = Path.Combine(target, relative);
            Directory.CreateDirectory(Path.GetDirectoryName(destination));
            File.Copy(file, destination, true);
        }
    }
}
