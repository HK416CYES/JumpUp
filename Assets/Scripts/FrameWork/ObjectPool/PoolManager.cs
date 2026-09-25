using System.Collections.Generic;
using Base;
using UnityEngine;

namespace ObjectPool {
    public class PoolData {
        private Stack<GameObject> dataStack = new();
        private List<GameObject> usedList = new();
        private GameObject rootObj;
        private int maxNum;
        public int Count => dataStack.Count;
        public int UsedCount => usedList.Count;

        /// <summary>
        /// 对使用中的对象数量和最大容量进行比较，大于等于返回true，不再创建新对象，需要复用已有物体
        /// </summary>
        public bool Overflow => usedList.Count >= maxNum;

        /// <summary>
        /// 对象池容器的构造函数
        /// </summary>
        /// <param name="poolRoot">对象池的根物体</param>
        /// <param name="rootObjName">容器名</param>
        /// <param name="usedObj">创建容器时产生的对象池单位</param>
        public PoolData(GameObject poolRoot, string rootObjName, GameObject usedObj) {
            if (PoolManager.IsEnableLayout) {
                rootObj = new GameObject(rootObjName);
                rootObj.transform.SetParent(poolRoot.transform);
            }

            var pooledObj = usedObj.GetComponent<PooledObj>();
            if (pooledObj is null) {
                Debug.LogError("物体" + rootObjName + "没有PooledObj组件，无法使用对象池！");
                return;
            }

            maxNum = pooledObj.maxNum;
            PushUsedList(usedObj);
        }

        public GameObject Pop() {
            GameObject result;

            if (Count > 0) {
                result = dataStack.Pop();
            }
            else {
                result = usedList[0];
                usedList.RemoveAt(0);
                result.SetActive(false); // 防止OnDisable不被触发
            }

            usedList.Add(result);

            result.SetActive(true);
            if (PoolManager.IsEnableLayout) result.transform.SetParent(null);
            return result;
        }

        public void Push(GameObject obj) {
            obj.SetActive(false);
            if (PoolManager.IsEnableLayout) obj.transform.SetParent(rootObj.transform);
            dataStack.Push(obj);
            usedList.Remove(obj);
        }

        public void PushUsedList(GameObject obj) {
            usedList.Add(obj);
        }
    }

    public abstract class PoolObjectBase { }

    public class PoolObject<T> : PoolObjectBase where T : class {
        public Stack<T> PoolObjs = new();
    }

    public interface IPoolObject {
        /// <summary> 重置数据的方法 </summary>
        void ResetInfo();
    }

    public class PoolManager : SingletonBase<PoolManager> {
        private readonly Dictionary<string, PoolData> _poolDic = new();
        private Dictionary<string, PoolObjectBase> _poolObjectDic = new();

        private GameObject _poolRoot = null;

        private GameObject PoolRoot {
            get {
                if (_poolRoot is null && IsEnableLayout)
                    _poolRoot = new GameObject("PoolRoot");

                return _poolRoot;
            }
        }

        /// 是否开启对象池父子关系功能
        public const bool IsEnableLayout = true;

        private PoolManager() { }

        public GameObject GetObj(string name) {
            GameObject result = null;

            if (!_poolDic.ContainsKey(name)) { // 没有容器时
                result = Object.Instantiate(Resources.Load<GameObject>(name));
                result.name = name;
                _poolDic.Add(name, new PoolData(PoolRoot, name, result));
            }
            else if (_poolDic[name].Count > 0 || _poolDic[name].Overflow) { // 有容器且有可用对象或已用对象超过上限时
                result = _poolDic[name].Pop();
            }
            else { // 有容器但没有可用对象了且已用对象没有超出上限
                result = Object.Instantiate(Resources.Load<GameObject>(name));
                result.name = name;
                _poolDic[name].PushUsedList(result);
            }

            #region 无上限时的逻辑

            // if (poolDic.ContainsKey(name) && poolDic[name].Count > 0) {
            //     result = poolDic[name].Pop();
            // }
            // else {
            //     result = GameObject.Instantiate(Resources.Load<GameObject>(name));
            //     result.name = name;
            // }

            #endregion


            return result;
        }

        /// <summary>
        /// 获取自定义数据结构类和逻辑类对象（不继承Mono）
        /// </summary>
        /// <typeparam name="T">数据类型</typeparam>
        public T GetObj<T>(string nameSpace = "") where T : class, IPoolObject, new() {
            var poolName = nameSpace + '_' + typeof(T).Name;
            if (!_poolObjectDic.TryGetValue(poolName, out var value)) return new T();
            if (value is PoolObject<T> pool && pool.PoolObjs.Count > 0) return pool.PoolObjs.Pop();
            return new T();
        }

        public void PushObj(GameObject obj) {
            //if (!poolDic.ContainsKey(obj.name)) poolDic.Add(obj.name, new PoolData(PoolRoot, obj.name));
            if (!_poolDic.ContainsKey(obj.name)) return; // 不在对象池管理下的对象
            _poolDic[obj.name].Push(obj);
        }

        public void PushObj<T>(T obj, string nameSpace = "") where T : class, IPoolObject {
            if (obj is null) return;

            var poolName = nameSpace + '_' + typeof(T).Name;
            PoolObject<T> pool;
            if (_poolObjectDic.TryGetValue(poolName, out var value)) {
                pool = value as PoolObject<T>;
                if (pool is null) return;
            }
            else {
                pool = new PoolObject<T>();
                _poolObjectDic.Add(poolName, pool);
            }

            obj.ResetInfo();
            pool.PoolObjs.Push(obj);
        }

        public void ClearPool() {
            _poolDic.Clear();
            _poolObjectDic.Clear();
            _poolRoot = null;
        }
    }
}