using System;
using System.Collections.Generic;
using UnityEngine;
using Object = System.Object;

namespace AssetBundleFramework.Core.Bundle {
    internal class BundleManager {
        public static BundleManager instance { get; } = new();

        /// <summary> 加载Bundle开始的偏移 </summary>
        internal ulong offset { get; private set; }

        /// <summary> 获取资源真实路径回调 </summary>
        private Func<string, string> m_GetFileCallback;

        /// <summary> Bundle依赖管理信息 </summary>
        private AssetBundleManifest m_AssetBundleManifest;

        /// <summary> 所有已加载的Bundle </summary>
        private Dictionary<string, ABundle> m_BundleDic = new();

        /// <summary> 异步创建Bundle时先保存到此列表 </summary>
        private List<ABundleAsync> m_AsyncList = new();

        /// <summary> 需要释放的Bundle </summary>
        private LinkedList<ABundle> m_NeedUnLoadList = new();

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="platform">平台</param>
        /// <param name="getFileCallback">获取资源真实路径回调</param>
        /// <param name="offest">获取Bundle的偏移</param>
        internal void Initialize(string platform, Func<string, string> getFileCallback, ulong offest) {
            m_GetFileCallback = getFileCallback;
            offset = offest;

            var assetBundleManifestFile = getFileCallback(platform);
            var manifestAssetBundle = AssetBundle.LoadFromFile(assetBundleManifestFile, 0, offset);
            if (manifestAssetBundle == null)
                throw new Exception($"{nameof(BundleManager)}.{nameof(Initialize)}() failed to load manifest bundle: {assetBundleManifestFile}");
            var objs = manifestAssetBundle.LoadAllAssets();
            if (objs.Length == 0) throw new Exception($"{nameof(BundleManager)}.{nameof(Initialize)}() AssetBundleManifest load failed");
            m_AssetBundleManifest = objs[0] as AssetBundleManifest;
            if (m_AssetBundleManifest == null)
                throw new Exception($"{nameof(BundleManager)}.{nameof(Initialize)}() AssetBundleManifest asset is missing");
        }

        /// <summary>
        /// 同步加载Bundle
        /// </summary>
        /// <param name="url">资源路径</param>
        /// <returns></returns>
        internal ABundle Load(string url) {
            return LoadInternal(url, false);
        }

        /// <summary>
        /// 卸载Bundle
        /// </summary>
        /// <param name="bundle"></param>
        internal void UnLoad(ABundle bundle) {
            if (bundle == null) throw new ArgumentNullException($"{nameof(BundleManager)}.{nameof(UnLoad)}() bundle is null.");
            bundle.ReduceReference();
            if (bundle.reference == 0) WillUnload(bundle);
        }

        /// <summary>
        /// 即将要释放的资源
        /// </summary>
        /// <param name="bundle"></param>
        private void WillUnload(ABundle bundle) {
            m_NeedUnLoadList.AddLast(bundle);
        }

        /// <summary>
        /// 异步加载Bundle
        /// </summary>
        /// <param name="url">资源路径</param>
        /// <returns></returns>
        internal ABundle LoadAsync(string url) {
            return LoadInternal(url, true);
        }

        /// <summary>
        /// 内部加载Bundle
        /// </summary>
        /// <param name="url">资源路径</param>
        /// <param name="async">是否异步</param>
        /// <returns>Bundle对象</returns>
        private ABundle LoadInternal(string url, bool async) {
            ABundle bundle;
            if (m_BundleDic.TryGetValue(url, out bundle)) {
                if (bundle.reference == 0) m_NeedUnLoadList.Remove(bundle);
                bundle.AddReference();
                return bundle;
            }

            if (async) {
                bundle = new BundleAsync();
                bundle.url = url;
                m_AsyncList.Add((ABundleAsync)bundle);
            }
            else {
                bundle = new Bundle();
                bundle.url = url;
            }

            m_BundleDic.Add(url, bundle);
            var dependencies = m_AssetBundleManifest.GetDirectDependencies(url);
            if (dependencies.Length > 0) {
                bundle.dependencies = new ABundle[dependencies.Length];
                for (var i = 0; i < dependencies.Length; i++) {
                    var dependencyUrl = dependencies[i];
                    bundle.dependencies[i] = LoadInternal(dependencyUrl, async);
                }
            }

            bundle.AddReference();
            bundle.Load();
            return bundle;
        }

        /// <summary>
        /// 获取Bundle绝对路径
        /// </summary>
        /// <param name="url"></param>
        /// <returns></returns>
        internal string GetFileUrl(string url) {
            if (m_GetFileCallback == null) throw new Exception($"{nameof(BundleManager)}.{nameof(GetFileUrl)}() {nameof(m_GetFileCallback)} is null.");
            return m_GetFileCallback(url);
        }


        public void Update() {
            for (var i = 0; i < m_AsyncList.Count; i++)
                if (m_AsyncList[i].Update()) {
                    m_AsyncList.RemoveAt(i);
                    i--;
                }
        }

        public void LateUpdate() {
            if (m_NeedUnLoadList.Count == 0) return;

            while (m_NeedUnLoadList.Count > 0) {
                var bundle = m_NeedUnLoadList.First.Value;
                m_NeedUnLoadList.RemoveFirst();
                if (bundle == null) continue;

                m_BundleDic.Remove(bundle.url);

                if (!bundle.done && bundle is BundleAsync bundleAsync)
                    if (m_AsyncList.Contains(bundleAsync))
                        m_AsyncList.Remove(bundleAsync);

                bundle.UnLoad();

                if (bundle.dependencies != null)
                    foreach (var dependency in bundle.dependencies)
                        UnLoad(dependency);
            }
        }
    }
}
