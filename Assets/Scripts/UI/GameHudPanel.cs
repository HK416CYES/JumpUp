using TMPro;
using UnityEngine.UI;
public sealed class GameHudPanel : LuaPanelControllerAdapter {
    protected override string LuaPanelModule => "ui.panels.GameHudPanel";
    public TMP_Text heightText;
    public TMP_Text historyText;
    public TMP_Text coinsText;
    public Image fog;
    public Button shopButton;
    protected override void AddListeners() => shopButton.onClick.AddListener(OpenShop);
    protected override void RemoveListeners() => shopButton.onClick.RemoveListener(OpenShop);
    private void OpenShop() => GameUIService.HandleHudAction("Shop");
}
