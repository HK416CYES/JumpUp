using System.Collections.Generic;
using Base;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;

/// <summary>
/// 编辑器资源管理器 [仅开发]
/// </summary>
public class EditorResMgr : SingletonBase<EditorResMgr> {
    private const string RootPath = "Assets/ArtRes/";

    private EditorResMgr() { }

    public T LoadEditorRes<T>(string abName, string resName) where T : Object {
#if UNITY_EDITOR
        var searchRoot = RootPath + abName;
        var guids = AssetDatabase.FindAssets($"{resName} t:{typeof(T).Name}", new[] { searchRoot });
        foreach (var guid in guids) {
            var path = AssetDatabase.GUIDToAssetPath(guid);
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null && asset.name == resName) return asset;
        }

        Debug.LogError($"ArtRes 中未找到资源：{searchRoot}/{resName} ({typeof(T).Name})");
        return null;
#else
        return null;
#endif
    }

    public Sprite LoadSprite(string path, string targetName) {
#if UNITY_EDITOR
        var sprites = AssetDatabase.LoadAllAssetRepresentationsAtPath(RootPath + path);

        foreach (var sprite in sprites)
            if (sprite.name == targetName)
                return sprite as Sprite;

        return null;
#else
        return null;
#endif
    }

    public Dictionary<string, Sprite> LoadSpriteDict(string path) {
#if UNITY_EDITOR
        var sprites = AssetDatabase.LoadAllAssetRepresentationsAtPath(RootPath + path);
        Dictionary<string, Sprite> result = new();
        foreach (var sprite in sprites) result.Add(sprite.name, sprite as Sprite);
        return result;
#else
        return null;
#endif
    }
}
