using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using XLua;

/// <summary>
/// Explicit AOT/codegen contract for the Lua gameplay layer. Run XLua/Generate Code
/// after changing this list and commit the generated XLua/Gen files before a release build.
/// </summary>
public static class JumpUpXLuaConfig
{
    [LuaCallCSharp]
    public static IEnumerable<Type> LuaCallCSharp => new[] {
        typeof(LuaGameBridge), typeof(GameManager), typeof(PlayerController), typeof(PlatformCreateManager),
        typeof(Platform), typeof(Coin), typeof(DieTrigger), typeof(Wall), typeof(ShopButton), typeof(AudioManager),
        typeof(CaremaController), typeof(FogController), typeof(ScreenManager), typeof(AudioConfig),
        typeof(ShopPanel), typeof(PausePanel), typeof(NoticePanel), typeof(DeadPanel),
        typeof(GameResourceManager), typeof(GameUIService), typeof(GameHudPanel), typeof(ToastPanel),
        typeof(LuaWindowAdapter), typeof(LuaPanelControllerAdapter), typeof(ObjectPool.PoolManager),
        typeof(Transform), typeof(GameObject), typeof(Component), typeof(Rigidbody2D), typeof(CapsuleCollider2D),
        typeof(Collider2D), typeof(Collision2D), typeof(Animator), typeof(AudioSource), typeof(AudioClip),
        typeof(Vector2), typeof(Vector3), typeof(Quaternion), typeof(Mathf), typeof(Time), typeof(Input),
        typeof(KeyCode), typeof(UnityEngine.Random), typeof(Physics2D), typeof(LayerMask), typeof(PlayerPrefs),
        typeof(Screen), typeof(FullScreenMode), typeof(TMP_Dropdown), typeof(Button), typeof(Toggle),
        typeof(TMP_Text), typeof(TextMeshProUGUI), typeof(Image), typeof(Color), typeof(UIFramework.Core.ScreenState)
    };
    [CSharpCallLua] public static IEnumerable<Type> CSharpCallLua => new[] { typeof(UnityEngine.Events.UnityAction) };
    // These APIs are visible to reflection in the Editor, but not available to Windows Players.
    [BlackList] public static Func<System.Reflection.MemberInfo, bool> PlatformOnlyMembers => member =>
        (member.DeclaringType == typeof(Input) && member.Name == "IsJoystickPreconfigured") ||
        (member.DeclaringType == typeof(AudioSource) && new HashSet<string> {
            "PlayOnGamepad", "DisableGamepadOutput", "SetGamepadSpeakerMixLevel",
            "SetGamepadSpeakerMixLevelDefault", "SetGamepadSpeakerRestrictedAudio",
            "GamepadSpeakerSupportsOutputType", "gamepadSpeakerOutputType"
        }.Contains(member.Name));
}
