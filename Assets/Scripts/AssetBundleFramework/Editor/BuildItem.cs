using System.Collections.Generic;
using System.ComponentModel;
using System.Xml.Serialization;

namespace AssetBundleFramework.Editor {
    public class BuildItem {
        [DisplayName("AB粒度类型")]
        [XmlAttribute("BundleType")]
        public EBundleType bundleType { get; set; } = EBundleType.File;

        [DisplayName("资源路径")]
        [XmlAttribute("AssetPath")]
        public string assetPath { get; set; }

        [DisplayName("资源类型")]
        [XmlAttribute("ResourceType")]
        public EResourceType ResourceType { get; set; } = EResourceType.Direct;

        [DisplayName("资源后缀")]
        [XmlAttribute("Suffix")]
        public string suffix { get; set; } = ".prefab";

        [XmlIgnore] public List<string> ignorePaths { get; set; } = new();
        [XmlIgnore] public List<string> suffixes { get; set; } = new();
        [XmlIgnore] public int Count { get; set; }
    }
}