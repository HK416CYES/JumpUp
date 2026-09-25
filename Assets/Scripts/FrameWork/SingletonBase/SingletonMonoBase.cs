using UnityEngine;

namespace Base {
    /// <summary>
    ///     单例模式基类，继承Mono，饿汉
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class SingletonMonoBase<T> : MonoBehaviour where T : MonoBehaviour {
        public static T Instance { get; private set; }

        protected virtual void Awake() {
            if (Instance is not null) {
                Destroy(this);
                return;
            }

            Instance = this as T;
            DontDestroyOnLoad(gameObject);
        }
    }
}