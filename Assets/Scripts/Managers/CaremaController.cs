using UnityEngine;
public class CaremaController : LuaBehaviourAdapter
{
    public Transform target;
    public Vector2 offset = Vector2.zero;
    [Range(0.01f, 1f)] public float smoothTime = .2f;
    public bool enableBoundaries;
    public float minXBoundary = -10, maxXBoundary = 10;
    private void Awake() { BindLua("gameplay.CaremaController"); LuaCall("Awake"); }
    private void LateUpdate() => LuaCall("LateUpdate");
    public void SetTarget(Transform newTarget) { target = newTarget; LuaCall("SetTarget", newTarget); }
}
