using UnityEngine;

/// <summary> 输入信息 </summary>
public class InputInfo {
    public enum E_KeyOrMouse {
        Key,
        Mouse
    }

    public enum E_InputType {
        /// <summary> 按下 </summary>
        Down,

        /// <summary> 抬起 </summary>
        Up,

        /// <summary> 长按 </summary>
        Always
    }

    public E_KeyOrMouse KeyOrMouse;
    public E_InputType InputType;
    public KeyCode Key;
    public int MouseID;

    /// <summary> 键盘输入构造 </summary>
    /// <param name="inputType">输入类型（按下、抬起、长按）</param>
    /// <param name="key">键盘键位</param>
    public InputInfo(E_InputType inputType, KeyCode key) {
        KeyOrMouse = E_KeyOrMouse.Key;
        InputType = inputType;
        Key = key;
    }

    /// <summary> 鼠标输入构造 </summary>
    /// <param name="inputType">输入类型（按下、抬起、长按）</param>
    /// <param name="mouseID">鼠标键位</param>
    public InputInfo(E_InputType inputType, int mouseID) {
        KeyOrMouse = E_KeyOrMouse.Mouse;
        InputType = inputType;
        MouseID = mouseID;
    }
}