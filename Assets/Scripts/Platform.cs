using UnityEngine;
public class Platform : LuaBehaviourAdapter
{
    public bool isdefult = true;
    public float moveSpeed;
    public float ToggleCD = 2;
    private void Awake() { BindLua("gameplay.Platform"); LuaCall("Awake"); }
    private void Start() => LuaCall("Start");
    private void OnEnable() => LuaCall("OnEnable");
    private void OnDisable() => LuaCall("OnDisable");
    private void Update() => LuaCall("Update");
    public void ActivateAsRuntimePlatform() => LuaCall("ActivateAsRuntimePlatform");
}
