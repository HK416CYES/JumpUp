using System;
using System.Linq;
using System.Threading.Tasks;
using UnityEditor;
using UnityEngine;
using UIFramework;

public static class UILruValidation {
    public static string Configure() {
        var setting = AssetDatabase.LoadAssetAtPath<UISetting>("Assets/ArtRes/ui/GameUISetting.asset");
        var data = new SerializedObject(setting);
        var list = data.FindProperty("lruScreens");
        var ids = new[] { GameUIService.Shop, GameUIService.Pause, GameUIService.Notice, GameUIService.Dead };
        list.arraySize = ids.Length;
        for (int i = 0; i < ids.Length; ++i) {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ArtRes/ui/" + ids[i] + ".prefab");
            if (!prefab) throw new Exception(ids[i]);
            list.GetArrayElementAtIndex(i).objectReferenceValue = prefab;
        }
        data.ApplyModifiedProperties();
        AssetDatabase.SaveAssetIfDirty(setting);
        return "Configured four LRU windows";
    }
    public static async Task<string> Run() {
        var f = GameUIService.Frame;
        Time.timeScale = 0;
        void Check(bool value, string label) { if (!value) throw new Exception(label); }
        async Task Cycle(string id) {
            f.OpenWindow(id);
            await Task.Delay(350);
            f.CloseWindow(id);
            await Task.Delay(250);
        }
        Check(f.GetScreen(GameUIService.Shop) == null && f.GetScreen(GameUIService.Pause) == null, "cold start eagerly loaded windows");
        f.CloseAllWindows(false);
        await Cycle(GameUIService.Shop);
        var shop = (ShopPanel)f.GetScreen(GameUIService.Shop);
        f.OpenWindow(GameUIService.Shop);
        await Task.Delay(350);
        Check(ReferenceEquals(f.GetScreen(GameUIService.Shop), shop), "cache miss");
        var game = GameManager.Instance;
        game.AddCoin(100);
        shop.skills.Single(s => s.transform.parent.name == "Skill_DoubleJump").Btn_Skill_DoubleJump();
        int balance = game.coins;
        Check(balance == 80, "purchase failed");
        f.CloseAllWindows(false);
        await Task.Delay(100);
        f.OpenWindow(GameUIService.Pause);
        await Task.Delay(350);
        var controls = ((PausePanel)f.GetScreen(GameUIService.Pause)).GetComponent<ScreenManager>();
        controls.screenModeDropdown.value = 2;
        f.CloseAllWindows(false);
        await Task.Delay(100);
        await Cycle(GameUIService.Notice);
        Check(ReferenceEquals(f.GetScreen(GameUIService.Shop), shop), "evicted during grace");
        await Task.Delay(5300);
        Check(f.GetScreen(GameUIService.Shop) == null, "oldest not evicted");
        Check(LuaManager.Instance.ReloadAll(out var message), message);
        f.OpenWindow(GameUIService.Shop);
        await Task.Delay(350);
        var skill = ((ShopPanel)f.GetScreen(GameUIService.Shop)).skills.Single(s => s.transform.parent.name == "Skill_DoubleJump");
        Check(skill.isSkillEnabled, "purchase mark lost");
        skill.Btn_Skill_DoubleJump();
        Check(game.coins == balance, "charged twice");
        f.CloseAllWindows(false);
        await Task.Delay(250);
        Check(f.GetScreen(GameUIService.Pause) == null, "pause not evicted");
        f.OpenWindow(GameUIService.Pause);
        await Task.Delay(350);
        controls = ((PausePanel)f.GetScreen(GameUIService.Pause)).GetComponent<ScreenManager>();
        Check(controls.screenModeDropdown.value == 2, "draft lost");
        return "PASS: lazy startup, reuse, paused grace, LRU, F6, purchase and display draft";
    }
    public static async Task<string> Scheduling() {
        Time.timeScale = 0;
        var f = GameUIService.Frame;
        f.CloseAllWindows(false);
        f.OpenWindow(GameUIService.Pause);
        await Task.Delay(350);
        int callbacks = 0;
        GameUIService.CloseWindow(GameUIService.Pause, () => {
            callbacks++;
            f.OpenWindow(GameUIService.Pause);
        });
        await Task.Delay(600);
        if (callbacks != 1 || f.CurrentWindowId != GameUIService.Pause || f.IsTransitioning)
            throw new Exception("Reopen from close callback failed");
        var queued = new UIFramework.Window.WindowProperties(UIFramework.Window.WindowPriority.Enqueue, suppressPrefabProperties: true);
        f.OpenWindow(GameUIService.Shop, queued);
        f.OpenWindow(GameUIService.Notice, queued);
        f.CloseWindow(GameUIService.Pause);
        await Task.Delay(700);
        if (f.CurrentWindowId != GameUIService.Shop) throw new Exception("Queued window lost");
        GameUIService.ShowDead();
        await Task.Delay(500);
        if (f.CurrentWindowId != GameUIService.Dead) throw new Exception("Death did not preempt");
        f.CloseAllWindows(false);
        await Task.Delay(150);
        if (f.CurrentWindowId != null || f.IsTransitioning || !f.MainCanvas.GetComponent<UnityEngine.UI.GraphicRaycaster>().enabled)
            throw new Exception("Queue or input lock survived death");
        return "PASS: callback reopen, FIFO scheduling, death priority and input unlock";
    }
}
