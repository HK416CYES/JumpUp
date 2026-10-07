using System;
using System.Collections.Generic;
using System.IO;
using AssetBundleFramework.Core.Bundle;
using UnityEngine;
using UnityEngine.PlayerLoop;

namespace AssetBundleFramework.Core.Resource {
    public class ResourceManager {
        public static ResourceManager instance { get; } = new();

        private const string MANIFEST_BUNDLE = "manifest.ab";
        private const string RESOURCE_ASSET_NAME = "Assets/Temp/Resource.bytes";
        private const string BUNDLE_ASSET_NAME = "Assets/Temp/Bundle.bytes";
        private const string DEPENDENCY_ASSET_NAME = "Assets/Temp/Dependency.bytes";

        /// <summary> 保存资源对应的Bundle </summary>
        internal Dictionary<string, string> ResourceBundleDic = new();

        /// <summary> 保存资源的依赖关系 </summary>
        internal Dictionary<string, List<string>> ResourceDependencyDic = new();

        /// <summary> 所有的资源集合 </summary>
        private Dictionary<string, AResource> m_ResourceDic = new();

        /// <summary> 需要释放的资源 </summary>
        private LinkedList<AResource> m_NeedUnloadList = new();

        /// <summary> 异步加载集合 </summary>
        private List<AResourceAsync> m_AsyncList = new();

        private bool m_Editor;

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="platform">平台</param>
        /// <param name="getFileCallback">获取资源真实路径回调</param>
        /// <param name="editor">是否使用AssetDataBase加载</param>
        /// <param name="offest">获取Bundle的偏移</param>
        public void Initialize(string platform, Func<string, string> getFileCallback, bool editor, ulong offest) {
            m_Editor = editor;
            if (m_Editor) return;

            BundleManager.instance.Initialize(platform, getFileCallback, offest);

            var manifestBundleFile = getFileCallback(MANIFEST_BUNDLE);
            var manifestAssetBundle = AssetBundle.LoadFromFile(manifestBundleFile, 0, offest);

            var resourceTextAsset = manifestAssetBundle.LoadAsset(RESOURCE_ASSET_NAME) as TextAsset;
            var bundleTextAsset = manifestAssetBundle.LoadAsset(BUNDLE_ASSET_NAME) as TextAsset;
            var dependencyTextAsset = manifestAssetBundle.LoadAsset(DEPENDENCY_ASSET_NAME) as TextAsset;

            var resourcesBytes = resourceTextAsset.bytes;
            var bundleBytes = bundleTextAsset.bytes;
            var dependencyBytes = dependencyTextAsset.bytes;

            manifestAssetBundle.Unload(true);
            manifestAssetBundle = null;

            Dictionary<ushort, string> assetUrlDic = new(); // 保存id对应的assetUrl

            #region 读取资源信息

            {
                MemoryStream resourceMs = new(resourcesBytes);
                BinaryReader resourceBr = new(resourceMs);
                var resourceCount = resourceBr.ReadUInt16(); // 资源个数
                for (ushort i = 0; i < resourceCount; i++) {
                    var assetUrl = resourceBr.ReadString();
                    assetUrlDic.Add(i, assetUrl);
                }
            }

            #endregion

            #region 读取Bundle信息

            {
                ResourceBundleDic.Clear();
                MemoryStream bundleMs = new(bundleBytes);
                BinaryReader bundleBr = new(bundleMs);
                var bundleCount = bundleBr.ReadUInt16();
                for (ushort i = 0; i < bundleCount; i++) {
                    var bundleUrl = bundleBr.ReadString();
                    var resourceCount = bundleBr.ReadUInt16();
                    for (var j = 0; j < resourceCount; j++) {
                        var assetId = bundleBr.ReadUInt16();
                        var assetUrl = assetUrlDic[assetId];
                        ResourceBundleDic.Add(assetUrl, bundleUrl);
                    }
                }
            }

            #endregion

            #region 读取资源依赖信息

            {
                ResourceDependencyDic.Clear();
                MemoryStream dependencyMs = new(dependencyBytes);
                BinaryReader dependencyBr = new(dependencyMs);
                var dependencyCount = dependencyBr.ReadUInt16();
                for (var i = 0; i < dependencyCount; i++) {
                    var resourceCount = dependencyBr.ReadUInt16();
                    var assetId = dependencyBr.ReadUInt16();
                    var assetUrl = assetUrlDic[assetId];
                    List<string> dependencyList = new();
                    for (var j = 0; j < resourceCount - 1; j++) {
                        var dependencyAssetId = dependencyBr.ReadUInt16();
                        var dependencyUrl = assetUrlDic[dependencyAssetId];
                        dependencyList.Add(dependencyUrl);
                    }

                    ResourceDependencyDic.Add(assetUrl, dependencyList);
                }
            }

            #endregion
        }

        /// <summary>
        /// 加载资源（回调形式）
        /// </summary>
        /// <param name="url">资源url</param>
        /// <param name="async">是否异步</param>
        /// <param name="callback">完成后回调</param>
        public void LoadWithCallback(string url, bool async, Action<IResource> callback) {
            var resource = LoadInternal(url, async, false);
            if (resource.done) callback?.Invoke(resource);
            else resource.finishedCallback += callback;
        }

        /// <summary>
        /// 加载资源（直接返回，配合协程使用）
        /// </summary>
        /// <param name="url">资源url</param>
        /// <param name="async">是否异步</param>
        /// <returns></returns>
        public IResource Load(string url, bool async) {
            return LoadInternal(url, async, false);
        }

        /// <summary>
        /// 加载资源（await异步形式）
        /// </summary>
        /// <param name="url"></param>
        /// <returns></returns>
        public ResourceAwaiter LoadWithAwaiter(string url) {
            var resource = LoadInternal(url, true, false);
            if (resource.done) {
                if (resource.awaiter == null) {
                    resource.awaiter = new ResourceAwaiter();
                    resource.awaiter.SetResult(resource);
                }

                return resource.awaiter;
            }

            if (resource.awaiter == null) resource.awaiter = new ResourceAwaiter();

            return resource.awaiter;
        }

        private AResource LoadInternal(string url, bool async, bool dependency) {
            if (m_ResourceDic.TryGetValue(url, out var resource)) {
                if (resource.reference == 0) m_NeedUnloadList.Remove(resource);
                resource.AddReference();
                return resource;
            }

            if (m_Editor) {
                resource = new EditorResource();
            }
            else if (async) {
                ResourceAsync resourceAsync = new();
                m_AsyncList.Add(resourceAsync);
                resource = resourceAsync;
            }
            else {
                resource = new Resource();
            }

            resource.url = url;
            m_ResourceDic.Add(url, resource);

            ResourceDependencyDic.TryGetValue(url, out var dependencies);
            if (dependencies != null && dependencies.Count > 0) {
                resource.dependencies = new AResource[dependencies.Count];
                for (var i = 0; i < dependencies.Count; i++) {
                    var dependencyUrl = dependencies[i];
                    resource.dependencies[i] = LoadInternal(dependencyUrl, async, false);
                }
            }

            resource.AddReference();
            resource.Load();
            return resource;
        }

        /// <summary>
        /// 释放资源
        /// </summary>
        /// <param name="resource"></param>
        public void Unload(IResource resource) {
            if (resource == null) throw new ArgumentException($"{nameof(ResourceManager)}.{nameof(Unload)}() {nameof(resource)} is null.");

            var aResource = resource as AResource;
            aResource.ReduceReference();
            if (aResource.reference == 0) WillUnLoad(aResource);
        }

        /// <summary>
        /// 即将要释放的资源
        /// </summary>
        /// <param name="resource"></param>
        private void WillUnLoad(AResource resource) {
            m_NeedUnloadList.AddLast(resource);
        }

        public void Update() {
            BundleManager.instance.Update();
            for (var i = 0; i < m_AsyncList.Count; i++) {
                var resourceAsync = m_AsyncList[i];
                if (resourceAsync.Update()) {
                    m_AsyncList.RemoveAt(i);
                    i--;

                    resourceAsync.awaiter?.SetResult(resourceAsync);
                }
            }
        }

        public void LateUpdate() {
            if (m_NeedUnloadList.Count != 0)
                while (m_NeedUnloadList.Count > 0) {
                    var resource = m_NeedUnloadList.First.Value;
                    m_NeedUnloadList.RemoveFirst();
                    if (resource == null) continue;
                    m_ResourceDic.Remove(resource.url);
                    resource.UnLoad();
                    if (resource.dependencies != null)
                        foreach (var dependency in resource.dependencies)
                            Unload(dependency);
                }

            BundleManager.instance.LateUpdate();
        }
    }
}