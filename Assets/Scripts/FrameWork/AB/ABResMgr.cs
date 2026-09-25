using Base;
using UnityEngine;
using UnityEngine.Events;

public class ABResMgr : SingletonBase<ABResMgr> {
    /// <summary>
    /// 编辑器中是否强制走 AssetBundle。
    /// false 时直接从 Assets/ArtRes 读取，便于不构建 AB 的日常调试；
    /// true 时与播放器保持一致，从 StreamingAssets 中的 AB 读取。
    /// </summary>
    public bool isDebug = false;

    private ABResMgr() { }

    public void LoadResAsync<T>(string abName, string resName, UnityAction<T> callBack, bool isSync = false)
        where T : Object {
#if UNITY_EDITOR
        if (isDebug)
            ABMgr.Instance.LoadResAsync(abName, resName, callBack, isSync);
        else
            callBack?.Invoke(EditorResMgr.Instance.LoadEditorRes<T>(abName, resName));
#else
        ABMgr.Instance.LoadResAsync(abName, resName, callBack, isSync);
#endif
    }
}
