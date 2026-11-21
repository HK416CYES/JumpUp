using System;
using System.IO;
using UnityEditor;
using UnityEngine;
public static class UIBuild {
    public static string Bundles() {
        AssetBundleFramework.Editor.Builder.BuildWindows();
        var folder="Assets/StreamingAssets/AssetBundles/windows/";
        foreach(var name in new[]{"gameuiframe.prefab","gameuisetting.asset","gamehudpanel.prefab","toastpanel.prefab","shoppanel.prefab","pausepanel.prefab","noticepanel.prefab","deadpanel.prefab"}) {
            var path=folder+"assets/artres/ui/"+name+".ab";
            if(!File.Exists(path)) throw new Exception("Missing new UI bundle: "+path);
        }
        if(!File.Exists(folder+"manifest.ab")) throw new Exception("Bundle manifest not generated");
        return "PASS: Windows AssetBundles and new UI manifest exist";
    }
    public static string Generate() {
        CSObjectWrapEditor.Generator.GenAll();
        return "Generated project XLua bindings";
    }
}
