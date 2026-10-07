using System;
using AssetBundleFramework.Core.Bundle;
using UnityEngine;
using Object = UnityEngine.Object;

namespace AssetBundleFramework.Core.Resource {
    internal abstract class AResource : CustomYieldInstruction, IResource {
        /// <summary> Asset对应的url </summary>
        public string url { get; set; }

        /// <summary> 加载完成后的资源 </summary>
        public virtual Object asset { get; protected set; }

        /// <summary> 引用的Bundle </summary>
        public ABundle bundle { get; set; }

        internal ResourceAwaiter awaiter { get; set; }

        /// <summary> 依赖资源 </summary>
        internal AResource[] dependencies { get; set; }

        /// <summary> 引用计数器 </summary>
        internal int reference { get; set; }

        /// <summary> 加载完成的回调 </summary>
        internal Action<AResource> finishedCallback { get; set; }

        /// <summary> 是否加载完成 </summary>
        internal bool done { get; set; }

        public Object GetAsset() {
            return asset;
        }

        public abstract T GetAsset<T>() where T : Object;

        /// <summary>
        /// 增加引用
        /// </summary>
        internal void AddReference() {
            reference++;
        }

        /// <summary>
        /// 减少引用
        /// </summary>
        internal void ReduceReference() {
            reference--;
            if (reference < 0) throw new Exception($"{GetType()}.{nameof(ReduceReference)}() less than 0, {nameof(url)}:{url}");
        }

        public GameObject Instantiate() {
            var obj = asset;
            if (!obj) return null;
            if (obj is not GameObject) return null;
            return Object.Instantiate(obj) as GameObject;
        }

        public GameObject Instantiate(Transform parent, bool instantiateInWorldSpace) {
            var obj = asset;
            if (!obj) return null;
            if (obj is not GameObject) return null;
            return Object.Instantiate(obj, parent, instantiateInWorldSpace) as GameObject;
        }

        /// <summary>
        /// 加载资源
        /// </summary>
        internal abstract void Load();

        /// <summary>
        /// 卸载资源
        /// </summary>
        internal abstract void UnLoad();

        internal abstract void LoadAsset();

        /// <summary>
        /// 刷新异步资源（同步资源包含异步依赖时，需要立刻返回）
        /// </summary>
        internal void FreshAsyncAsset() {
            if (done) return;

            if (dependencies != null)
                foreach (var resource in dependencies)
                    resource.LoadAsset();

            if (this is AResourceAsync) LoadAsset();
        }
    }
}