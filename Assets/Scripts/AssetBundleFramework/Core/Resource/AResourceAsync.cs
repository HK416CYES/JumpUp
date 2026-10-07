namespace AssetBundleFramework.Core.Resource {
    internal abstract class AResourceAsync : AResource {
        internal abstract bool Update();

        /// <summary>
        /// 异步加载资源
        /// </summary>
        internal abstract void LoadAssetAsync();
    }
}