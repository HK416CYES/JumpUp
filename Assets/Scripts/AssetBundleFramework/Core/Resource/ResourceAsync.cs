using System;
using AssetBundleFramework.Core.Bundle;
using UnityEngine;
using Object = UnityEngine.Object;

namespace AssetBundleFramework.Core.Resource {
    internal class ResourceAsync : AResourceAsync {
        public override bool keepWaiting => !done;

        /// <summary> 异步加载资源的请求体 </summary>
        private AssetBundleRequest m_AssetBundleRequest;

        public override T GetAsset<T>() {
            var tempAsset = asset;
            var type = typeof(T);

            if (type == typeof(Sprite)) {
                if (asset is Sprite) {
                    return tempAsset as T;
                }
                else {
                    if (tempAsset && tempAsset is not GameObject) Resources.UnloadAsset(tempAsset);
                    asset = bundle.LoadAsset(url, type);
                    return asset as T;
                }
            }
            else {
                return tempAsset as T;
            }
        }

        internal override void Load() {
            if (string.IsNullOrEmpty(url)) throw new ArgumentException($"{nameof(ResourceAsync)}.{nameof(Load)}() {nameof(url)} is null.");
            if (bundle != null) throw new Exception($"{nameof(ResourceAsync)}.{nameof(Load)}() {nameof(bundle)} is not null.");

            if (!ResourceManager.instance.ResourceBundleDic.TryGetValue(url, out var bundleUrl))
                throw new Exception($"{nameof(ResourceAsync)}.{nameof(Load)}() {nameof(bundleUrl)} is null.");

            bundle = BundleManager.instance.LoadAsync(bundleUrl);
        }

        internal override void UnLoad() {
            if (bundle == null) throw new Exception($"{nameof(ResourceAsync)}.{nameof(UnLoad)}() {nameof(bundle)} is null.");
            if (asset != null && asset is not GameObject) {
                Resources.UnloadAsset(asset);
                asset = null;
            }

            m_AssetBundleRequest = null;
            BundleManager.instance.UnLoad(bundle);
            bundle = null;
            awaiter = null;
            finishedCallback = null;
        }

        /// <summary>
        /// 加载资源
        /// </summary>
        internal override void LoadAsset() {
            if (bundle == null) throw new Exception($"{nameof(ResourceAsync)}.{nameof(LoadAsset)}() {nameof(bundle)} is null.");

            if (!bundle.isStreamedSceneAssetBundle) {
                if (m_AssetBundleRequest != null)
                    asset = m_AssetBundleRequest.asset;
                else
                    asset = bundle.LoadAsset(url, typeof(Object));
            }

            done = true;

            if (finishedCallback != null) {
                var tempCallback = finishedCallback;
                finishedCallback = null;
                tempCallback(this);
            }
        }

        /// <summary>
        /// 异步加载资源
        /// </summary>
        internal override void LoadAssetAsync() {
            if (bundle == null) throw new Exception($"{nameof(ResourceAsync)}.{nameof(LoadAssetAsync)}() {nameof(bundle)} is null.");
            m_AssetBundleRequest = bundle.LoadAssetAsync(url, typeof(Object));
        }

        internal override bool Update() {
            if (done) return true;

            if (dependencies != null)
                foreach (var dependency in dependencies)
                    if (!dependency.done)
                        return false;

            if (!bundle.done) return false;

            if (m_AssetBundleRequest == null) LoadAssetAsync();
            if (m_AssetBundleRequest != null && !m_AssetBundleRequest.isDone) return false;

            LoadAsset();
            return true;
        }
    }
}