using System.Collections.Generic;
using Base;
using UnityEditor;
using UnityEngine;

/// <summary>
/// 编辑器资源管理器 [仅开发]
/// </summary>
public class EditorResMgr : SingletonBase<EditorResMgr> {
    private string rootPath = "Assets/Editor/ArtRes/";

    private EditorResMgr() { }

    public T LoadEditorRes<T>(string path) where T : Object {
#if UNITY_EDITOR
        var suffixName = "";
        //预设体、纹理（图片）、材质球、音效等等
        if (typeof(T) == typeof(GameObject))
            suffixName = ".prefab";
        else if (typeof(T) == typeof(Material))
            suffixName = ".mat";
        else if (typeof(T) == typeof(Texture))
            suffixName = ".png";
        else if (typeof(T) == typeof(AudioClip))
            suffixName = ".mp3";

        return AssetDatabase.LoadAssetAtPath<T>(rootPath + path + suffixName);
#else
        return null;
#endif
    }

    public Sprite LoadSprite(string path, string targetName) {
#if UNITY_EDITOR
        var sprites = AssetDatabase.LoadAllAssetRepresentationsAtPath(rootPath + path);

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
        var sprites = AssetDatabase.LoadAllAssetRepresentationsAtPath(rootPath + path);
        Dictionary<string, Sprite> result = new();
        foreach (var sprite in sprites) result.Add(sprite.name, sprite as Sprite);
        return result;
#else
        return null;
#endif
    }
}