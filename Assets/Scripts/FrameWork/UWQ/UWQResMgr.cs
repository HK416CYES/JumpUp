using System;
using System.Collections;
using Base;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Networking;

public class UWQResMgr : SingletonMonoAutoBase<UWQResMgr> {
    /// <summary>
    /// 使用UnityWebRequest加载资源
    /// </summary>
    /// <param name="path">资源路径</param>
    /// <param name="callBack">成功回调</param>
    /// <param name="failCallBack">失败回调</param>
    /// <typeparam name="T">类型只能为string、byte[]、Texture、AssetBundle，其他类型不支持</typeparam>
    public void LoadRes<T>(string path, UnityAction<T> callBack, UnityAction failCallBack) where T : class {
        StartCoroutine(ReallyLoadRes(path, callBack, failCallBack));
    }

    private IEnumerator ReallyLoadRes<T>(string path, UnityAction<T> callBack, UnityAction failCallBack)
        where T : class {
        var type = typeof(T);
        UnityWebRequest req = null;
        if (type == typeof(string) || type == typeof(byte[])) {
            req = UnityWebRequest.Get(path);
        }
        else if (type == typeof(Texture)) {
            req = UnityWebRequestTexture.GetTexture(path);
        }
        else if (type == typeof(AssetBundle)) {
            req = UnityWebRequestAssetBundle.GetAssetBundle(path);
        }
        else {
            failCallBack?.Invoke();
            yield break;
        }

        yield return req.SendWebRequest();

        if (req.result != UnityWebRequest.Result.Success) {
            failCallBack?.Invoke();
        }
        else {
            if (type == typeof(string)) callBack?.Invoke(req.downloadHandler.text as T);
            else if (type == typeof(byte[])) callBack?.Invoke(req.downloadHandler.data as T);
            else if (type == typeof(Texture)) callBack?.Invoke(DownloadHandlerTexture.GetContent(req) as T);
            else if (type == typeof(AssetBundle)) callBack?.Invoke(DownloadHandlerAssetBundle.GetContent(req) as T);
        }

        req.Dispose();
    }
}