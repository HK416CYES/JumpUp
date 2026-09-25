public class ShopPanel : BasePanel
{
    public override void ShowMe() { }

    public override void HideMe() { }

    protected override void ClickBtn(string btnName)
    {
        if (btnName == "HideShop_Btn") global::UIManager.Instance.Btn_HideShop();
    }
}
