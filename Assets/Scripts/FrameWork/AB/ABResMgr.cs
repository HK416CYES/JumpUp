using Base;
using UnityEngine;
using UnityEngine.Events;

public class ABResMgr : SingletonBase<ABResMgr> {
    private bool isDebug = false;

    private ABResMgr() { }

    public void LoadResAsync<T>(string abName, string resName, UnityAction<T> callBack, bool isSync = false)
        where T : Object {
#if UNITY_EDITOR
        if (isDebug)
            callBack?.Invoke(EditorResMgr.Instance.LoadEditorRes<T>($"{abName}/{resName}"));
        else
            ABMgr.Instance.LoadResAsync(abName, resName, callBack, isSync);
#else
        ABMgr.Instance.LoadResAsync(abName, resName, callBack, isSync);
#endif
    }
}