using System;
using System.IO;
using UnityEngine;
using Object = UnityEngine.Object;

namespace AssetBundleFramework.Core.Bundle {
    internal class Bundle : ABundle {
        /// <summary>
        /// 加载Bundle
        /// </summary>
        internal override void Load() {
            if (assetBundle) throw new Exception($"{nameof(Bundle)}.{nameof(Load)}() {nameof(assetBundle)} is not null, Url:{url}.");

            var file = BundleManager.instance.GetFileUrl(url);
#if UNITY_EDITOR || UNITY_STANDALONE
            if (!File.Exists(file)) throw new FileNotFoundException($"{nameof(Bundle)}.{nameof(Load)}() {nameof(file)} is not exist, file:{file}.");
#endif
            assetBundle = AssetBundle.LoadFromFile(file, 0, BundleManager.instance.offset);
            isStreamedSceneAssetBundle = assetBundle.isStreamedSceneAssetBundle;
            done = true;
        }

        /// <summary>
        /// 卸载Bundle
        /// </summary>
        internal override void UnLoad() {
            if (assetBundle) assetBundle.Unload(true);
            assetBundle = null;
            done = false;
            reference = 0;
            isStreamedSceneAssetBundle = false;
        }

        /// <summary>
        /// 加载资源
        /// </summary>
        /// <param name="name"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        internal override Object LoadAsset(string name, Type type) {
            if (string.IsNullOrEmpty(name)) throw new ArgumentException($"{nameof(Bundle)}.{nameof(LoadAsset)}() {nameof(name)} is null.");
            if (assetBundle == null) throw new NullReferenceException($"{nameof(Bundle)}.{nameof(LoadAsset)}() {nameof(assetBundle)} is null.");
            return assetBundle.LoadAsset(name, type);
        }

        /// <summary>
        /// 异步加载资源
        /// </summary>
        /// <param name="name"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        internal override AssetBundleRequest LoadAssetAsync(string name, Type type) {
            if (string.IsNullOrEmpty(name)) throw new ArgumentException($"{nameof(Bundle)}.{nameof(LoadAssetAsync)}() {nameof(name)} is null.");
            if (assetBundle == null) throw new NullReferenceException($"{nameof(Bundle)}.{nameof(LoadAssetAsync)}() {nameof(assetBundle)} is null.");

            return assetBundle.LoadAssetAsync(name, type);
        }
    }
}