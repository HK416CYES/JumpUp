using UIFramework.Panel;
public abstract class LuaPanelControllerAdapter : PanelController, ILuaReloadable {
    private LuaScreenBinding binding;
    protected abstract string LuaPanelModule { get; }
    public string LuaModule => LuaPanelModule;
    public void InitializeLua() {
        if (binding != null) return;
        binding = new LuaScreenBinding(this, LuaModule);
        LuaManager.Instance.RegisterAdapter(this);
        Call("Awake");
    }
    public void Call(string method, params object[] args) => binding?.Call(method, args);
    protected override void Awake() { base.Awake(); InitializeLua(); }
    protected override void OnPropertiesSet() { InitializeLua(); Call("OnShow"); }
    protected override void OnShown() => Call("OnShown");
    protected override void WhileHiding() => Call("OnHide");
    protected override void OnHidden() => Call("OnHidden");
    protected virtual void Update() => Call("Update");
    public object ExportLuaState() => binding?.Export();
    public void RebindLua(object state) => binding?.Rebind(state);
    internal void ReleaseLua() {
        LuaManager.Instance.UnregisterAdapter(this);
        binding?.Dispose(); binding = null;
    }
    protected override void OnDestroy() {
        ReleaseLua();
        base.OnDestroy();
    }
}
