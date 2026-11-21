using TMPro;
using UnityEngine;
using UnityEngine.UI;
public sealed class ToastPanel : LuaPanelControllerAdapter {
    protected override string LuaPanelModule => "ui.panels.ToastPanel";
    public TMP_Text message;
    public Image infoIcon;
    public Image errorIcon;
    public Image timer;
    public void SetMessage(string text, string icon) {
        message.text = text;
        infoIcon.enabled = icon == "Info";
        errorIcon.enabled = icon == "Error";
    }
}
