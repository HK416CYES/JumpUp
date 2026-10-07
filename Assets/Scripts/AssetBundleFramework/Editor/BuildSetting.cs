using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml.Serialization;
using UnityEditor;

namespace AssetBundleFramework.Editor {
    public class BuildSetting : ISupportInitialize {
        [DisplayName("项目名称")]
        [XmlAttribute("ProjectName")]
        public string projectName { get; set; }

        [DisplayName("后缀列表")]
        [XmlElement("SuffixList")]
        public List<string> suffixList { get; set; } = new();

        [DisplayName("打包文件目录")]
        [XmlAttribute("BuildRoot")]
        public string buildRoot { get; set; }

        [DisplayName("打包选项")]
        [XmlElement("BuildItem")]
        public List<BuildItem> items { get; set; } = new();

        [XmlIgnore] public Dictionary<string, BuildItem> itemDic = new();

        public void BeginInit() {
        }

        public void EndInit() {
            buildRoot = Path.GetFullPath(buildRoot).Replace("\\", "/");
            itemDic.Clear();
            for (var i = 0; i < items.Count; i++) {
                var buildItem = items[i];
                if (buildItem.bundleType is EBundleType.All or EBundleType.Directory)
                    if (!Directory.Exists(buildItem.assetPath))
                        throw new Exception($"不存在资源路径：{buildItem.assetPath}");

                var prefixs = buildItem.suffix.Split('|');
                for (var j = 0; j < prefixs.Length; j++) {
                    var prefix = prefixs[j].Trim();
                    if (!string.IsNullOrEmpty(prefix)) buildItem.suffixes.Add(prefix);
                }

                if (!itemDic.TryAdd(buildItem.assetPath, buildItem)) throw new Exception($"重复的资源路径：{buildItem.assetPath}");
            }
        }

        /// <summary>
        /// 获取所有在打包设置的文件列表
        /// </summary>
        /// <returns></returns>
        public HashSet<string> Collect() {
            float min = Builder.collectRuleFileProgress.x, max = Builder.collectRuleFileProgress.y;
            EditorUtility.DisplayProgressBar($"{nameof(Collect)}", "搜集打包规则资源", min);

            for (var i = 0; i < items.Count; i++) {
                var buildItem_i = items[i];
                if (buildItem_i.ResourceType != EResourceType.Direct) continue;
                buildItem_i.ignorePaths.Clear();
                for (var j = 0; j < items.Count; j++) {
                    var buildItem_j = items[j];
                    if (i == j || buildItem_j.ResourceType != EResourceType.Direct) continue;
                    if (buildItem_j.assetPath.StartsWith(buildItem_i.assetPath, StringComparison.InvariantCulture)) buildItem_i.ignorePaths.Add(buildItem_j.assetPath);
                }
            }

            HashSet<string> files = new();
            for (var i = 0; i < items.Count; i++) {
                var buildItem = items[i];
                EditorUtility.DisplayProgressBar($"{nameof(Collect)}", "搜集打包规则资源", min + (max - min) * i / (items.Count - 1));

                if (buildItem.ResourceType != EResourceType.Direct) continue;

                var tempFiles = Builder.GetFiles(buildItem.assetPath, null, buildItem.suffixes.ToArray());
                for (var j = 0; j < tempFiles.Count; j++) {
                    var file = tempFiles[j];
                    if (IsIgnore(buildItem.ignorePaths, file)) continue;
                    files.Add(file);
                }

                EditorUtility.DisplayProgressBar($"{nameof(Collect)}", "搜集打包设置资源", (float)(i + 1) / items.Count);
            }

            return files;
        }

        /// <summary>
        /// 文件是否在忽略列表中
        /// </summary>
        /// <param name="ignoreList"></param>
        /// <param name="file"></param>
        /// <returns></returns>
        public bool IsIgnore(List<string> ignoreList, string file) {
            foreach (var ignorePath in ignoreList) {
                if (string.IsNullOrEmpty(ignorePath)) continue;
                if (file.StartsWith(ignorePath, StringComparison.InvariantCulture)) return true;
            }

            return false;
        }

        public BuildItem GetBuildItem(string assetUrl) {
            BuildItem item = null;
            foreach (var tempItem in items) {
                if (!assetUrl.StartsWith(tempItem.assetPath, StringComparison.InvariantCulture)) continue;
                // 找到优先级最高的Rule，路径越长优先级越高
                if (item == null || item.assetPath.Length < tempItem.assetPath.Length) item = tempItem;
            }

            return item;
        }

        /// <summary>
        /// 获取Bundle名
        /// </summary>
        /// <param name="assetUrl"></param>
        /// <param name="resourceType"></param>
        /// <returns></returns>
        public string GetBundleName(string assetUrl, EResourceType resourceType) {
            var buildItem = GetBuildItem(assetUrl);
            if (buildItem == null) return null;
            var name = "";
            if (buildItem.ResourceType == EResourceType.Dependency) {
                var extension = Path.GetExtension(assetUrl).ToLower();
                var exist = false;
                foreach (var suffix in buildItem.suffixes)
                    if (suffix == extension)
                        exist = true;

                if (!exist) return null;
            }

            switch (buildItem.bundleType) {
                case EBundleType.File:
                    name = $"{assetUrl}{Builder.BUNDLE_SUFFIX}".ToLowerInvariant();
                    break;
                case EBundleType.Directory:
                    name = $"{assetUrl.Substring(0, assetUrl.LastIndexOf('/'))}{Builder.BUNDLE_SUFFIX}".ToLowerInvariant();
                    break;
                case EBundleType.All:
                    name = buildItem.assetPath;
                    if (buildItem.assetPath[^1] == '/') name = buildItem.assetPath.Substring(0, buildItem.assetPath.Length - 1);
                    name = $"{name}{Builder.BUNDLE_SUFFIX}".ToLowerInvariant();
                    break;
                default:
                    throw new Exception($"无法获取{assetUrl}的BundleName");
            }

            buildItem.Count += 1;
            return name;
        }
    }
}