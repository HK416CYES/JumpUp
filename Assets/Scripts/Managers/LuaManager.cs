using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Base;
using UnityEngine;
using XLua;

public class LuaManager : SingletonBase<LuaManager> {
    private LuaManager() { }

    private LuaEnv luaEnv;
    private readonly List<ILuaReloadable> _adapters = new();
    private readonly List<string> _modules = new();

    public LuaTable Global => luaEnv.Global;
    public bool IsInitialized => luaEnv != null;

    public void Init() {
        if (luaEnv is not null) return;
        luaEnv = new LuaEnv();
        CopyBundledScriptsToWritableDirectory();
        luaEnv.AddLoader(MyCustomLoader);
        LoadModule("Object");
        LoadModule("bootstrap.Namespaces");
        LoadModule("bootstrap.Bootstrap");
    }

    /// <summary> 传入Lua文件名，执行Lua文件 </summary>
    public void DoLuaFile(string filePath) => LoadModule(filePath);

    public LuaTable LoadModule(string module) {
        Init();
        var result = luaEnv.DoString($"return require '{module}'", module);
        if (!_modules.Contains(module)) _modules.Add(module);
        return result is { Length: > 0 } ? result[0] as LuaTable : null;
    }

    public LuaTable GetModule(string module) {
        if (luaEnv == null) return null;
        var package = luaEnv.Global.Get<LuaTable>("package");
        var loaded = package?.Get<LuaTable>("loaded");
        var value = loaded?.Get<LuaTable>(module);
        loaded?.Dispose();
        package?.Dispose();
        return value;
    }

    public LuaTable CreateBehaviour(string module, MonoBehaviour adapter) {
        var controller = LoadModule(module);
        if (controller == null) {
            Debug.LogError($"Lua 控制器未返回 table：{module}", adapter);
            return null;
        }
        var factory = controller.Get<LuaFunction>("new");
        if (factory == null) {
            Debug.LogError($"Lua 控制器缺少 new(cs)：{module}", adapter);
            return null;
        }
        try {
            var result = factory.Call(adapter);
            return result is { Length: > 0 } ? result[0] as LuaTable : null;
        } finally { factory.Dispose(); controller.Dispose(); }
    }

    internal void RegisterAdapter(ILuaReloadable adapter) {
        if (adapter != null && !_adapters.Contains(adapter)) _adapters.Add(adapter);
    }

    internal void UnregisterAdapter(ILuaReloadable adapter) => _adapters.Remove(adapter);

    public bool ReloadAll(out string message) {
        if (luaEnv == null) { message = "Lua 尚未初始化"; return false; }
        var targets = new List<string>(_modules);
        foreach (var adapter in _adapters)
            if (adapter != null && !string.IsNullOrEmpty(adapter.LuaModule) && !targets.Contains(adapter.LuaModule))
                targets.Add(adapter.LuaModule);

        try {
            // Compile every target first. A syntax error must never disturb the live module cache.
            foreach (var module in targets) {
                var bytes = ReadModule(module);
                if (bytes == null) throw new FileNotFoundException("找不到 Lua 模块", module);
                var text = Encoding.UTF8.GetString(bytes);
                luaEnv.DoString($"assert(load([==[{text}]==], '{module}'))", $"validate:{module}");
            }

            var states = new Dictionary<ILuaReloadable, object>();
            foreach (var adapter in _adapters.ToArray()) if (adapter != null) states[adapter] = adapter.ExportLuaState();

            var package = luaEnv.Global.Get<LuaTable>("package");
            var loaded = package.Get<LuaTable>("loaded");
            var backup = new Dictionary<string, object>();
            try {
                foreach (var module in targets) backup[module] = loaded.Get<object>(module);
                foreach (var module in targets) { loaded.Set<string, object>(module, null); LoadModule(module); }
                foreach (var state in states) if (state.Key != null) state.Key.RebindLua(state.Value);
            } catch {
                foreach (var entry in backup) loaded.Set<string, object>(entry.Key, entry.Value);
                // Recreate already-rebound controllers from the restored modules and exported state.
                foreach (var state in states) {
                    try { state.Key.RebindLua(state.Value); }
                    catch (Exception rollbackException) { Debug.LogException(rollbackException); }
                }
                throw;
            } finally {
                foreach (var value in backup.Values) (value as IDisposable)?.Dispose();
                foreach (var value in states.Values) (value as IDisposable)?.Dispose();
                loaded.Dispose(); package.Dispose();
            }
            message = $"Lua 热更新成功（{targets.Count} 个模块）";
            return true;
        } catch (Exception exception) {
            Debug.LogException(exception);
            message = "Lua 热更新失败，已保留旧逻辑：" + exception.Message;
            return false;
        }
    }

    public void DoString(string str) {
        if (luaEnv is null) Init();

        luaEnv.DoString(str);
    }

    public void Tick() {
        if (luaEnv is null) return;

        luaEnv.Tick();
    }

    public void Dispose() {
        if (luaEnv is null) return;

        luaEnv.Dispose();
        luaEnv = null;
    }

    private byte[] MyCustomLoader(ref string filePath) => ReadModule(filePath);

    private byte[] ReadModule(string module) {
        var relative = module.Replace('.', Path.DirectorySeparatorChar) + ".lua";
#if UNITY_EDITOR
        var editorPath = Path.Combine(Application.dataPath, "Lua", relative);
        if (File.Exists(editorPath)) return File.ReadAllBytes(editorPath);
#else
        var writablePath = Path.Combine(Application.persistentDataPath, "Lua", relative);
        if (File.Exists(writablePath)) return File.ReadAllBytes(writablePath);
#endif
        var streamingPath = Path.Combine(Application.streamingAssetsPath, "Lua", relative);
        if (File.Exists(streamingPath)) return File.ReadAllBytes(streamingPath);
        Debug.LogError("Lua loader 找不到模块：" + module);
        return null;
    }

    private static void CopyBundledScriptsToWritableDirectory() {
#if !UNITY_EDITOR
        var source = Path.Combine(Application.streamingAssetsPath, "Lua");
        var target = Path.Combine(Application.persistentDataPath, "Lua");
        if (!Directory.Exists(source)) return;
        foreach (var sourceFile in Directory.GetFiles(source, "*.lua", SearchOption.AllDirectories)) {
            var relative = sourceFile.Substring(source.Length).TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            var targetFile = Path.Combine(target, relative);
            if (File.Exists(targetFile)) continue; // A local hot-update must never be overwritten.
            Directory.CreateDirectory(Path.GetDirectoryName(targetFile));
            File.Copy(sourceFile, targetFile);
        }
#endif
    }

}
