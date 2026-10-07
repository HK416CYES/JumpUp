using UnityEngine;
public class Coin : LuaBehaviourAdapter
{
    private void Awake() { BindLua("gameplay.Coin"); LuaCall("Awake"); }
    private void Update() => LuaCall("Update");
    private void OnTriggerEnter2D(Collider2D collision) => LuaCall("OnTriggerEnter2D", collision);
}
