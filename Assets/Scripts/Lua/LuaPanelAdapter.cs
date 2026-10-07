using System;
using UnityEngine;
using XLua;
using RuntimeDiagnosticsToolkit;

/// <summary>BasePanel variant whose panel decisions are implemented by a Lua controller.</summary>
public abstract class LuaPanelAdapter : BasePanel, ILuaReloadable
{
    private LuaTable _instance;
    protected abstract string LuaPanelModule { get; }
    public string LuaModule => LuaPanelModule;

    protected override void Awake()
    {
        base.Awake();
        _instance = LuaManager.Instance.CreateBehaviour(LuaPanelModule, this);
        LuaManager.Instance.RegisterAdapter(this);
        Call("Awake");
    }

    protected void Call(string name, params object[] args)
    {
        if (_instance == null || !LuaManager.Instance.IsInitialized) return;
        var fn = _instance.Get<LuaFunction>(name);
        if (fn == null) return;
        try {
            var values = new object[(args?.Length ?? 0) + 1]; values[0] = _instance;
            if (args != null) Array.Copy(args, 0, values, 1, args.Length);
            fn.Call(values);
        } catch (Exception e) { RuntimeDiagnostics.LogException("LuaPanel/" + LuaPanelModule + "/" + name, e); Debug.LogException(e, this); }
        finally { fn.Dispose(); }
    }

    protected override void ClickBtn(string btnName) => Call("ClickBtn", btnName);
    public object ExportLuaState() {
        var fn = _instance?.Get<LuaFunction>("ExportState");
        if (fn == null) return null;
        try { var value = fn.Call(_instance); return value is { Length: > 0 } ? value[0] : null; }
        finally { fn.Dispose(); }
    }
    public void RebindLua(object state) {
        _instance?.Dispose(); _instance = LuaManager.Instance.CreateBehaviour(LuaPanelModule, this);
        if (state != null) Call("AfterReload", state);
    }
    protected void OnDestroy() {
        Call("OnDestroy");
        LuaManager.Instance.UnregisterAdapter(this);
        if (LuaManager.Instance.IsInitialized) _instance?.Dispose();
        _instance = null;
    }
}
