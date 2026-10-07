using UnityEngine;
public class Wall : LuaBehaviourAdapter
{
    public bool isLeft;
    public float force = 10;
    private void Awake() { BindLua("gameplay.Wall"); LuaCall("Awake"); }
    private void Update() => LuaCall("Update");
}
