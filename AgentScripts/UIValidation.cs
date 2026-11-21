using System;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering.Universal;
using UIFramework;
using UIFramework.Core;
using UIFramework.ViewAnimation;
using UnityEditor;

public static class UIValidation {
    private static void Check(bool value, string message) { if (!value) throw new Exception(message); }
    public static string Assets() {
        var root=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ArtRes/ui/GameUIFrame.prefab");
        var frame=root.GetComponent<UIFrame>();
        Check(frame.MainCanvas.renderMode==RenderMode.ScreenSpaceCamera,"Wrong Canvas mode");
        Check(frame.UICamera!=null && frame.UICamera.enabled,"Missing enabled UI camera");
        Check(frame.UICamera.GetUniversalAdditionalCameraData().renderType==CameraRenderType.Overlay,"UI camera must be Overlay");
        Check(frame.MainCanvas.planeDistance==10,"Wrong canvas plane distance");
        Check(frame.UICamera.cullingMask==(1<<LayerMask.NameToLayer("UI")),"Wrong UI culling mask");
        foreach(var name in new[]{"GameHudPanel","ShopPanel","PausePanel","NoticePanel","DeadPanel","ToastPanel"}) {
            var screen=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ArtRes/ui/"+name+".prefab");
            Check(!screen.activeSelf,name+" prefab must be inactive");
            Check(screen.GetComponent<IScreenController>()!=null,name+" missing controller");
            Check(screen.GetComponents<GameScreenAnimation>().Length==2,name+" missing animations");
            foreach(var t in screen.GetComponentsInChildren<Transform>(true)) {
                Check(t.gameObject.layer==LayerMask.NameToLayer("UI"),name+" wrong child layer");
                Check(t.GetComponents<Component>().All(c=>c!=null),name+" Missing Script");
            }
        }
        return "PASS: authored camera, six screen prefabs, animations, layers and script references";
    }
    public static string Snapshot() {
        var frame=GameUIService.Frame;
        Check(frame!=null && GameUIService.Ready,"UI initialization not ready");
        Check(UnityEngine.Object.FindObjectsByType<Camera>(FindObjectsSortMode.None).Count(c=>c.name=="UICamera")==1,"Duplicate UI camera");
        Check(UnityEngine.Object.FindObjectsByType<UIFrame>(FindObjectsSortMode.None).Length==1,"Duplicate UIFrame");
        var stack=Camera.main.GetUniversalAdditionalCameraData().cameraStack;
        Check(stack.Count(c=>c==frame.UICamera)==1 && stack.Last()==frame.UICamera,"Camera stack invalid");
        Check(UnityEngine.Object.FindObjectsByType<EventSystem>(FindObjectsSortMode.None).Length==1,"Duplicate EventSystem");
        var hud=(GameHudPanel)frame.GetScreen(GameUIService.Hud);
        return "frame="+Time.frameCount+" camera="+frame.UICamera.name+" window="+frame.CurrentWindowId+
            " height="+hud.heightText.text+" history="+hud.historyText.text+" coins="+hud.coinsText.text;
    }
    public static async Task<string> Run() {
        Check(EditorApplication.isPlaying,"Enter Play Mode first");
        var frame=GameUIService.Frame;
        Check(GameUIService.Ready,"UI not initialized");
        var start=Time.frameCount;
        Time.timeScale=0;
        frame.CloseAllWindows(false);
        await Task.Delay(200);
        Check(Time.frameCount>start+1,"Editor is not advancing");
        foreach(var id in new[]{GameUIService.Pause,GameUIService.Shop,GameUIService.Notice,GameUIService.Dead}) {
            frame.OpenWindow(id); frame.OpenWindow(id);
            await Task.Delay(650);
            Check(frame.GetScreen(id).State==ScreenState.Visible,id+" entrance stalled while paused");
            frame.CloseWindow(id);
            await Task.Delay(500);
            Check(frame.GetScreen(id).State==ScreenState.Hidden,id+" exit stalled while paused");
            Check(!frame.IsTransitioning,"Transition lock leaked");
        }
        frame.OpenWindow(GameUIService.Shop);
        await Task.Delay(500);
        frame.OpenWindow(GameUIService.Pause);
        await Task.Delay(800);
        Check(frame.GetScreen(GameUIService.Shop).State==ScreenState.Hidden,"Shop remains open behind pause");
        Check(frame.CurrentWindowId==GameUIService.Pause,"Sequential replacement failed");
        frame.CloseAllWindows(false);
        GameUIService.ShowToast("暂停状态 Toast 测试",.25f,"Info");
        await Task.Delay(800);
        Check(frame.GetScreen(GameUIService.Toast).State==ScreenState.Hidden,"Toast timer stalled during pause");
        var hud=(GameHudPanel)frame.GetScreen(GameUIService.Hud);
        var baseline=hud.heightText.text;
        frame.OpenWindow(GameUIService.Pause); await Task.Delay(500);
        var setting=frame.GetScreen(GameUIService.Pause) as PausePanel;
        var dropdown=setting.GetComponent<ScreenManager>().screenModeDropdown;
        var value=dropdown.value;
        Check(LuaManager.Instance.ReloadAll(out var message),"F6 reload failed: "+message);
        await Task.Delay(250);
        Check(hud.heightText.text==baseline,"Reload reset height");
        Check(frame.CurrentWindowId==GameUIService.Pause && dropdown.value==value,"Reload lost window or dropdown");
        frame.CloseAllWindows(false);
        return "PASS: frames advancing, four paused transitions, idempotent opens, sequential replacement, Toast timer, F6 window/HUD/settings preservation. "+Snapshot();
    }
    public static async Task<string> Gameplay() {
        Check(EditorApplication.isPlaying,"Enter Play Mode first");
        var frame=GameUIService.Frame;
        frame.CloseAllWindows(false); Time.timeScale=0;
        var game=GameManager.Instance;
        var player=PlayerController.Instance;
        var original=player.transform.position;
        var hadHistory=PlayerPrefs.HasKey("MaxHistoryHeight");
        var history=PlayerPrefs.GetFloat("MaxHistoryHeight");
        var suppress=LuaGameBridge.GetNoticeNoAgain();
        try {
            game.AddCoin(100);
            await Task.Delay(100);
            var hud=(GameHudPanel)frame.GetScreen(GameUIService.Hud);
            Check(hud.coinsText.text=="100","HUD coins not refreshed");
            player.transform.position=original+Vector3.up*5;
            await Task.Delay(100);
            Check(hud.heightText.text=="5","Current run height not updated");
            GameUIService.HandleHudAction("Shop");
            await Task.Delay(500);
            var shop=(ShopPanel)frame.GetScreen(GameUIService.Shop);
            Check(shop.coinsText.text=="100","Shop wrong coin label");
            var skill=shop.skills.Single(s=>s.transform.parent.name=="Skill_DoubleJump");
            skill.GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
            await Task.Delay(100);
            Check(game.coins==80 && player.isDoubleJumpEnabled,"Skill callback lost");
            skill.GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
            Check(game.coins==80,"Duplicate purchase allowed");
            Check(shop.coinsText.text=="80" && hud.coinsText.text=="80","Purchase HUD not refreshed");
            frame.CloseAllWindows(false); Time.timeScale=0;
            frame.OpenWindow(GameUIService.Notice);
            await Task.Delay(500);
            var notice=(NoticePanel)frame.GetScreen(GameUIService.Notice);
            notice.noAgain.isOn=true;
            notice.buttons.Single(b=>b.action=="Btn_Confirm").button.onClick.Invoke();
            await Task.Delay(300);
            Check(LuaGameBridge.GetNoticeNoAgain(),"Notice setting not persisted");
            frame.OpenWindow(GameUIService.Notice);
            await Task.Delay(400);
            Check(notice.noAgain.isOn,"Notice toggle not restored");
            frame.CloseAllWindows(false);
            LuaGameBridge.SaveNoticeNoAgain(suppress);
            GameUIService.ShowDead(); await Task.Delay(500);
            game.Btn_RestartGame();
            await Task.Delay(1200);
            Check(GameUIService.Frame==frame,"Restart recreated UI root");
            Check(GameManager.Instance.coins==0,"Restart did not reset coins");
            hud=(GameHudPanel)frame.GetScreen(GameUIService.Hud);
            Check(hud.heightText.text=="0","Restart did not reset current run height");
            Check(!shop.skills.Any(s=>s.isSkillEnabled),"Restart did not reset shop purchase marks");
            Time.timeScale=0;
            Check(GameUIService.Ready,"Restart did not bind new scene camera");
            return "PASS: height/coins HUD, shop label, purchase callback/duplicate guard, Notice persistence, death restart, round reset, persistent root and scene camera rebind. "+Snapshot();
        } finally {
            LuaGameBridge.SaveNoticeNoAgain(suppress);
            if(hadHistory) PlayerPrefs.SetFloat("MaxHistoryHeight",history); else PlayerPrefs.DeleteKey("MaxHistoryHeight");
            PlayerPrefs.Save(); GameUIService.CallHud("BeginRound");
            if(player!=null) player.transform.position=original;
        }
    }
    public static async Task<string> EdgeCases() {
        Check(EditorApplication.isPlaying,"Enter Play Mode");
        var frame=GameUIService.Frame; Time.timeScale=0;
        frame.CloseAllWindows(false);
        for(int i=0;i<3;i++) {
            frame.OpenWindow(GameUIService.Shop);
            await Task.Delay(30);
            frame.CloseAllWindows(false);
            await Task.Delay(350);
            Check(frame.CurrentWindowId==null && !frame.IsTransitioning,"Cancelled transition leaked");
            Check(frame.MainCanvas.GetComponent<UnityEngine.UI.GraphicRaycaster>().enabled,"Cancelled transition locked input");
        }
        var hud=frame.GetScreen(GameUIService.Hud);
        hud.Hide(); await Task.Delay(30); hud.Show();
        await Task.Delay(400);
        Check(hud.State==ScreenState.Visible,"Old hide callback hid reopened HUD");
        frame.OpenWindow(GameUIService.Pause);
        await Task.Delay(450);
        var dropdown=((PausePanel)frame.GetScreen(GameUIService.Pause)).GetComponent<ScreenManager>().screenModeDropdown;
        dropdown.Show(); await Task.Delay(300);
        var list=dropdown.transform.Find("Dropdown List");
        Check(list!=null,"Dropdown did not open");
        foreach(var t in list.GetComponentsInChildren<Transform>(true))
            Check(t.gameObject.layer==LayerMask.NameToLayer("UI"),"Dynamic dropdown wrong layer");
        dropdown.Hide(); await Task.Delay(300);
        frame.CloseAllWindows(false);
        var frameId=frame.GetInstanceID();
        GameUIService.EnsureInitialized(); GameUIService.EnsureInitialized();
        Check(GameUIService.Frame.GetInstanceID()==frameId,"Repeated initialization duplicated root");
        return "PASS: rapid cancellation, hide/show reversal, raycaster unlock, dynamic dropdown layers, repeated initialization. "+Snapshot();
    }
    public static string InvalidConfiguration() {
        var setting=ScriptableObject.CreateInstance<UISetting>();
        try {
            bool rejected=false;
            try { setting.CreateUIInstance(); } catch(InvalidOperationException) { rejected=true; }
            Check(rejected,"Missing UI template accepted");
            var so=new SerializedObject(setting);
            so.FindProperty("templateUIPrefab").objectReferenceValue=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ArtRes/ui/GameUIFrame.prefab").GetComponent<UIFrame>();
            var screens=so.FindProperty("screensToRegister"); screens.arraySize=2;
            var hud=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ArtRes/ui/GameHudPanel.prefab");
            screens.GetArrayElementAtIndex(0).objectReferenceValue=hud;
            screens.GetArrayElementAtIndex(1).objectReferenceValue=hud;
            so.ApplyModifiedPropertiesWithoutUndo();
            rejected=false;
            try { setting.CreateUIInstance(); } catch(InvalidOperationException) { rejected=true; }
            Check(rejected,"Duplicate screen configuration accepted");
            return "PASS: missing template and duplicate ID rejected before root creation";
        } finally { UnityEngine.Object.DestroyImmediate(setting); }
    }
    public static async Task<string> DestroyDuringTransition() {
        var frame=GameUIService.Frame; Time.timeScale=0; frame.CloseAllWindows(false);
        frame.OpenWindow(GameUIService.Shop); await Task.Delay(30);
        UnityEngine.Object.Destroy(((ShopPanel)frame.GetScreen(GameUIService.Shop)).gameObject);
        await Task.Delay(500);
        Check(frame.GetScreen(GameUIService.Shop)==null && frame.CurrentWindowId==null,"Destroyed window remains registered");
        Check(!frame.IsTransitioning && frame.MainCanvas.GetComponent<UnityEngine.UI.GraphicRaycaster>().enabled,"Destroy leaked input lock");
        var prefab=GameResourceManager.Instance.Load<GameObject>("Assets/ArtRes/ui/ShopPanel.prefab");
        var restored=UnityEngine.Object.Instantiate(prefab,frame.transform).GetComponent<ShopPanel>();
        frame.RegisterScreen(GameUIService.Shop,restored,restored.transform); restored.InitializeLua();
        return "PASS: destroying an entering window unregisters it, cancels its tween, clears the modal and unlocks input; runtime test view restored";
    }
}
