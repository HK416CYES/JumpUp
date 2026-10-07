using System.Collections.Generic;
using Base;
using UnityEngine;

namespace ObjectPool {
    public class PoolData {
        private Stack<GameObject> dataStack = new();
        private List<GameObject> usedList = new();
        private GameObject rootObj;
        private int maxNum;
        public int Count { get { CleanupDestroyedObjects(); return dataStack.Count; } }
        public int UsedCount { get { CleanupDestroyedObjects(); return usedList.Count; } }

        /// <summary>
        /// 对使用中的对象数量和最大容量进行比较，大于等于返回true，不再创建新对象，需要复用已有物体
        /// </summary>
        public bool Overflow { get { CleanupDestroyedObjects(); return usedList.Count >= maxNum; } }

        private void CleanupDestroyedObjects() {
            if (dataStack.Count > 0) {
                var alive = new Stack<GameObject>();
                while (dataStack.Count > 0) {
                    var obj = dataStack.Pop();
                    if (obj != null) alive.Push(obj);
                }
                while (alive.Count > 0) dataStack.Push(alive.Pop());
            }
            usedList.RemoveAll(obj => obj == null);
        }

        /// <summary>
        /// 对象池容器的构造函数
        /// </summary>
        /// <param name="poolRoot">对象池的根物体</param>
        /// <param name="rootObjName">容器名</param>
        /// <param name="usedObj">创建容器时产生的对象池单位</param>
        public PoolData(GameObject poolRoot, string rootObjName, GameObject usedObj) {
            EnsureRoot(poolRoot, rootObjName);

            var pooledObj = usedObj.GetComponent<PooledObj>();
            if (pooledObj is null) {
                Debug.LogError("物体" + rootObjName + "没有PooledObj组件，无法使用对象池！");
                return;
            }

            maxNum = pooledObj.maxNum;
            PushUsedList(usedObj);
        }

        public void EnsureRoot(GameObject poolRoot, string rootObjName) {
            if (!PoolManager.IsEnableLayout || rootObj != null) return;

            rootObj = new GameObject(rootObjName);
            rootObj.transform.SetParent(poolRoot.transform);
        }

        private GameObject TakeForUse() {
            CleanupDestroyedObjects();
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
            if (PoolManager.IsEnableLayout) result.transform.SetParent(null);
            return result;
        }

        public GameObject Pop() {
            var result = TakeForUse();
            result.SetActive(true);
            return result;
        }

        public GameObject Pop(Vector3 position, Quaternion rotation) {
            var result = TakeForUse();
            result.transform.SetPositionAndRotation(position, rotation);
            result.SetActive(true);
            return result;
        }

        public void Push(GameObject obj) {
            if (obj == null) return;
            CleanupDestroyedObjects();
            if (dataStack.Contains(obj)) return;
            obj.SetActive(false);
            if (obj == null) return;
            if (PoolManager.IsEnableLayout && rootObj != null)
                obj.transform.SetParent(rootObj.transform);
            dataStack.Push(obj);
            usedList.Remove(obj);
        }

        public void PushUsedList(GameObject obj) {
            if (obj != null && !usedList.Contains(obj)) usedList.Add(obj);
        }

        /// <summary>Destroys every GameObject owned by this pool, including checked-out objects detached from PoolRoot.</summary>
        public void ClearGameObjects() {
            var objects = new HashSet<GameObject>();
            foreach (var obj in dataStack) if (obj != null) objects.Add(obj);
            foreach (var obj in usedList) if (obj != null) objects.Add(obj);
            foreach (var obj in objects) Object.Destroy(obj);

            dataStack.Clear();
            usedList.Clear();
            if (rootObj != null) Object.Destroy(rootObj);
            rootObj = null;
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
                if (_poolRoot == null && IsEnableLayout) {
                    _poolRoot = new GameObject("PoolRoot");
                    Object.DontDestroyOnLoad(_poolRoot);
                }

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
                _poolDic[name].EnsureRoot(PoolRoot, name);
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
        /// 从 Inspector 引用的预制体获取对象。
        /// </summary>
        /// <param name="prefab">需要复用的预制体</param>
        /// <param name="poolName">对象池唯一名称</param>
        public GameObject GetObj(GameObject prefab, string poolName) {
            if (prefab is null) {
                Debug.LogError("对象池预制体不能为空！");
                return null;
            }

            return GetObj(prefab, poolName, prefab.transform.position, prefab.transform.rotation);
        }

        /// <summary>
        /// 从 Inspector 引用的预制体获取对象，并在激活前设置 Transform。
        /// </summary>
        public GameObject GetObj(GameObject prefab, string poolName, Vector3 position, Quaternion rotation) {
            if (prefab is null) {
                Debug.LogError("对象池预制体不能为空！");
                return null;
            }

            if (string.IsNullOrWhiteSpace(poolName)) poolName = prefab.name;

            GameObject result;
            if (!_poolDic.ContainsKey(poolName)) {
                result = CreatePooledInstance(prefab, poolName, position, rotation);
                _poolDic.Add(poolName, new PoolData(PoolRoot, poolName, result));
            }
            else if (_poolDic[poolName].Count > 0 || _poolDic[poolName].Overflow) {
                _poolDic[poolName].EnsureRoot(PoolRoot, poolName);
                result = _poolDic[poolName].Pop(position, rotation);
            }
            else {
                result = CreatePooledInstance(prefab, poolName, position, rotation);
                _poolDic[poolName].PushUsedList(result);
            }

            return result;
        }

        private static GameObject CreatePooledInstance(
            GameObject prefab, string poolName, Vector3 position, Quaternion rotation) {
            var result = Object.Instantiate(prefab, position, rotation);
            result.name = poolName;

            // 运行时补齐对象池标记，避免修改原有预制体资产。
            EnsurePooledObj(result);

            return result;
        }

        private static void EnsurePooledObj(GameObject obj) {
            if (obj != null && obj.GetComponent<PooledObj>() is null)
                obj.AddComponent<PooledObj>();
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

        public bool PushObj(GameObject obj) {
            //if (!poolDic.ContainsKey(obj.name)) poolDic.Add(obj.name, new PoolData(PoolRoot, obj.name));
            if (obj == null || !_poolDic.ContainsKey(obj.name)) return false; // 不在对象池管理下的对象
            _poolDic[obj.name].EnsureRoot(PoolRoot, obj.name);
            _poolDic[obj.name].Push(obj);
            return true;
        }

        /// <summary>
        /// 回收对象；未注册的场景对象会按指定池名称登记后再回收。
        /// </summary>
        public bool PushObj(GameObject obj, string poolName) {
            if (obj == null || string.IsNullOrWhiteSpace(poolName)) return false;

            obj.name = poolName;
            if (!_poolDic.TryGetValue(poolName, out var pool)) {
                EnsurePooledObj(obj);
                pool = new PoolData(PoolRoot, poolName, obj);
                _poolDic.Add(poolName, pool);
            }

            pool.EnsureRoot(PoolRoot, poolName);
            pool.Push(obj);
            return true;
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

        /// <summary>
        /// Clears scene-object pools before a gameplay scene restart. Checked-out objects
        /// can otherwise survive below the DontDestroyOnLoad pool root and overlap the
        /// freshly loaded scene's authored platforms.
        /// </summary>
        public void ClearGameObjectPoolsForSceneRestart() {
            foreach (var pool in _poolDic.Values) pool.ClearGameObjects();
            _poolDic.Clear();
            if (_poolRoot != null) Object.Destroy(_poolRoot);
            _poolRoot = null;
        }
    }
}
