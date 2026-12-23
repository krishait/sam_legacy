public class DlgExchangeGridCell : DlgGridCell
{
	public UILabel NameLabel;

	public UISprite ItemSprite;

	public void Init(int index, UIDataExchange data)
	{
		if (NameLabel != null)
		{
			NameLabel.text = data.name;
		}
		if (ItemSprite != null)
		{
			UEUITools.SetSpriteName(ItemSprite, data.icon);
		}
	}
}
