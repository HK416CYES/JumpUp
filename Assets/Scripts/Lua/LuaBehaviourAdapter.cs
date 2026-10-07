using System;
using System.Collections.Generic;
using UnityEngine;
using XLua;
using RuntimeDiagnosticsToolkit;

/// <summary>
/// Keeps a Unity component and its serialized fields stable while its game behaviour lives in Lua.
/// Derived adapters only forward Unity callbacks and public APIs; Lua owns gameplay state.
/// </summary>
internal interface ILuaReloadable
{
    string LuaModule { get; }
    object ExportLuaState();
    void RebindLua(object state);
}

public abstract class LuaBehaviourAdapter : MonoBehaviour, ILuaReloadable
{
    [SerializeField] private string luaModule;
    private LuaTable _luaInstance;

    public string LuaModule => luaModule;

    protected void BindLua(string module)
    {
        luaModule = module;
        _luaInstance = LuaManager.Instance.CreateBehaviour(module, this);
        LuaManager.Instance.RegisterAdapter(this);
    }

    protected void LuaCall(string method, params object[] args)
    {
        if (_luaInstance == null || !LuaManager.Instance.IsInitialized) return;
        var function = _luaInstance.Get<LuaFunction>(method);
        if (function == null) return;
        try { function.Call(PrependSelf(args)); }
        catch (Exception exception) {
            RuntimeDiagnostics.LogException("Lua/" + luaModule + "/" + method, exception);
            Debug.LogException(exception, this);
        }
        finally { function.Dispose(); }
    }

    protected object[] LuaCallWithResult(string method, params object[] args)
    {
        if (_luaInstance == null || !LuaManager.Instance.IsInitialized) return null;
        var function = _luaInstance.Get<LuaFunction>(method);
        if (function == null) return null;
        try { return function.Call(PrependSelf(args)); }
        catch (Exception exception) {
            RuntimeDiagnostics.LogException("Lua/" + luaModule + "/" + method, exception);
            Debug.LogException(exception, this);
            return null;
        }
        finally { function.Dispose(); }
    }

    private object[] PrependSelf(object[] args)
    {
        var all = new object[(args?.Length ?? 0) + 1];
        all[0] = _luaInstance;
        if (args != null) Array.Copy(args, 0, all, 1, args.Length);
        return all;
    }

    public object ExportLuaState()
    {
        LuaCall("BeforeReload");
        var result = LuaCallWithResult("ExportState");
        return result is { Length: > 0 } ? result[0] : null;
    }

    public void RebindLua(object state)
    {
        if (LuaManager.Instance.IsInitialized) _luaInstance?.Dispose();
        _luaInstance = LuaManager.Instance.CreateBehaviour(luaModule, this);
        if (state != null) LuaCall("AfterReload", state);
    }

    protected virtual void OnDestroy()
    {
        LuaCall("OnDestroy");
        LuaManager.Instance.UnregisterAdapter(this);
        if (LuaManager.Instance.IsInitialized) _luaInstance?.Dispose();
        _luaInstance = null;
    }
}
