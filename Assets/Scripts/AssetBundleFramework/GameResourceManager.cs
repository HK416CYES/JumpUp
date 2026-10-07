using System.IO;
using AssetBundleFramework.Core.Resource;
using Base;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// 项目资源加载入口。业务层通过完整 Asset 路径访问 AssetBundleFramework，
/// 不再依赖旧的 FrameWork/AB 管理器。
/// </summary>
public class GameResourceManager : SingletonBase<GameResourceManager> {
    /// <summary>
    /// 编辑器内直接通过 AssetDatabase 加载，便于不构建 AB 的日常开发。
    /// 关闭后会读取 StreamingAssets/AssetBundles 下的构建产物。
    /// </summary>
    public bool isDebug = true;

    private bool _initialized;

    private GameResourceManager() { }

    public void LoadAsync<T>(string assetPath, UnityAction<T> callback, bool isSync = false)
        where T : UnityEngine.Object {
        EnsureInitialized();
        ResourceManager.instance.LoadWithCallback(assetPath, !isSync, resource => {
            callback?.Invoke(resource.GetAsset<T>());
        });
    }

    public T Load<T>(string assetPath) where T : UnityEngine.Object {
        EnsureInitialized();
        return ResourceManager.instance.Load(assetPath, false).GetAsset<T>();
    }

    private void EnsureInitialized() {
        if (_initialized) return;

        ResourceManager.instance.Initialize(GetPlatformName(), GetBundleFilePath, UseEditorAssetDatabase(), 0);
        MonoManager.Instance.AddUpdateListener(ResourceManager.instance.Update);
        MonoManager.Instance.AddLateUpdateListener(ResourceManager.instance.LateUpdate);
        _initialized = true;
    }

    private static string GetBundleFilePath(string bundleName) {
        return Path.Combine(Application.streamingAssetsPath, "AssetBundles", GetPlatformName(), bundleName)
            .Replace('\\', '/');
    }

    private static string GetPlatformName() {
#if UNITY_IOS
        return "ios";
#elif UNITY_ANDROID
        return "android";
#else
        return "windows";
#endif
    }

    private bool UseEditorAssetDatabase() {
#if UNITY_EDITOR
        return isDebug;
#else
        return false;
#endif
    }
}
