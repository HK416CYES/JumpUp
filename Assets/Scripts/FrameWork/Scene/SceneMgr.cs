using System;
using System.Collections;
using Base;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using MyFrameWork;

public class SceneMgr : SingletonBase<SceneMgr> {
    private SceneMgr() { }

    public void LoadScene(string name, UnityAction callBack = null) {
        SceneManager.LoadScene(name);
        callBack?.Invoke();
    }

    public void LoadSceneAsync(string name, UnityAction callBack = null) {
        MonoManager.Instance.StartCoroutine(ReallyLoadSceneAsync(name, callBack));
    }

    private IEnumerator ReallyLoadSceneAsync(string name, UnityAction callBack = null) {
        var ao = SceneManager.LoadSceneAsync(name);
        if (ao is null) throw new NullReferenceException(name);
        while (!ao.isDone) {
            EventCenter.Instance.EventTrigger(E_EventType.E_SceneLoadChange, ao.progress);
            yield return null;
        }

        EventCenter.Instance.EventTrigger<float>(E_EventType.E_SceneLoadChange, 1);


        callBack?.Invoke();
    }
}