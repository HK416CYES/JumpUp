using System;
using AssetBundleFramework.Core.Bundle;
using UnityEngine;
using Object = UnityEngine.Object;

namespace AssetBundleFramework.Core.Resource {
    internal class Resource : AResource {
        public override bool keepWaiting => !done;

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
            if (string.IsNullOrEmpty(url)) throw new Exception($"{nameof(Resource)}.{nameof(Load)}() {nameof(url)} is null.");
            if (bundle != null) throw new Exception($"{nameof(Resource)}.{nameof(Load)}() {nameof(bundle)} is not null.");

            if (!ResourceManager.instance.ResourceBundleDic.TryGetValue(url, out var bundleUrl))
                throw new Exception($"{nameof(Resource)}.{nameof(Load)}() {nameof(bundleUrl)} is null.");

            bundle = BundleManager.instance.Load(bundleUrl);
            LoadAsset();
        }

        internal override void UnLoad() {
            if (bundle == null) throw new Exception($"{nameof(Resource)}.{nameof(UnLoad)}() {nameof(bundle)} is null.");
            if (asset != null && asset is not GameObject) {
                Resources.UnloadAsset(asset);
                asset = null;
            }

            BundleManager.instance.UnLoad(bundle);
            bundle = null;
            awaiter = null;
            finishedCallback = null;
        }

        /// <summary>
        /// 加载资源
        /// </summary>
        internal override void LoadAsset() {
            if (bundle == null) throw new Exception($"{nameof(Resource)}.{nameof(LoadAsset)}() {nameof(bundle)} is null.");
            FreshAsyncAsset();

            if (!bundle.isStreamedSceneAssetBundle) asset = bundle.LoadAsset(url, typeof(Object));

            done = true;

            if (finishedCallback != null) {
                var tempCallback = finishedCallback;
                finishedCallback = null;
                tempCallback(this);
            }
        }
    }
}