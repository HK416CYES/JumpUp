using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public abstract class BasePanel : MonoBehaviour {
    protected static readonly HashSet<string> DefaultNames = new() {
        "Image",
        "Text (TMP)",
        "RawImage",
        "Background",
        "Checkmark",
        "Label",
        "Text (Legacy)",
        "Arrow",
        "Placeholder",
        "Fill",
        "Handle",
        "Viewport",
        "Scrollbar Horizontal",
        "Scrollbar Vertical"
    };

    public Dictionary<string, UIBehaviour> ControlDic = new();

    protected virtual void Awake() {
        FindChildrenControl<Button>();
        FindChildrenControl<Toggle>();
        FindChildrenControl<Slider>();
        FindChildrenControl<InputField>();
        FindChildrenControl<ScrollRect>();
        FindChildrenControl<Dropdown>();

        FindChildrenControl<Text>();
        FindChildrenControl<TextMeshPro>();
        FindChildrenControl<Image>();
    }

    private void FindChildrenControl<T>() where T : UIBehaviour {
        var controls = GetComponentsInChildren<T>(true);
        foreach (var control in controls)
            if (!ControlDic.ContainsKey(control.gameObject.name) && !DefaultNames.Contains(control.gameObject.name)) {
                ControlDic.Add(control.gameObject.name, control);
                switch (control) {
                    case Button button:
                        button.onClick.AddListener(() => ClickBtn(control.gameObject.name));
                        break;
                    case Slider slider:
                        slider.onValueChanged.AddListener((value) => SliderValueChange(control.gameObject.name, value));
                        break;
                    case Toggle toggle:
                        //toggle.onValueChanged.AddListener(());
                        break;
                }
            }
    }

    public T GetControl<T>(string name) where T : UIBehaviour {
        if (ControlDic.TryGetValue(name, out var value)) return value as T;
        Debug.LogError("不存在组件：" + name);
        return null;
    }

    /// <summary> 面板显示 </summary>
    public abstract void ShowMe();

    /// <summary> 面板隐藏 </summary>
    public abstract void HideMe();

    protected virtual void ClickBtn(string btnName) { }
    protected virtual void SliderValueChange(string btnName, float value) { }
}