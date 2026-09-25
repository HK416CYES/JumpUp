using System;
using System.Reflection;
using UnityEngine;

namespace Base {
    /// <summary>
    ///     单例模式基类，不继承Mono，懒汉
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public abstract class SingletonBase<T> where T : class {
        private static T _instance;

        protected static readonly object Lock = new();

        public static T Instance {
            get {
                if (_instance == null)
                    lock (Lock) {
                        if (_instance == null) {
                            var constructor = typeof(T).GetConstructor(BindingFlags.Instance | BindingFlags.NonPublic,
                                null,
                                Type.EmptyTypes,
                                null);
                            if (constructor != null) _instance = (T)constructor.Invoke(null);
                            else Debug.LogError(typeof(T).Name + "没有对应的无参构造函数!");
                        }
                    }

                return _instance;
            }
        }
    }
}