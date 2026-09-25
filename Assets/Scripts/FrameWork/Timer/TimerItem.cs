using ObjectPool;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// 计时器对象
/// </summary>
public class TimerItem : IPoolObject {
    /// <summary> 唯一ID </summary>
    public int KeyID;

    /// <summary> 完成后的回调 </summary>
    public UnityAction OverCallBack;

    /// <summary> 间隔一定时间的回调 </summary>
    public UnityAction CallBack;

    /// <summary> 总计时时间（毫秒） </summary>
    public int AllTime;

    /// <summary> 开始计时的总时间，用于时间重置（毫秒） </summary>
    public int MaxAllTime;

    /// <summary> 间隔执行的回调时间（毫秒） </summary>
    public int IntervalTime;

    /// <summary> 记录一开始的间隔时间（毫秒） </summary>
    public int MaxIntervalTime;

    /// <summary> 是否开始计时 </summary>
    public bool IsRunning;

    /// <summary> 初始化计时器数据 </summary>
    /// <param name="keyID">唯一ID</param>
    /// <param name="allTime">总时间</param>
    /// <param name="overCallBack">总时间计时结束后的回调</param>
    /// <param name="intervaltime">间隔执行时间</param>
    /// <param name="callBack">间隔执行时间结束后的回调</param>
    public void InitInfo(int keyID, int allTime, UnityAction overCallBack, int intervaltime = 0,
        UnityAction callBack = null) {
        KeyID = keyID;
        MaxAllTime = AllTime = allTime;
        OverCallBack = overCallBack;
        MaxIntervalTime = IntervalTime = intervaltime;
        CallBack = callBack;
        IsRunning = true;
    }

    public void ResetTimer() {
        AllTime = MaxAllTime;
        IntervalTime = MaxIntervalTime;
        IsRunning = true;
    }

    public void ResetInfo() {
        OverCallBack = null;
        CallBack = null;
    }
}