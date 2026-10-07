using System;
using UnityEngine;
using Object = UnityEngine.Object;

namespace AssetBundleFramework.Core.Resource {
    internal class EditorResource : AResource {
        public override bool keepWaiting => !done;

        public override T GetAsset<T>() {
            var tempAsset = asset;
            var type = typeof(T);

            if (type == typeof(Sprite)) {
                if (asset is Sprite) {
                    return tempAsset as T;
                }
                else {
#if UNITY_EDITOR
                    if (tempAsset && tempAsset is not GameObject) Resources.UnloadAsset(tempAsset);
                    asset = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>(url);
#endif
                    return asset as T;
                }
            }
            else {
                return tempAsset as T;
            }
        }

        internal override void Load() {
            if (string.IsNullOrEmpty(url)) throw new ArgumentException($"{nameof(EditorResource)}.{nameof(Load)}() {nameof(url)} is null.");
            LoadAsset();
        }

        internal override void UnLoad() {
            if (asset != null && asset is not GameObject) {
                Resources.UnloadAsset(asset);
                asset = null;
            }

            asset = null;
            awaiter = null;
            finishedCallback = null;
        }

        internal override void LoadAsset() {
#if UNITY_EDITOR
            asset = UnityEditor.AssetDatabase.LoadAssetAtPath<Object>(url);
#endif
            done = true;

            if (finishedCallback != null) {
                var tempCallback = finishedCallback;
                finishedCallback = null;
                tempCallback(this);
            }
        }
    }
}