using TMPro;
using UnityEngine;
public class ScreenManager : LuaBehaviourAdapter
{
    public TMP_Dropdown resolutionDropdown;
    public TMP_Dropdown screenModeDropdown;
    public GameObject BlackMask;
    private void Awake() { BindLua("ui.ScreenManager"); LuaCall("Awake"); }
    private void Start() => LuaCall("Start");
    private void OnDisable() => LuaCall("RememberDraft");
    public void Btn_Apply() => LuaCall("Btn_Apply");
    public void Btn_Reset() => LuaCall("Btn_Reset");
    public void DropDown_ScreenModeChange() => LuaCall("DropDown_ScreenModeChange");
}
