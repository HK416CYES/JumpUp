using System;
using UnityEditor;
using UnityEngine;

public static class UIJumpInputFix {
    public static string Apply() {
        if (EditorApplication.isPlaying)
            throw new InvalidOperationException("Stop Play Mode before changing input settings.");
        var assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/InputManager.asset");
        if (assets.Length == 0) throw new InvalidOperationException("InputManager settings not found.");
        var settings = new SerializedObject(assets[0]);
        var axes = settings.FindProperty("m_Axes");
        Undo.RecordObject(assets[0], "Reserve Space for gameplay jump");
        var changed = 0;
        for (var i = 0; i < axes.arraySize; i++) {
            var axis = axes.GetArrayElementAtIndex(i);
            if (axis.FindPropertyRelative("m_Name").stringValue != "Submit") continue;
            foreach (var key in new[] { "positiveButton", "altPositiveButton", "negativeButton", "altNegativeButton" }) {
                var binding = axis.FindPropertyRelative(key);
                if (binding.stringValue != "space") continue;
                binding.stringValue = "";
                changed++;
            }
        }
        settings.ApplyModifiedProperties();
        AssetDatabase.SaveAssets();
        settings.Update();
        for (var i = 0; i < axes.arraySize; i++) {
            var axis = axes.GetArrayElementAtIndex(i);
            if (axis.FindPropertyRelative("m_Name").stringValue != "Submit") continue;
            foreach (var key in new[] { "positiveButton", "altPositiveButton", "negativeButton", "altNegativeButton" })
                if (axis.FindPropertyRelative(key).stringValue == "space")
                    throw new InvalidOperationException("Space still bound to UI Submit.");
        }
        return "PASS: removed " + changed + " Space binding(s) from UI Submit; other UI inputs unchanged.";
    }
}
