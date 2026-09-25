using UnityEngine;

namespace Base {
    /// <summary>
    ///     单例模式基类，继承Mono，懒汉
    /// </summary>
    public class SingletonMonoAutoBase<T> : MonoBehaviour where T : MonoBehaviour {
        private static T _instance;

        public static T Instance {
            get {
                if (_instance is null) {
                    var obj = new GameObject();
                    obj.name = typeof(T).Name;
                    _instance = obj.AddComponent<T>();
                    DontDestroyOnLoad(obj);
                }

                return _instance;
            }
        }
    }
}