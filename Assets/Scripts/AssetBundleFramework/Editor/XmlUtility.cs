using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace AssetBundleFramework.Editor {
    public static class XmlUtility {
        public static T Read<T>(string fileName) where T : class {
            if (!File.Exists(fileName)) return null;
            FileStream fs = null;

            try {
                var serializer = new XmlSerializer(typeof(T));
                fs = File.OpenRead(fileName);
                var reader = XmlReader.Create(fs);
                var instance = serializer.Deserialize(reader) as T;
                fs.Close();
                return instance;
            }
            catch {
                fs?.Close();
                return null;
            }
        }
    }
}