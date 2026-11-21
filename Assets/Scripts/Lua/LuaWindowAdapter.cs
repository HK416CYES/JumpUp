using System;
using UIFramework.Window;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

[Serializable]
public sealed class LuaUIButtonBinding {
    public Button button;
    public string action;
    [NonSerialized] public UnityAction listener;
}

public abstract class LuaWindowAdapter : WindowController, ILuaReloadable {
    public LuaUIButtonBinding[] buttons = Array.Empty<LuaUIButtonBinding>();
    private LuaScreenBinding binding;
    protected abstract string LuaPanelModule { get; }
    public string LuaModule => LuaPanelModule;
    public void InitializeLua() {
        if (binding != null) return;
        binding = new LuaScreenBinding(this, LuaModule);
        LuaManager.Instance.RegisterAdapter(this);
        foreach (var item in buttons) {
            if (item.button == null || string.IsNullOrEmpty(item.action)) throw new InvalidOperationException("Missing UI button binding: " + name);
            item.listener = () => Call("ClickBtn", item.action);
            item.button.onClick.AddListener(item.listener);
        }
        Call("Awake");
    }
    protected override void Awake() { base.Awake(); InitializeLua(); }
    public void Call(string method, params object[] args) => binding?.Call(method, args);
    protected override void OnPropertiesSet() { InitializeLua(); Call("OnShow"); }
    protected override void OnShown() => Call("OnShown");
    protected override void WhileHiding() => Call("OnHide");
    protected override void OnHidden() => Call("OnHidden");
    public object ExportLuaState() => binding?.Export();
    public void RebindLua(object state) => binding?.Rebind(state);
    internal void ReleaseLua() {
        LuaManager.Instance.UnregisterAdapter(this);
        binding?.Dispose(); binding = null;
    }
    protected override void OnDestroy() {
        foreach (var item in buttons) if (item.button != null && item.listener != null) item.button.onClick.RemoveListener(item.listener);
        ReleaseLua();
        base.OnDestroy();
    }
}
