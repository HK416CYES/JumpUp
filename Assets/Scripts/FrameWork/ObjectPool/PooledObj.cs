using UnityEngine;

namespace ObjectPool {
    /// <summary>
    /// 挂载在需要对象池的脚本上
    /// </summary>
    public class PooledObj : MonoBehaviour {
        public int maxNum = 10;
    }
}