namespace AssetBundleFramework.Editor {
    /// <summary>
    /// 控制AB粒度
    /// </summary>
    public enum EBundleType {
        /// <summary>
        /// 以文件作为AB名（最小粒度）
        /// </summary>
        File,

        /// <summary>
        /// 以目录作为AB名
        /// </summary>
        Directory,

        /// <summary>
        /// 以所有作为AB名
        /// </summary>
        All
    }
}