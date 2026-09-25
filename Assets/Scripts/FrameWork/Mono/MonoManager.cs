using Base;
using UnityEngine.Events;

/// <summary>
///     公共Mono模块管理器
/// </summary>
public class MonoManager : SingletonMonoAutoBase<MonoManager> {
    private event UnityAction updateEvent;
    private event UnityAction fixedUpdateEvent;
    private event UnityAction lateUpdateEvent;

    /// <summary>
    /// 添加Update帧更新函数
    /// </summary>
    public void AddUpdateListener(UnityAction updateFunc) {
        updateEvent += updateFunc;
    }

    /// <summary>
    /// 移除Update帧更新函数
    /// </summary>    
    public void RemoveUpdateListener(UnityAction updateFunc) {
        updateEvent -= updateFunc;
    }

    /// <summary>
    /// 添加FixedUpdate帧更新函数
    /// </summary>
    public void AddFixedUpdateListener(UnityAction fixedUpdateFunc) {
        fixedUpdateEvent += fixedUpdateFunc;
    }

    /// <summary>
    /// 移除FixedUpdate帧更新函数
    /// </summary>
    public void RemoveFixedUpdateListener(UnityAction fixedUpdateFunc) {
        fixedUpdateEvent -= fixedUpdateFunc;
    }

    /// <summary>
    /// 添加LateUpdate帧更新函数
    /// </summary>
    public void AddLateUpdateListener(UnityAction lateUpdateFunc) {
        lateUpdateEvent += lateUpdateFunc;
    }

    /// <summary>
    /// 移除LateUpdate帧更新函数
    /// </summary>
    public void RemoveLateUpdateListener(UnityAction lateUpdateFunc) {
        lateUpdateEvent -= lateUpdateFunc;
    }

    private void Update() {
        updateEvent?.Invoke();
    }

    private void FixedUpdate() {
        fixedUpdateEvent?.Invoke();
    }

    private void LateUpdate() {
        lateUpdateEvent?.Invoke();
    }
}