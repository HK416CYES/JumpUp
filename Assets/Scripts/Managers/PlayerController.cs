using UnityEngine;

/// <summary>Unity/Inspector adapter; PlayerController.lua owns movement and jump rules.</summary>
public class PlayerController : LuaBehaviourAdapter
{
    public static PlayerController Instance { get; set; }
    public float moveSpeed = 5;
    public float jumpForce = 13;
    public GameObject player;
    public Transform landCheckPos1;
    public Transform landCheckPos2;
    public bool isDoubleJumpEnabled;

    private void Awake() { Instance = this; BindLua("gameplay.PlayerController"); LuaCall("Awake"); }
    private void Start() => LuaCall("Start");
    private void Update() => LuaCall("Update");
    private void FixedUpdate() => LuaCall("FixedUpdate");
    private void OnCollisionEnter2D(Collision2D collision) => LuaCall("OnCollisionEnter2D", collision);
    public void EndAttack() => LuaCall("EndAttack");
    protected override void OnDestroy() { if (Instance == this) Instance = null; base.OnDestroy(); }
}
