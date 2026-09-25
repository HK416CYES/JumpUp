using System.Collections;
using System.Collections.Generic;
using Base;
using ObjectPool;
using UnityEngine;
using UnityEngine.Events;

public class TimerMgr : SingletonBase<TimerMgr> {
    private int _timerKey = 0;
    private readonly Dictionary<int, TimerItem> _timerDic = new();
    private readonly Dictionary<int, TimerItem> _realtimeTimerDic = new();

    /// <summary> 待移除列表 </summary>
    private readonly List<TimerItem> _delList = new();

    private Coroutine _timer, _realtimeTimer;
    public const float IntervalTime = 0.1f;
    private readonly WaitForSeconds _waitForSeconds = new(IntervalTime);
    private readonly WaitForSecondsRealtime _waitForSecondsRealtime = new(IntervalTime);

    private TimerMgr() {
        Start();
    }

    public void Start() {
        _timer = MonoManager.Instance.StartCoroutine(TimerUpdate());
        _realtimeTimer = MonoManager.Instance.StartCoroutine(RealtimeTimerUpdate());
    }

    public void Stop() {
        MonoManager.Instance.StopCoroutine(_timer);
    }

    private IEnumerator TimerUpdate() {
        while (true) {
            yield return _waitForSeconds;
            foreach (var item in _timerDic.Values) {
                if (!item.IsRunning) continue;
                if (item.CallBack != null) {
                    item.IntervalTime -= (int)(IntervalTime * 1000 * Time.timeScale);
                    if (item.IntervalTime <= 0) {
                        item.CallBack();
                        item.IntervalTime = item.MaxIntervalTime;
                    }
                }

                item.AllTime -= (int)(IntervalTime * 1000 * Time.timeScale);
                if (item.AllTime <= 0) {
                    item.OverCallBack();
                    _delList.Add(item);
                }
            }

            foreach (var t in _delList) {
                _timerDic.Remove(t.KeyID);
                PoolManager.Instance.PushObj(t);
            }

            _delList.Clear();
        }
    }

    private IEnumerator RealtimeTimerUpdate() {
        while (true) {
            yield return _waitForSecondsRealtime;
            foreach (var item in _realtimeTimerDic.Values) {
                if (!item.IsRunning) continue;
                if (item.CallBack != null) {
                    item.IntervalTime -= (int)(IntervalTime * 1000);
                    if (item.IntervalTime <= 0) {
                        item.CallBack();
                        item.IntervalTime = item.MaxIntervalTime;
                    }
                }

                item.AllTime -= (int)(IntervalTime * 1000);
                if (item.AllTime <= 0) {
                    item.OverCallBack();
                    _delList.Add(item);
                }
            }

            foreach (var t in _delList) {
                _realtimeTimerDic.Remove(t.KeyID);
                PoolManager.Instance.PushObj(t);
            }

            _delList.Clear();
        }
    }

    /// <summary> 创建单个计时器 </summary>
    /// <param name="allTime">总时间（毫秒）</param>
    /// <param name="overCallBack">总时间计时结束后的回调</param>
    /// <param name="intervaltime">间隔执行时间（毫秒）</param>
    /// <param name="callBack">间隔执行时间结束后的回调</param>
    /// <param name="isRealtime">是否不受时间缩放影响</param>
    /// <returns>返回唯一ID用于外部控制计时器</returns>
    public int CreateTimer(int allTime, UnityAction overCallBack, int intervaltime = 0, UnityAction callBack = null,
        bool isRealtime = false) {
        var keyID = ++_timerKey;
        var timerItem = PoolManager.Instance.GetObj<TimerItem>();
        timerItem.InitInfo(keyID, allTime, overCallBack, intervaltime, callBack);
        if (isRealtime) _realtimeTimerDic.Add(keyID, timerItem);
        else _timerDic.Add(keyID, timerItem);
        return keyID;
    }

    /// <summary> 移除某个计时器 </summary>
    public void RemoveTimer(int keyID) {
        if (_timerDic.ContainsKey(keyID)) {
            PoolManager.Instance.PushObj(_timerDic[keyID]);
            _timerDic.Remove(keyID);
        }
        else if (_realtimeTimerDic.ContainsKey(keyID)) {
            PoolManager.Instance.PushObj(_realtimeTimerDic[keyID]);
            _realtimeTimerDic.Remove(keyID);
        }
    }

    public void ResetTimer(int keyID) {
        if (_timerDic.ContainsKey(keyID)) _timerDic[keyID].ResetTimer();
        else if (_realtimeTimerDic.ContainsKey(keyID)) _realtimeTimerDic[keyID].ResetTimer();
    }

    public void StartTimer(int keyID) {
        if (_timerDic.ContainsKey(keyID)) _timerDic[keyID].IsRunning = true;
        else if (_realtimeTimerDic.ContainsKey(keyID)) _realtimeTimerDic[keyID].IsRunning = true;
    }

    public void StopTimer(int keyID) {
        if (_timerDic.ContainsKey(keyID)) _timerDic[keyID].IsRunning = false;
        else if (_realtimeTimerDic.ContainsKey(keyID)) _realtimeTimerDic[keyID].IsRunning = false;
    }
}