using UnityEngine;
public class DieTrigger : LuaBehaviourAdapter
{
    public static DieTrigger Instance { get; set; }
    private void Awake() { Instance = this; BindLua("gameplay.DieTrigger"); LuaCall("Awake"); }
    private void OnTriggerEnter2D(Collider2D collision) => LuaCall("OnTriggerEnter2D", collision);
    protected override void OnDestroy() { if (Instance == this) Instance = null; base.OnDestroy(); }
}
