using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using AssetBundleFramework.Core;
using UnityEditor;
using UnityEngine;

namespace AssetBundleFramework.Editor {
    public class Builder {
        #region Progresses

        public static readonly Vector2 collectRuleFileProgress = new(0, 0.2f);
        public static readonly Vector2 ms_GetDependencyProgress = new(0.2f, 0.4f);
        public static readonly Vector2 ms_CollectBundleInfoProgress = new(0.4f, 0.5f);
        public static readonly Vector2 ms_GenerateBuildInfoProgress = new(0.5f, 0.6f);
        public static readonly Vector2 ms_BuildBundleProgress = new(0.6f, 0.7f);
        public static readonly Vector2 ms_ClearBundleProgress = new(0.7f, 0.9f);
        public static readonly Vector2 ms_BuildManifestProgress = new(0.9f, 1);

        #endregion

        #region Profilers

        private static readonly Profiler ms_BuildProfiler = new(nameof(Builder));
        private static readonly Profiler ms_LoadBuildSettingProfiler = ms_BuildProfiler.CreateChild(nameof(LoadSetting));
        private static readonly Profiler ms_SwitchPlatformProfiler = ms_BuildProfiler.CreateChild(nameof(SwitchPlatform));

        private static readonly Profiler ms_CollectProfiler = ms_BuildProfiler.CreateChild(nameof(Collect));
        private static readonly Profiler ms_CollectBuildSettingFileProfiler = ms_CollectProfiler.CreateChild("CollectBuildSettingFile");
        private static readonly Profiler ms_CollectDependencyProfiler = ms_CollectProfiler.CreateChild(nameof(CollectDependency));
        private static readonly Profiler ms_CollectBundleProfiler = ms_CollectProfiler.CreateChild(nameof(CollectBundle));
        private static readonly Profiler ms_CheckCircularBundleDependenciesProfiler = ms_CollectProfiler.CreateChild(nameof(CheckCircularBundleDependencies));
        private static readonly Profiler ms_GenerateManifestProfiler = ms_CollectProfiler.CreateChild(nameof(GenerateManifest));

        private static readonly Profiler ms_BuildBundleProfiler = ms_BuildProfiler.CreateChild(nameof(BuildBundle));
        private static readonly Profiler ms_ClearBundleProfiler = ms_BuildProfiler.CreateChild(nameof(ClearAssetBundle));
        private static readonly Profiler ms_BuildManifestBundleProfiler = ms_BuildProfiler.CreateChild(nameof(BuildManifest));

        #endregion

#if UNITY_IOS
        private const string PLATFORM = "ios";
#elif UNITY_ANDROID
        private const string PLATFORM = "android";
#else
        private const string PLATFORM = "windows";
#endif

        public const string BUNDLE_SUFFIX = ".ab";
        public const string BUNDLE_MANIFEST_SUFFIX = ".manifest";
        public const string MANIFEST = "manifest";

        public static readonly ParallelOptions ParallelOptions = new() {
            MaxDegreeOfParallelism = Environment.ProcessorCount * 2
        };

        public static readonly BuildAssetBundleOptions BuildAssetBundleOptions =
            BuildAssetBundleOptions.ChunkBasedCompression |
            //BuildAssetBundleOptions.DeterministicAssetBundle |
            BuildAssetBundleOptions.StrictMode |
            BuildAssetBundleOptions.DisableLoadAssetByFileName |
            BuildAssetBundleOptions.DisableLoadAssetByFileNameWithExtension;

        /// <summary> 打包设置 </summary>
        public static BuildSetting buildSetting { get; private set; }

        /// <summary> 打包目录 </summary>
        public static string buildPath { get; set; }

        /// <summary> 临时目录，临时生成的文件都统一放在该目录 </summary>
        public static readonly string TempPath = Path.GetFullPath(Path.Combine(Application.dataPath, "Temp")).Replace("\\", "/");

        /// <summary> 资源描述文本文件 </summary>
        public static readonly string ResourcePath_Text = $"{TempPath}/Resource.txt";

        /// <summary> 资源描述二进制文件 </summary>
        public static readonly string ResourcePath_Binary = $"{TempPath}/Resource.bytes";

        /// <summary> Bundle描述文本文件 </summary>
        public static readonly string BundlePath_Text = $"{TempPath}/Bundle.txt";

        /// <summary> Bundle描述二进制文件 </summary>
        public static readonly string BundlePath_Binary = $"{TempPath}/Bundle.bytes";

        /// <summary> 资源依赖描述文本文件 </summary>
        public static readonly string DependencyPath_Text = $"{TempPath}/Dependency.txt";

        /// <summary> 资源依赖描述二进制文件 </summary>
        public static readonly string DependencyPath_Binary = $"{TempPath}/Dependency.bytes";

        /// <summary> 打包配置文件路径 </summary>
        public static readonly string BuildSettingPath = Path.GetFullPath("BuildSetting.xml").Replace("\\", "/");

        /// <summary> 临时目录，临时文件的AB包放在该文件夹，打包完成后移除 </summary>
        public static readonly string TempBuildPath = Path.GetFullPath(Path.Combine(Application.dataPath, "../TempBuild")).Replace('\\', '/');

        #region Build MenuItem

        [MenuItem("Tools/ResBuild/Windows")]
        public static void BuildWindows() {
            Build();
        }

        public static void SwitchPlatform() {
            var platform = PLATFORM;
            switch (platform) {
                case "windows":
                    EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Standalone, BuildTarget.StandaloneWindows64);
                    break;
                case "android":
                    EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
                    break;
                case "ios":
                    EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.iOS, BuildTarget.iOS);
                    break;
            }
        }

        private static BuildSetting LoadSetting(string settingPath) {
            buildSetting = XmlUtility.Read<BuildSetting>(settingPath);
            if (buildSetting == null) throw new Exception($"Load BuildSetting failed, SettingPath:  {settingPath}");
            ((ISupportInitialize)buildSetting)?.EndInit();

            buildPath = Path.GetFullPath(buildSetting.buildRoot).Replace("\\", "/");
            if (buildPath.Length > 0 && buildPath[^1] != '/') buildPath += "/";

            buildPath += $"{PLATFORM}/";

            return buildSetting;
        }

        /// <summary>
        /// 收集AB包信息
        /// </summary>
        /// <returns></returns>
        private static Dictionary<string, List<string>> Collect() {
            // 获取所有在打包设置中的文件列表
            var files = Profile(ms_CollectBuildSettingFileProfiler, buildSetting.Collect);

            // 搜集所有文件的依赖关系
            var dependencyDic = Profile(ms_CollectDependencyProfiler, () => CollectDependency(files));

            // 标记所有资源信息
            Dictionary<string, EResourceType> assetDic = new();
            // 被打包配置分析到的直接设置为Direct
            foreach (var url in files) assetDic.Add(url, EResourceType.Direct);
            // 依赖的资源标记为Dependency
            foreach (var url in dependencyDic.Keys) assetDic.TryAdd(url, EResourceType.Dependency);

            // 保存Bundle对应的资源集合
            var bundleDic = Profile(ms_CollectBundleProfiler, () => CollectBundle(buildSetting, assetDic, dependencyDic));

            // 校验跨Bundle的资源依赖是否形成环路，环路会导致Bundle之间相互依赖。
            Profile(ms_CheckCircularBundleDependenciesProfiler, () => CheckCircularBundleDependencies(bundleDic, dependencyDic));

            // 生成Manifest文件
            Profile(ms_GenerateManifestProfiler, () => GenerateManifest(assetDic, bundleDic, dependencyDic));

            return bundleDic;
        }

        /// <summary>
        /// 收集指定文件集合的所有依赖信息
        /// </summary>
        /// <param name="files"></param>
        /// <returns></returns>
        private static Dictionary<string, List<string>> CollectDependency(ICollection<string> files) {
            float min = ms_GetDependencyProgress.x, max = ms_GetDependencyProgress.y;
            Dictionary<string, List<string>> dependencyDic = new();
            List<string> fileList = new(files);
            for (var i = 0; i < fileList.Count; i++) {
                var assetUrl = fileList[i];
                if (dependencyDic.ContainsKey(assetUrl)) continue;
                if (i % 10 == 0) {
                    var progress = min + (max - min) * i / fileList.Count * 3;
                    EditorUtility.DisplayProgressBar($"{nameof(CollectDependency)}", "搜集依赖信息", progress);
                }

                var dependencies = AssetDatabase.GetDependencies(assetUrl, false);
                List<string> dependencyList = new(dependencies.Length);
                foreach (var tempAssetUrl in dependencies) {
                    var extension = Path.GetExtension(tempAssetUrl).ToLower();
                    if (string.IsNullOrEmpty(extension) || extension == ".cs" || extension == ".dll") continue;
                    dependencyList.Add(tempAssetUrl);
                    if (!fileList.Contains(tempAssetUrl)) fileList.Add(tempAssetUrl);
                }

                dependencyDic.Add(assetUrl, dependencyList);
            }

            return dependencyDic;
        }

        private static Dictionary<string, List<string>> CollectBundle(BuildSetting buildSetting, Dictionary<string, EResourceType> assetDic, Dictionary<string, List<string>> dependencyDic) {
            float min = ms_CollectBundleInfoProgress.x, max = ms_CollectBundleInfoProgress.y;
            EditorUtility.DisplayProgressBar($"{nameof(CollectBundle)}", "搜集bundle信息", min);
            Dictionary<string, List<string>> bundleDic = new();
            List<string> notInRuleList = new();
            var index = 0;
            foreach (var pair in assetDic) {
                index++;
                var assetUrl = pair.Key;
                var bundleName = buildSetting.GetBundleName(assetUrl, pair.Value);

                // 没有bundleName的资源为外部资源
                if (bundleName == null) {
                    notInRuleList.Add(assetUrl);
                    continue;
                }

                if (!bundleDic.TryGetValue(bundleName, out var list)) {
                    list = new List<string>();
                    bundleDic.Add(bundleName, list);
                }

                list.Add(assetUrl);
                EditorUtility.DisplayProgressBar($"{nameof(CollectBundle)}", "搜集bundle信息", min + (max - min) * index / assetDic.Count);
            }

            if (notInRuleList.Count > 0) {
                var message = string.Empty;
                for (var i = 0; i < notInRuleList.Count; i++) message += '\n' + notInRuleList[i];
                EditorUtility.ClearProgressBar();
                throw new Exception($"资源不在打包规则，或者后缀不匹配！\n{message}");
            }

            foreach (var list in bundleDic.Values) list.Sort();

            return bundleDic;
        }

        /// <summary>
        /// 检查跨Bundle的资源依赖环路。
        /// 同一Bundle内的资源互相引用无需额外加载Bundle，因此不视为AB包环路。
        /// </summary>
        private static void CheckCircularBundleDependencies(Dictionary<string, List<string>> bundleDic, Dictionary<string, List<string>> dependencyDic) {
            // 资源到Bundle的反向索引。
            Dictionary<string, string> assetBundleDic = new();
            foreach (var (bundleName, assets) in bundleDic)
            foreach (var assetUrl in assets)
                assetBundleDic.Add(assetUrl, bundleName);

            // 图中的边为：依赖Bundle -> 使用该依赖的Bundle。
            // 因此拓扑顺序会先得到依赖Bundle，再得到依赖它的Bundle。
            Dictionary<string, HashSet<string>> bundleGraph = new();
            Dictionary<string, int> inDegreeDic = new();
            Dictionary<(string from, string to), List<(string asset, string dependency)>> edgeAssetsDic = new();
            foreach (var bundleName in bundleDic.Keys) {
                bundleGraph.Add(bundleName, new HashSet<string>());
                inDegreeDic.Add(bundleName, 0);
            }

            foreach (var (assetUrl, dependencyAssets) in dependencyDic) {
                if (!assetBundleDic.TryGetValue(assetUrl, out var assetBundle)) continue;
                foreach (var dependencyAssetUrl in dependencyAssets) {
                    if (!assetBundleDic.TryGetValue(dependencyAssetUrl, out var dependencyBundle)) continue;
                    if (assetBundle == dependencyBundle) continue;

                    var edge = (dependencyBundle, assetBundle);
                    if (!edgeAssetsDic.TryGetValue(edge, out var assetDependencies)) {
                        assetDependencies = new List<(string asset, string dependency)>();
                        edgeAssetsDic.Add(edge, assetDependencies);
                    }

                    assetDependencies.Add((assetUrl, dependencyAssetUrl));
                    if (bundleGraph[dependencyBundle].Add(assetBundle)) inDegreeDic[assetBundle]++;
                }
            }

            // Kahn拓扑排序：无法被移除的节点说明图中存在环路。
            Queue<string> readyBundles = new();
            foreach (var (bundleName, inDegree) in inDegreeDic)
                if (inDegree == 0)
                    readyBundles.Enqueue(bundleName);

            var sortedCount = 0;
            while (readyBundles.Count > 0) {
                var bundleName = readyBundles.Dequeue();
                sortedCount++;
                foreach (var dependentBundle in bundleGraph[bundleName]) {
                    inDegreeDic[dependentBundle]--;
                    if (inDegreeDic[dependentBundle] == 0) readyBundles.Enqueue(dependentBundle);
                }
            }

            if (sortedCount == bundleGraph.Count) return;

            // 在拓扑排序剩余节点中恢复具体环路，便于报告导致Bundle环路的资源路径。
            HashSet<string> remainingBundles = new();
            foreach (var (bundleName, inDegree) in inDegreeDic)
                if (inDegree > 0)
                    remainingBundles.Add(bundleName);

            Dictionary<string, int> visitStates = new(); // 0: 未访问，1: 当前DFS路径，2: 已完成
            List<string> path = new();
            List<List<string>> cycles = new();

            void FindCycles(string bundleName) {
                visitStates[bundleName] = 1;
                path.Add(bundleName);

                foreach (var dependentBundle in bundleGraph[bundleName]) {
                    if (!remainingBundles.Contains(dependentBundle)) continue;

                    visitStates.TryGetValue(dependentBundle, out var state);
                    if (state == 0) {
                        FindCycles(dependentBundle);
                    }
                    else if (state == 1) {
                        var cycleStart = path.IndexOf(dependentBundle);
                        List<string> cycle = new();
                        for (var i = cycleStart; i < path.Count; i++) cycle.Add(path[i]);
                        cycle.Add(dependentBundle);
                        cycles.Add(cycle);
                    }
                }

                path.RemoveAt(path.Count - 1);
                visitStates[bundleName] = 2;
            }

            foreach (var bundleName in remainingBundles)
                if (!visitStates.TryGetValue(bundleName, out var state) || state == 0)
                    FindCycles(bundleName);

            StringBuilder message = new();
            message.AppendLine("检测到AssetBundle循环依赖，已停止打包。");
            foreach (var cycle in cycles) {
                message.AppendLine($"Bundle环路：{string.Join(" -> ", cycle)}");
                for (var i = 0; i < cycle.Count - 1; i++) {
                    var edge = (cycle[i], cycle[i + 1]);
                    if (!edgeAssetsDic.TryGetValue(edge, out var assetDependencies)) continue;
                    foreach (var (assetUrl, dependencyAssetUrl) in assetDependencies)
                        message.AppendLine($"  {assetUrl} 依赖 {dependencyAssetUrl}");
                }
            }

            // 理论上Kahn排序检测到环路时必能恢复至少一条DFS环路；保留兜底信息便于诊断异常数据。
            if (cycles.Count == 0)
                message.AppendLine($"无法完成拓扑排序的Bundle：{string.Join("、", remainingBundles)}");

            EditorUtility.ClearProgressBar();
            throw new Exception(message.ToString());
        }

        /// <summary>
        /// 生成资源描述文件
        /// </summary>
        /// <param name="assetDic"></param>
        /// <param name="bundleDic"></param>
        /// <param name="dependencyDic"></param>
        public static void GenerateManifest(Dictionary<string, EResourceType> assetDic, Dictionary<string, List<string>> bundleDic, Dictionary<string, List<string>> dependencyDic) {
            float min = ms_GenerateBuildInfoProgress.x, max = ms_GenerateBuildInfoProgress.y;
            EditorUtility.DisplayProgressBar($"{nameof(GenerateManifest)}", "生成打包信息", min);

            // 生成临时存放文件的目录
            if (!Directory.Exists(TempPath)) Directory.CreateDirectory(TempPath);

            // 资源映射id
            Dictionary<string, ushort> assetIdDic = new();

            #region 生成资源描述信息

            {
                if (File.Exists(ResourcePath_Text)) File.Delete(ResourcePath_Text);
                if (File.Exists(ResourcePath_Binary)) File.Delete(ResourcePath_Binary);

                // 写入资源列表
                StringBuilder resourceSb = new();
                MemoryStream resourceMs = new();
                BinaryWriter resourceBw = new(resourceMs);

                if (assetDic.Count > ushort.MaxValue) {
                    EditorUtility.ClearProgressBar();
                    throw new Exception($"资源个数超出{ushort.MaxValue}");
                }

                resourceBw.Write((ushort)assetDic.Count);
                List<string> keys = new(assetDic.Keys);
                keys.Sort();
                for (ushort i = 0; i < keys.Count; i++) {
                    var assetUrl = keys[i];
                    assetIdDic.Add(assetUrl, i);
                    resourceSb.AppendLine($"{i}\t{assetUrl}");
                    resourceBw.Write(assetUrl);
                }

                resourceMs.Flush();
                var buffer = resourceMs.GetBuffer();
                resourceBw.Close();

                File.WriteAllText(ResourcePath_Text, resourceSb.ToString(), Encoding.UTF8);
                File.WriteAllBytes(ResourcePath_Binary, buffer);
            }

            #endregion

            EditorUtility.DisplayProgressBar($"{nameof(GenerateManifest)}", "生成打包信息", min + (max - min) * 0.3f);

            #region 生成bundle描述信息

            {
                if (File.Exists(BundlePath_Text)) File.Delete(BundlePath_Text);
                if (File.Exists(BundlePath_Binary)) File.Delete(BundlePath_Binary);

                StringBuilder bundleSb = new();
                MemoryStream bundleMs = new();
                BinaryWriter bundleBw = new(bundleMs);

                bundleBw.Write((ushort)bundleDic.Count);
                foreach (var kv in bundleDic) {
                    var bundleName = kv.Key;
                    var assets = kv.Value;

                    bundleSb.AppendLine(bundleName);
                    bundleBw.Write(bundleName);

                    bundleBw.Write((ushort)assets.Count);
                    for (var i = 0; i < assets.Count; i++) {
                        var assetUrl = assets[i];
                        var assetId = assetIdDic[assetUrl];
                        bundleSb.AppendLine($"\t{assetUrl}");
                        bundleBw.Write(assetId);
                    }
                }

                bundleMs.Flush();
                var buffer = bundleMs.GetBuffer();
                bundleBw.Close();
                File.WriteAllText(BundlePath_Text, bundleSb.ToString(), Encoding.UTF8);
                File.WriteAllBytes(BundlePath_Binary, buffer);
            }

            #endregion

            EditorUtility.DisplayProgressBar($"{nameof(GenerateManifest)}", "生成打包信息", min + (max - min) * 0.8f);

            #region 生成资源依赖描述信息

            {
                if (File.Exists(DependencyPath_Text)) File.Delete(DependencyPath_Text);
                if (File.Exists(DependencyPath_Binary)) File.Delete(DependencyPath_Binary);

                // 写入资源依赖信息
                StringBuilder dependencySb = new();
                MemoryStream dependencyMs = new();
                BinaryWriter dependencyBw = new(dependencyMs);

                // 用于保存资源依赖链
                List<List<ushort>> dependencyList = new();
                foreach (var (assetUrl, dependencyAssets) in dependencyDic) {
                    if (dependencyAssets.Count == 0) continue;

                    List<ushort> ids = new();
                    ids.Add(assetIdDic[assetUrl]);
                    var content = assetUrl;
                    foreach (var dependencyAssetUrl in dependencyAssets) {
                        content += $"\t{dependencyAssetUrl}";
                        ids.Add(assetIdDic[dependencyAssetUrl]);
                    }

                    dependencySb.AppendLine(content);

                    if (ids.Count > byte.MaxValue) {
                        EditorUtility.ClearProgressBar();
                        throw new Exception($"资源{assetUrl}的依赖超出了一个字节的上限:{byte.MaxValue}");
                    }

                    dependencyList.Add(ids);
                }

                // 写入依赖链个数
                dependencyBw.Write((ushort)dependencyList.Count);
                foreach (var ids in dependencyList) {
                    dependencyBw.Write((ushort)ids.Count);
                    foreach (var id in ids) dependencyBw.Write(id);
                }

                dependencyMs.Flush();
                var buffer = dependencyMs.GetBuffer();
                dependencyBw.Close();
                File.WriteAllText(DependencyPath_Text, dependencySb.ToString(), Encoding.UTF8);
                File.WriteAllBytes(DependencyPath_Binary, buffer);
            }

            #endregion

            AssetDatabase.Refresh();
            EditorUtility.DisplayProgressBar($"{nameof(GenerateManifest)}", "生成打包信息", max);
            EditorUtility.ClearProgressBar();
        }

        /// <summary>
        /// 打包AssetBundle
        /// </summary>
        /// <param name="bundleDic"></param>
        /// <returns></returns>
        public static AssetBundleManifest BuildBundle(Dictionary<string, List<string>> bundleDic) {
            float min = ms_BuildBundleProgress.x, max = ms_BuildBundleProgress.y;
            EditorUtility.DisplayProgressBar($"{nameof(BuildBundle)}", "打包AssetBundle", min);

            if (!Directory.Exists(buildPath)) Directory.CreateDirectory(buildPath);

            var manifest = BuildPipeline.BuildAssetBundles(buildPath, GetBuilds(bundleDic), BuildAssetBundleOptions, EditorUserBuildSettings.activeBuildTarget);

            EditorUtility.DisplayProgressBar($"{nameof(BuildBundle)}", "打包AssetBundle", max);

            return manifest;
        }

        /// <summary>
        /// 获取所有要打包的AssetBundleBuild
        /// </summary>
        /// <param name="bundleTable"></param>
        /// <returns></returns>
        private static AssetBundleBuild[] GetBuilds(Dictionary<string, List<string>> bundleTable) {
            var index = 0;
            var assetBundleBuilds = new AssetBundleBuild[bundleTable.Count];
            foreach (var pair in bundleTable)
                assetBundleBuilds[index++] = new AssetBundleBuild {
                    assetBundleName = pair.Key,
                    assetNames = pair.Value.ToArray()
                };
            return assetBundleBuilds;
        }

        /// <summary>
        /// 清空多余的AB包
        /// </summary>
        /// <param name="path"></param>
        /// <param name="bundleDic"></param>
        public static void ClearAssetBundle(string path, Dictionary<string, List<string>> bundleDic) {
            float min = ms_ClearBundleProgress.x, max = ms_ClearBundleProgress.y;
            EditorUtility.DisplayProgressBar($"{nameof(ClearAssetBundle)}", "清除多余的AssetBundle文件", min);

            var fileList = GetFiles(path, null, null);
            HashSet<string> fileSet = new(fileList);

            foreach (var bundle in bundleDic.Keys) {
                fileSet.Remove($"{path}{bundle}");
                fileSet.Remove($"{path}{bundle}{BUNDLE_MANIFEST_SUFFIX}");
            }

            fileSet.Remove($"{path}{PLATFORM}");
            fileSet.Remove($"{path}{PLATFORM}{BUNDLE_MANIFEST_SUFFIX}");

            Parallel.ForEach(fileSet, ParallelOptions, File.Delete);

            EditorUtility.DisplayProgressBar($"{nameof(ClearAssetBundle)}", "清除多余的AssetBundle文件", max);
        }

        private static void BuildManifest() {
            float min = ms_BuildManifestProgress.x, max = ms_BuildManifestProgress.y;
            EditorUtility.DisplayProgressBar($"{nameof(BuildManifest)}", "将Manifest打包成AssetBundle", min);

            if (!Directory.Exists(TempBuildPath)) Directory.CreateDirectory(TempBuildPath);

            var prefix = Application.dataPath.Replace("/Assets", "/").Replace('\\', '/');
            AssetBundleBuild manifest = new();
            manifest.assetBundleName = $"{MANIFEST}{BUNDLE_SUFFIX}";
            manifest.assetNames = new string[3] {
                ResourcePath_Binary.Replace(prefix, ""),
                BundlePath_Binary.Replace(prefix, ""),
                DependencyPath_Binary.Replace(prefix, "")
            };

            EditorUtility.DisplayProgressBar($"{nameof(BuildManifest)}", "将Manifest打包成AssetBundle", min + (max - min) * 0.5f);

            var assetBundleManifest = BuildPipeline.BuildAssetBundles(TempBuildPath, new AssetBundleBuild[] { manifest }, BuildAssetBundleOptions, EditorUserBuildSettings.activeBuildTarget);

            // 将文件copy到build目录
            if (assetBundleManifest) {
                var manifestFile = $"{TempBuildPath}/{MANIFEST}{BUNDLE_SUFFIX}";
                var target = $"{buildPath}/{MANIFEST}{BUNDLE_SUFFIX}";
                if (File.Exists(manifestFile)) File.Copy(manifestFile, target);
            }

            // 删除临时目录
            if (Directory.Exists(TempBuildPath)) Directory.Delete(TempBuildPath, true);

            EditorUtility.DisplayProgressBar($"{nameof(BuildManifest)}", "将Manifest打包成AssetBundle", max);
        }

        /// <summary>
        /// 获取指定路径的文件
        /// </summary>
        /// <param name="path"></param>
        /// <param name="prefix"></param>
        /// <param name="suffixes"></param>
        /// <returns></returns>
        public static List<string> GetFiles(string path, string prefix, params string[] suffixes) {
            var files = Directory.GetFiles(path, "*.*", SearchOption.AllDirectories);
            List<string> result = new(files.Length);

            for (var i = 0; i < files.Length; i++) {
                var file = files[i].Replace('\\', '/');
                if (prefix != null && !file.StartsWith(prefix, StringComparison.InvariantCulture)) continue;
                if (suffixes != null && suffixes.Length > 0) {
                    var exist = false;
                    foreach (var suffix in suffixes) {
                        if (!file.EndsWith(suffix, StringComparison.InvariantCulture)) continue;
                        exist = true;
                        break;
                    }

                    if (!exist) continue;
                }

                result.Add(file);
            }

            return result;
        }

        private static void Profile(Profiler profiler, Action action) {
            profiler.Start();
            try {
                action();
            }
            finally {
                profiler.Stop();
            }
        }

        private static T Profile<T>(Profiler profiler, Func<T> action) {
            profiler.Start();
            try {
                return action();
            }
            finally {
                profiler.Stop();
            }
        }

        private static void Build() {
            var completed = false;
            ms_BuildProfiler.Start();
            try {
                Profile(ms_SwitchPlatformProfiler, SwitchPlatform);
                buildSetting = Profile(ms_LoadBuildSettingProfiler, () => LoadSetting(BuildSettingPath));

                // 收集Bundle信息
                var bundleDic = Profile(ms_CollectProfiler, Collect);

                // 打包AssetBundle
                Profile(ms_BuildBundleProfiler, () => BuildBundle(bundleDic));

                // 清理多余文件
                Profile(ms_ClearBundleProfiler, () => ClearAssetBundle(buildPath, bundleDic));

                // 将描述文件打包
                Profile(ms_BuildManifestBundleProfiler, BuildManifest);
                completed = true;
            }
            finally {
                ms_BuildProfiler.Stop();
                EditorUtility.ClearProgressBar();
            }

            if (completed) Debug.Log($"打包完成{ms_BuildProfiler}");
        }

        #endregion
    }
}