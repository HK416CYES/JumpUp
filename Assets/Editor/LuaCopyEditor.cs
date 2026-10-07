using UnityEngine;
using UnityEditor;
using System.IO;
using System.Collections.Generic;

public class LuaCopyEditor : Editor {
    [MenuItem("Tools/XLua/Copy Lua To Txt")]
    public static void CopyLuaToTxt() {
        var path = Application.dataPath + "/Lua/";
        if (!Directory.Exists(path)) return;
        var strs = Directory.GetFiles(path, "*.lua");

        var newPath = Application.dataPath + "/LuaTxt/";
        if (!Directory.Exists(newPath)) {
            Directory.CreateDirectory(newPath);
        }
        else {
            var oldFileStrs = Directory.GetFiles(newPath, "*.txt");
            for (var i = 0; i < oldFileStrs.Length; i++) File.Delete(oldFileStrs[i]);
        }

        var newFileNames = new List<string>();
        string fileName;
        for (var i = 0; i < strs.Length; i++) {
            fileName = newPath + strs[i].Substring(strs[i].LastIndexOf('/') + 1) + ".txt";
            File.Copy(strs[i], fileName);
            newFileNames.Add(fileName);
        }

        AssetDatabase.Refresh();

        for (var i = 0; i < newFileNames.Count; i++) {
            var importer = AssetImporter.GetAtPath(newFileNames[i].Substring(newFileNames[i].IndexOf("Assets")));
            if (importer != null)
                importer.assetBundleName = "lua";
        }
    }
}