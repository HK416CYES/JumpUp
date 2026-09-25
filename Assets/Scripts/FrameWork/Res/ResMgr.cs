using System;
using System.Collections;
using System.Collections.Generic;
using Base;
using UnityEngine;
using UnityEngine.Events;
using Object = UnityEngine.Object;

public abstract class ResInfoBase {
    /// <summary>引用计数</summary>
    public int RefCount { get; protected set; } = 0;
}

public class ResInfo<T> : ResInfoBase where T : Object {
    /// <summary>资源</summary>
    public T Asset;

    /// <summary>回调函数</summary>
    public UnityAction<T> CallBack;

    /// <summary>异步加载时开启的协同程序</summary>
    public Coroutine Coroutine;

    /// <summary>引用计数为0时是否需要移除该资源</summary>
    public bool NeedDel = false;

    public void AddRefCount() {
        RefCount++;
    }

    // ReSharper disable Unity.PerformanceAnalysis
    public void SubRefCount() {
        RefCount--;
        if (RefCount < 0) Debug.LogError("引用计数小于0了");
    }
}

/// <summary>
/// Resources 资源加载管理器
/// </summary>
public class ResMgr : SingletonBase<ResMgr> {
    private Dictionary<string, ResInfoBase> resDic = new();

    private ResMgr() { }

    #region 异步

    /// <summary>
    /// 异步加载资源
    /// </summary>
    /// <param name="path">资源路径</param>
    /// <param name="callBack">加载完毕时的回调</param>
    /// <typeparam name="T">资源类型</typeparam>
    public void LoadAsync<T>(string path, UnityAction<T> callBack) where T : Object {
        var resName = path + '_' + typeof(T).Name;
        if (!resDic.TryGetValue(resName, out var value)) {
            var info = new ResInfo<T>();
            info.AddRefCount();
            resDic.Add(resName, info);
            info.CallBack += callBack;
            info.Coroutine = MonoManager.Instance.StartCoroutine(ReallyLoadAsync<T>(path));
        }
        else {
            if (value is not ResInfo<T> info) throw new NullReferenceException();
            info.AddRefCount();
            if (info.Asset is null) info.CallBack += callBack;
            else callBack?.Invoke(info.Asset);
        }
    }

    private IEnumerator ReallyLoadAsync<T>(string path) where T : Object {
        var rq = Resources.LoadAsync<T>(path);
        yield return rq;
        var resName = path + '_' + typeof(T).Name;
        resDic.TryGetValue(resName, out var value);
        if (value is not ResInfo<T> info) throw new NullReferenceException();
        info.Asset = rq.asset as T;

        if (info.RefCount == 0) {
            UnloadAsset<T>(path, info.NeedDel, null, false);
            yield break;
        }

        info.CallBack?.Invoke(info.Asset);
        info.CallBack = null;
        info.Coroutine = null;
    }

    /// <summary>
    /// 异步加载资源
    /// </summary>
    /// <param name="path">资源路径</param>
    /// <param name="type">资源类型</param>
    /// <param name="callBack">加载完毕时的回调</param>
    [Obsolete("建议使用泛型加载，如果一定要使用本方法则不能与泛型方法混用同类型同名资源")]
    public void LoadAsync(string path, Type type, UnityAction<Object> callBack) {
        var resName = path + '_' + type.Name;
        if (!resDic.TryGetValue(resName, out var value)) {
            var info = new ResInfo<Object>();
            info.AddRefCount();
            resDic.Add(resName, info);
            info.CallBack += callBack;
            info.Coroutine = MonoManager.Instance.StartCoroutine(ReallyLoadAsync(path, type));
        }
        else {
            if (value is not ResInfo<Object> info) throw new NullReferenceException();
            info.AddRefCount();
            if (info.Asset is null) info.CallBack += callBack;
            else callBack?.Invoke(info.Asset);
        }
    }

    private IEnumerator ReallyLoadAsync(string path, Type type) {
        var rq = Resources.LoadAsync(path);
        yield return rq;
        var resName = path + '_' + type.Name;
        resDic.TryGetValue(resName, out var value);
        if (value is not ResInfo<Object> info) throw new NullReferenceException();
        info.Asset = rq.asset;

        if (info.RefCount == 0) {
            UnloadAsset(path, type, info.NeedDel, null, false);
            yield break;
        }

        info.CallBack?.Invoke(info.Asset);
        info.CallBack = null;
        info.Coroutine = null;
    }

    #endregion

    #region 同步

    /// <summary>
    /// 同步加载资源
    /// </summary>
    /// <param name="path">资源路径</param>
    /// <typeparam name="T">资源类型</typeparam>
    public T Load<T>(string path) where T : Object {
        var resName = path + '_' + typeof(T).Name;
        if (!resDic.ContainsKey(resName)) {
            var res = Resources.Load<T>(path);
            var info = new ResInfo<T>();
            info.Asset = res;
            info.AddRefCount();
            resDic.Add(resName, info);
            return res;
        }
        else {
            var info = resDic[resName] as ResInfo<T>;
            if (info is null) throw new NullReferenceException();
            info.AddRefCount();
            if (info.Asset is null) {
                MonoManager.Instance.StopCoroutine(info.Coroutine);
                var res = Resources.Load<T>(path);
                info.Asset = res;
                info.CallBack?.Invoke(res);
                info.CallBack = null;
                info.Coroutine = null;
                return res;
            }

            return info.Asset;
        }
    }

    /// <summary>
    /// 同步加载资源
    /// </summary>
    /// <param name="path">资源路径</param>
    public Object Load(string path) {
        return Resources.Load(path);
    }

    #endregion

    #region 卸载

    /// <summary>
    /// 指定卸载某个资源
    /// </summary>
    /// <param name="path">资源路径</param>
    /// <param name="needDel">是否在引用计数为0时删除资源</param>
    /// <param name="callBack">回调函数</param>
    /// <param name="isSub">是否减少引用计数</param>
    public void UnloadAsset<T>(string path, bool needDel = false, UnityAction<T> callBack = null, bool isSub = true)
        where T : Object {
        var resName = path + '_' + typeof(T).Name;
        if (resDic.ContainsKey(resName)) {
            if (resDic[resName] is not ResInfo<T> info) throw new NullReferenceException();
            if (isSub) info.SubRefCount();
            info.NeedDel = needDel;

            if (info.Asset is null) {
                //info.NeedDel = true;
                if (callBack is not null) info.CallBack -= callBack;
            }
            else if (info.RefCount == 0 && info.NeedDel) {
                Resources.UnloadAsset(info.Asset);
                resDic.Remove(resName);
            }
        }
    }

    /// <summary>
    /// 指定卸载某个资源
    /// </summary>
    /// <param name="path">资源路径</param>
    /// <param name="type">资源类型</param>
    /// <param name="needDel">是否在引用计数为0时删除资源</param>
    /// <param name="callBack">回调函数</param>
    /// <param name="isSub">是否减少引用计数</param>
    public void UnloadAsset(string path, Type type, bool needDel = false, UnityAction<Object> callBack = null,
        bool isSub = true) {
        var resName = path + '_' + type.Name;
        if (resDic.ContainsKey(resName)) {
            if (resDic[resName] is not ResInfo<Object> info) throw new NullReferenceException();
            if (isSub) info.SubRefCount();
            info.NeedDel = needDel;

            if (info.Asset is null) {
                //info.NeedDel = true;
                if (callBack is not null) info.CallBack -= callBack;
            }
            else if (info.RefCount == 0 && info.NeedDel) {
                Resources.UnloadAsset(info.Asset);
                resDic.Remove(resName);
            }
        }
    }

    /// <summary>
    /// 异步卸载没有使用的资源
    /// </summary>
    /// <param name="callBack">回调函数</param>
    public void UnloadUnusedAssets(UnityAction callBack) {
        MonoManager.Instance.StartCoroutine(ReallyUnloadUnusedAssets(callBack));
    }

    private IEnumerator ReallyUnloadUnusedAssets(UnityAction callBack) {
        List<string> list = new();
        foreach (var kv in resDic)
            if (kv.Value.RefCount == 0)
                list.Add(kv.Key);
        foreach (var key in list) resDic.Remove(key);

        yield return Resources.UnloadUnusedAssets();
        callBack();
    }

    #endregion

    /// <summary>
    /// 获取某个资源的引用计数
    /// </summary>
    public int GetRefCount<T>(string path) where T : Object {
        var resName = path + '_' + typeof(T).Name;
        return resDic.TryGetValue(resName, out var value) ? ((ResInfo<T>)value).RefCount : 0;
    }

    /// <summary>清空字典</summary>
    public void ClearDic() {
        MonoManager.Instance.StopCoroutine(ReallyClearDic(null));
    }

    private IEnumerator ReallyClearDic(UnityAction callBack) {
        resDic.Clear();
        yield return Resources.UnloadUnusedAssets();
        callBack();
    }
}