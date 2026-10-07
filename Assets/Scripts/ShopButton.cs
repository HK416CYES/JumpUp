using TMPro;
using UnityEngine;
public class ShopButton : LuaBehaviourAdapter
{
    public int costValue;
    public GameObject btnMask;
    public GameObject btnIsBuied;
    public TextMeshProUGUI cost;
    public bool isSkillEnabled;
    private void Awake() { BindLua("ui.ShopButton"); LuaCall("Awake"); }
    private void Start() => LuaCall("Start");
    private void Update() => LuaCall("Update");
    public void Btn_Skill_DoubleJump() => LuaCall("Btn_Skill_DoubleJump");
    public void Btn_Skill_SuperJump(float vaule) => LuaCall("Btn_Skill_SuperJump", vaule);
    public void Btn_Skill_DoubleCoin() => LuaCall("Btn_Skill_DoubleCoin");
}
