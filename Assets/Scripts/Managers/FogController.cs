using UnityEngine;
public class FogController : LuaBehaviourAdapter
{
    public GameObject Fog1, Fog2, Fog3;
    public bool isGoRight = true;
    public float MoveSpeed = 20;
    public bool isCrossed;
    private void Awake() { BindLua("gameplay.FogController"); LuaCall("Awake"); }
    private void Update() => LuaCall("Update");
}
