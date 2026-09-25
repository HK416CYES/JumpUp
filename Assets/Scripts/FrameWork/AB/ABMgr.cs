using System.Collections;
using System.Collections.Generic;
using Base;
using UnityEngine;
using UnityEngine.Events;

public class ABMgr : SingletonMonoAutoBase<ABMgr> {
    private readonly Dictionary<string, AssetBundle> _abDic = new();
    private AssetBundle _mainBundle = null;
    private AssetBundleManifest _mainManifest = null;
    // 当前构建工具将主包及各资源包直接输出到 StreamingAssets 根目录。
    private readonly string _pathUrl = Application.streamingAssetsPath + '/';

    private static string MainAbName {
        get {
#if UNITY_IOS
            return "IOS";
#elif UNITY_ANDROID
            return "Android";
#else
            return "PC";
#endif
        }
    }

    /// <summary>
    /// 加载主包
    /// </summary>
    public void LoadMainBundle() {
        if (_mainBundle is not null) return;
        _mainBundle = AssetBundle.LoadFromFile(_pathUrl + MainAbName);
        if (_mainBundle is null) {
            Debug.LogError($"未找到主 AB 包：{_pathUrl + MainAbName}");
            return;
        }
        _mainManifest = _mainBundle.LoadAsset<AssetBundleManifest>("AssetBundleManifest");
        if (_mainManifest is null)
            Debug.LogError($"主 AB 包中未找到 AssetBundleManifest：{MainAbName}");
    }

    #region Load

    // /// <summary>
    // /// 同步加载目标包的依赖包
    // /// </summary>
    // /// <param name="abName">目标包</param>
    // public void LoadDependencies(string abName) {
    //     LoadMainBundle();
    //     var dependencies = _mainManifest.GetAllDependencies(abName);
    //     foreach (var dependAbName in dependencies)
    //         if (!_abDic.ContainsKey(dependAbName))
    //             _abDic.Add(dependAbName, AssetBundle.LoadFromFile(_pathUrl + dependAbName));
    // }
    //
    // public Object LoadRes(string abName, string resName) {
    //     if (_abDic.ContainsKey(abName)) return _abDic[abName].LoadAsset(resName);
    //
    //     LoadDependencies(abName);
    //
    //     var ab = AssetBundle.LoadFromFile(_pathUrl + abName);
    //     _abDic.Add(abName, ab);
    //     return _abDic[abName].LoadAsset(resName);
    // }
    //
    // public Object LoadRes(string abName, string resName, System.Type type) {
    //     if (_abDic.ContainsKey(abName)) return _abDic[abName].LoadAsset(resName, type);
    //
    //     LoadDependencies(abName);
    //
    //     var ab = AssetBundle.LoadFromFile(_pathUrl + abName);
    //     _abDic.Add(abName, ab);
    //     return _abDic[abName].LoadAsset(resName, type);
    // }
    //
    // public T LoadRes<T>(string abName, string resName) where T : Object {
    //     if (_abDic.ContainsKey(abName)) return _abDic[abName].LoadAsset<T>(resName);
    //
    //     LoadDependencies(abName);
    //
    //     var ab = AssetBundle.LoadFromFile(_pathUrl + abName);
    //     _abDic.Add(abName, ab);
    //     return _abDic[abName].LoadAsset<T>(resName);
    // }

    #endregion

    #region LoadAsync

    public void LoadResAsync(string abName, string resName, UnityAction<Object> callBack, bool isSync = false) {
        StartCoroutine(ReallyLoadResAsync(abName, resName, callBack, isSync));
    }

    private IEnumerator ReallyLoadResAsync(string abName, string resName, UnityAction<Object> callBack,
        bool isSync = false) {
        if (!_abDic.TryAdd(abName, null)) {
            while (_abDic[abName] is null) yield return null;
            if (isSync) {
                callBack?.Invoke(_abDic[abName].LoadAsset(resName));
            }
            else {
                var abReq = _abDic[abName].LoadAssetAsync(resName);
                yield return abReq;
                callBack?.Invoke(abReq.asset);
            }

            yield break;
        }

        LoadMainBundle();
        var dependencies = _mainManifest.GetAllDependencies(abName);
        foreach (var dependAbName in dependencies)
            if (_abDic.ContainsKey(dependAbName)) {
                while (_abDic[dependAbName] is null) yield return null;
            }
            else {
                if (isSync) {
                    var ab = AssetBundle.LoadFromFile(_pathUrl + dependAbName);
                    _abDic.Add(dependAbName, ab);
                }
                else {
                    _abDic.Add(dependAbName, null); // 字典中的值为null则表示该包正在加载，非null则加载结束
                    var req = AssetBundle.LoadFromFileAsync(_pathUrl + dependAbName);
                    yield return req;
                    _abDic[dependAbName] = req.assetBundle;
                }
            }

        if (isSync) {
            var ab = AssetBundle.LoadFromFile(_pathUrl + abName);
            _abDic[abName] = ab;
        }
        else {
            var req2 = AssetBundle.LoadFromFileAsync(_pathUrl + abName);
            yield return req2;
            _abDic[abName] = req2.assetBundle;
        }

        if (isSync) {
            callBack?.Invoke(_abDic[abName].LoadAsset(resName));
        }
        else {
            var abReq = _abDic[abName].LoadAssetAsync(resName);
            yield return abReq;
            callBack?.Invoke(abReq.asset);
        }
    }

    public void LoadResAsync(string abName, string resName, System.Type type, UnityAction<Object> callBack,
        bool isSync = false) {
        StartCoroutine(ReallyLoadResAsync(abName, resName, type, callBack, isSync));
    }

    private IEnumerator ReallyLoadResAsync(string abName, string resName, System.Type type,
        UnityAction<Object> callBack, bool isSync = false) {
        if (!_abDic.TryAdd(abName, null)) {
            while (_abDic[abName] is null) yield return null;
            if (isSync) {
                callBack?.Invoke(_abDic[abName].LoadAsset(resName, type));
            }
            else {
                var abReq = _abDic[abName].LoadAssetAsync(resName, type);
                yield return abReq;
                callBack?.Invoke(abReq.asset);
            }

            yield break;
        }

        LoadMainBundle();
        var dependencies = _mainManifest.GetAllDependencies(abName);
        foreach (var dependAbName in dependencies)
            if (_abDic.ContainsKey(dependAbName)) {
                while (_abDic[dependAbName] is null) yield return null;
            }
            else {
                if (isSync) {
                    var ab = AssetBundle.LoadFromFile(_pathUrl + dependAbName);
                    _abDic.Add(dependAbName, ab);
                }
                else {
                    _abDic.Add(dependAbName, null); // 字典中的值为null则表示该包正在加载，非null则加载结束
                    var req = AssetBundle.LoadFromFileAsync(_pathUrl + dependAbName);
                    yield return req;
                    _abDic[dependAbName] = req.assetBundle;
                }
            }

        if (isSync) {
            var ab = AssetBundle.LoadFromFile(_pathUrl + abName);
            _abDic[abName] = ab;
        }
        else {
            var req2 = AssetBundle.LoadFromFileAsync(_pathUrl + abName);
            yield return req2;
            _abDic[abName] = req2.assetBundle;
        }

        if (isSync) {
            callBack?.Invoke(_abDic[abName].LoadAsset(resName, type));
        }
        else {
            var abReq = _abDic[abName].LoadAssetAsync(resName, type);
            yield return abReq;
            callBack?.Invoke(abReq.asset);
        }
    }

    public void LoadResAsync<T>(string abName, string resName, UnityAction<T> callBack, bool isSync = false)
        where T : Object {
        StartCoroutine(ReallyLoadResAsync(abName, resName, callBack, isSync));
    }

    private IEnumerator ReallyLoadResAsync<T>(string abName, string resName, UnityAction<T> callBack,
        bool isSync = false) where T : Object {
        if (!_abDic.TryAdd(abName, null)) {
            while (_abDic[abName] is null) yield return null;
            if (isSync) {
                callBack?.Invoke(_abDic[abName].LoadAsset<T>(resName));
            }
            else {
                var abReq = _abDic[abName].LoadAssetAsync<T>(resName);
                yield return abReq;
                callBack?.Invoke(abReq.asset as T);
            }

            yield break;
        }

        LoadMainBundle();
        var dependencies = _mainManifest.GetAllDependencies(abName);
        foreach (var dependAbName in dependencies)
            if (_abDic.ContainsKey(dependAbName)) {
                while (_abDic[dependAbName] is null) yield return null;
            }
            else {
                if (isSync) {
                    var ab = AssetBundle.LoadFromFile(_pathUrl + dependAbName);
                    _abDic.Add(dependAbName, ab);
                }
                else {
                    _abDic.Add(dependAbName, null); // 字典中的值为null则表示该包正在加载，非null则加载结束
                    var req = AssetBundle.LoadFromFileAsync(_pathUrl + dependAbName);
                    yield return req;
                    _abDic[dependAbName] = req.assetBundle;
                }
            }

        if (isSync) {
            var ab = AssetBundle.LoadFromFile(_pathUrl + abName);
            _abDic[abName] = ab;
        }
        else {
            var req2 = AssetBundle.LoadFromFileAsync(_pathUrl + abName);
            yield return req2;
            _abDic[abName] = req2.assetBundle;
        }

        if (isSync) {
            callBack?.Invoke(_abDic[abName].LoadAsset<T>(resName));
        }
        else {
            var abReq = _abDic[abName].LoadAssetAsync<T>(resName);
            yield return abReq;
            callBack?.Invoke(abReq.asset as T);
        }
    }

    #endregion

    #region UnLoad

    /// <summary>
    /// 卸载指定AB包
    /// </summary>
    /// <param name="abName">包名</param>
    /// <param name="unloadAllLoadedObjects">是否强制销毁正在使用的资源</param>
    /// <returns>是否销毁成功</returns>
    public bool UnloadAb(string abName, bool unloadAllLoadedObjects = false) {
        if (!_abDic.ContainsKey(abName) || _abDic[abName] is null) return false;
        _abDic[abName].Unload(unloadAllLoadedObjects);
        _abDic.Remove(abName);
        return true;
    }

    public void ClearAb(bool unloadAllLoadedObjects = false) {
        StopAllCoroutines();
        AssetBundle.UnloadAllAssetBundles(unloadAllLoadedObjects);
        _abDic.Clear();
        _mainBundle = null;
        _mainManifest = null;
    }

    #endregion
}
