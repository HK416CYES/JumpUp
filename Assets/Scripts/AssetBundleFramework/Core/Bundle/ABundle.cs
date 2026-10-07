using System;
using UnityEngine;
using Object = UnityEngine.Object;

namespace AssetBundleFramework.Core.Bundle {
    internal abstract class ABundle {
        internal AssetBundle assetBundle { get; set; }

        internal string url { get; set; }

        internal int reference { get; set; }

        internal bool done { get; set; }

        internal ABundle[] dependencies { get; set; }

        /// <summary> 是否是场景 </summary>
        internal bool isStreamedSceneAssetBundle { get; set; }

        /// <summary> 加载Bundle </summary>
        internal abstract void Load();

        /// <summary> 卸载Bundle </summary>
        internal abstract void UnLoad();

        internal void AddReference() {
            reference++;
        }

        internal void ReduceReference() {
            reference--;
            if (reference < 0) throw new Exception($"{GetType()}.{nameof(ReduceReference)}() less than 0, {nameof(url)}:{url}.");
        }

        /// <summary>
        /// 加载资源
        /// </summary>
        /// <param name="name">资源名</param>
        /// <param name="type">资源类型</param>
        /// <returns></returns>
        internal abstract Object LoadAsset(string name, Type type);

        /// <summary>
        /// 异步加载资源
        /// </summary>
        /// <param name="name">资源名</param>
        /// <param name="type">资源类型</param>
        /// <returns></returns>
        internal abstract AssetBundleRequest LoadAssetAsync(string name, Type type);
    }
}