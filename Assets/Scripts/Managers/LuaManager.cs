using System.IO;
using Base;
using UnityEngine;
using XLua;

public class LuaManager : SingletonBase<LuaManager> {
    private LuaManager() { }

    private LuaEnv luaEnv;

    public LuaTable Global => luaEnv.Global;

    public void Init() {
        if (luaEnv is not null) return;
        luaEnv = new LuaEnv();
        //luaEnv.AddLoader(MyCustomABLoader);
        luaEnv.AddLoader(MyCustomLoader);
    }

    /// <summary> 传入Lua文件名，执行Lua文件 </summary>
    public void DoLuaFile(string filePath) {
        var str = string.Format("require '{0}'", filePath);
        DoString(str);
    }

    public void DoString(string str) {
        if (luaEnv is null) {
            Debug.LogError("LuaEnv is null, please call Init() first.");
            return;
        }

        luaEnv.DoString(str);
    }

    public void Tick() {
        if (luaEnv is null) {
            Debug.LogError("LuaEnv is null, please call Init() first.");
            return;
        }

        luaEnv.Tick();
    }

    public void Dispose() {
        if (luaEnv is null) {
            Debug.LogError("LuaEnv is null, please call Init() first.");
            return;
        }

        luaEnv.Dispose();
        luaEnv = null;
    }

    private byte[] MyCustomLoader(ref string filePath) {
        var path = Application.dataPath + "/Lua/" + filePath + ".lua";

        if (!File.Exists(path)) {
            Debug.LogError("MyCustomLoader重定向失败！文件路径为：" + path);
            return null;
        }

        return File.ReadAllBytes(path);
    }

    /// <summary> 从AB包中加载lua脚本 </summary>
    /// <param name="filePath"></param>
    private byte[] MyCustomABLoader(ref string filePath) {
        // Debug.Log("进入ABLuaLoader");
        // string path = Application.streamingAssetsPath + "/lua";
        // AssetBundle ab = AssetBundle.LoadFromFile(path);
        // TextAsset textAsset = ab.LoadAsset<TextAsset>(filePath + ".lua");
        // return textAsset.bytes;

        TextAsset textAsset = GameResourceManager.Instance.Load<TextAsset>($"Assets/Lua/{filePath}.lua");
        if (textAsset is null) {
            Debug.LogError("MyCustomABLoader重定向失败！文件路径为：" + filePath);
            return null;
        }

        return textAsset.bytes;
    }
}
