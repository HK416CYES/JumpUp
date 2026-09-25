using TMPro;

public class ShopPanel : BasePanel
{
    private TextMeshProUGUI _coinsText;

    protected override void Awake()
    {
        base.Awake();
        foreach (var text in GetComponentsInChildren<TextMeshProUGUI>(true))
        {
            if (text.name != "CoinsVaule_Text") continue;
            _coinsText = text;
            break;
        }
    }

    public override void ShowMe()
    {
        if (_coinsText != null && GameManager.Instance != null)
            _coinsText.text = GameManager.Instance.coins.ToString();
    }

    public override void HideMe() { }

    protected override void ClickBtn(string btnName)
    {
        if (btnName == "HideShop_Btn") MyFrameWork.UIManager.Instance.HideShop();
    }
}
