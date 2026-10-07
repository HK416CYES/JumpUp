using System;
using System.IO;
using UnityEngine;
using Object = UnityEngine.Object;

namespace AssetBundleFramework.Core.Bundle {
    internal class BundleAsync : ABundleAsync {
        /// <summary>
        /// 异步Bundle的创建请求体
        /// </summary>
        private AssetBundleCreateRequest m_AssetBundleCreateRequest;

        /// <summary>
        /// 加载AB包
        /// </summary>
        internal override void Load() {
            if (m_AssetBundleCreateRequest != null)
                throw new Exception($"{nameof(BundleAsync)}.{nameof(Load)}() {nameof(m_AssetBundleCreateRequest)} is not null, {this}.");

            var file = BundleManager.instance.GetFileUrl(url);
#if UNITY_EDITOR || UNITY_STANDALONE
            if (!File.Exists(file)) throw new FileNotFoundException($"{nameof(BundleAsync)}.{nameof(Load)}() {nameof(file)} not exist, file:{file}.");
#endif

            m_AssetBundleCreateRequest = AssetBundle.LoadFromFileAsync(file, 0, BundleManager.instance.offset);
        }

        /// <summary>
        /// 卸载AB包
        /// </summary>
        internal override void UnLoad() {
            if (assetBundle) {
                assetBundle.Unload(true);
            }
            else {
                // 正在异步加载的资源也需要切到主线程释放
                if (m_AssetBundleCreateRequest != null) assetBundle = m_AssetBundleCreateRequest.assetBundle;
                if (assetBundle) assetBundle.Unload(true);
            }

            m_AssetBundleCreateRequest = null;
            done = false;
            reference = 0;
            assetBundle = null;
            isStreamedSceneAssetBundle = false;
        }

        internal override Object LoadAsset(string name, Type type) {
            if (string.IsNullOrEmpty(name)) throw new ArgumentException($"{nameof(BundleAsync)}.{nameof(LoadAsset)}() {nameof(name)} is null.");
            if (m_AssetBundleCreateRequest == null)
                throw new NullReferenceException($"{nameof(BundleAsync)}.{nameof(LoadAsset)}() {nameof(m_AssetBundleCreateRequest)} is null.");
            if (assetBundle == null) assetBundle = m_AssetBundleCreateRequest.assetBundle;
            return assetBundle.LoadAsset(name, type);
        }

        internal override AssetBundleRequest LoadAssetAsync(string name, Type type) {
            if (string.IsNullOrEmpty(name)) throw new ArgumentException($"{nameof(BundleAsync)}.{nameof(LoadAssetAsync)}() {nameof(name)} is null.");
            if (m_AssetBundleCreateRequest == null)
                throw new NullReferenceException($"{nameof(BundleAsync)}.{nameof(LoadAssetAsync)}() {nameof(m_AssetBundleCreateRequest)} is null.");
            if (assetBundle == null) assetBundle = m_AssetBundleCreateRequest.assetBundle;
            return assetBundle.LoadAssetAsync(name, type);
        }

        internal override bool Update() {
            if (done) return true;

            if (dependencies != null)
                foreach (var dependency in dependencies)
                    if (!dependency.done)
                        return false;

            if (!m_AssetBundleCreateRequest.isDone) return false;

            done = true;
            assetBundle = m_AssetBundleCreateRequest.assetBundle;
            isStreamedSceneAssetBundle = assetBundle.isStreamedSceneAssetBundle;

            if (reference == 0) UnLoad();

            return true;
        }
    }
}