using System.Collections.Generic;
using Base;
using UnityEngine;
using UnityEngine.Events;

namespace MyFrameWork {
    public abstract class EventInfoBase { }

    /// <summary>
    /// 用来包裹观察者函数委托的类，有参
    /// </summary>
    /// <typeparam name="T">回调方法的参数类型</typeparam>
    public class EventInfo<T> : EventInfoBase {
        public UnityAction<T> Actions;

        public EventInfo(UnityAction<T> action) {
            Actions += action;
        }
    }

    /// <summary>
    /// 用来包裹观察者函数委托的类，无参
    /// </summary>
    public class EventInfo : EventInfoBase {
        public UnityAction Actions;

        public EventInfo(UnityAction action) {
            Actions += action;
        }
    }

    public class EventCenter : SingletonBase<EventCenter> {
        private readonly Dictionary<E_EventType, EventInfoBase> _eventDic = new();
        private EventCenter() { }

        public void EventTrigger<T>(E_EventType eventType, T info) {
            if (!_eventDic.ContainsKey(eventType)) return;
            ((EventInfo<T>)_eventDic[eventType]).Actions?.Invoke(info);
        }

        public void EventTrigger(E_EventType eventType) {
            if (!_eventDic.ContainsKey(eventType)) return;
            ((EventInfo)_eventDic[eventType]).Actions?.Invoke();
        }


        /// <summary>
        /// 添加事件监听
        /// </summary>
        /// <param name="eventType">事件名</param>
        /// <param name="listener">事件触发时的回调</param>
        /// <typeparam name="T">回调方法的参数类型</typeparam>
        public void AddEventListener<T>(E_EventType eventType, UnityAction<T> listener) {
            if (_eventDic.ContainsKey(eventType)) ((EventInfo<T>)_eventDic[eventType]).Actions += listener;
            else _eventDic.Add(eventType, new EventInfo<T>(listener));
        }

        /// <summary>
        /// 添加事件监听
        /// </summary>
        /// <param name="eventType">事件名</param>
        /// <param name="listener">事件触发时的回调</param>
        public void AddEventListener(E_EventType eventType, UnityAction listener) {
            if (_eventDic.ContainsKey(eventType)) ((EventInfo)_eventDic[eventType]).Actions += listener;
            else _eventDic.Add(eventType, new EventInfo(listener));
        }

        /// <summary>
        /// 移除事件监听
        /// </summary>
        /// <param name="eventType">事件名</param>
        /// <param name="listener">事件触发时的回调</param>
        /// <typeparam name="T">回调方法的参数类型</typeparam>
        public void RemoveEventListener<T>(E_EventType eventType, UnityAction<T> listener) {
            if (_eventDic.ContainsKey(eventType)) ((EventInfo<T>)_eventDic[eventType]).Actions -= listener;
        }

        /// <summary>
        /// 移除事件监听
        /// </summary>
        /// <param name="eventType">事件名</param>
        /// <param name="listener">事件触发时的回调</param>
        public void RemoveEventListener(E_EventType eventType, UnityAction listener) {
            if (_eventDic.ContainsKey(eventType)) ((EventInfo)_eventDic[eventType]).Actions -= listener;
        }

        /// <summary>
        /// 清空所有事件
        /// </summary>
        public void Clear() {
            _eventDic.Clear();
        }

        /// <summary>
        /// 清空指定事件
        /// </summary>
        /// <param name="eventType">事件名</param>
        public void Clear(E_EventType eventType) {
            _eventDic.Remove(eventType);
        }
    }
}