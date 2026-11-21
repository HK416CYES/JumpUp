using System;
using UnityEngine;
using XLua;

/// <summary>Shared Lua ownership; Unity event listeners always dispatch through this binding.</summary>
public sealed class LuaScreenBinding : IDisposable {
    private LuaTable instance;
    private readonly MonoBehaviour owner;
    private readonly string module;
    public LuaScreenBinding(MonoBehaviour owner, string module) {
        this.owner = owner; this.module = module;
        instance = LuaManager.Instance.CreateBehaviour(module, owner);
        if (instance == null) throw new InvalidOperationException("Cannot create UI Lua controller: " + module);
    }
    public object[] Call(string name, params object[] args) {
        if (!LuaManager.Instance.IsInitialized || instance == null) return null;
        using var function = instance.Get<LuaFunction>(name);
        if (function == null) return null;
        var values = new object[args.Length + 1]; values[0] = instance;
        Array.Copy(args, 0, values, 1, args.Length);
        return function.Call(values);
    }
    public object Export() {
        Call("BeforeReload");
        var result = Call("ExportState");
        return result != null && result.Length > 0 ? result[0] : null;
    }
    public void Rebind(object state) {
        var candidate = LuaManager.Instance.CreateBehaviour(module, owner);
        if (candidate == null) throw new InvalidOperationException("Cannot reload " + module);
        var previous = instance; instance = candidate;
        try { Call("AfterReload", state); previous?.Dispose(); }
        catch { instance = previous; candidate.Dispose(); throw; }
    }
    public void Dispose() {
        if (LuaManager.Instance.IsInitialized) {
            try { Call("OnDestroy"); }
            catch (Exception exception) { Debug.LogException(exception, owner); }
            finally { instance?.Dispose(); }
        }
        instance = null;
    }
}
