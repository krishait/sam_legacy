public class DlgMidasCell : DlgGridCell
{
	public UILabel DiamondConsumeLabel;

	public UILabel GetGoldLabel;

	public UISprite DiamondSprite;

	private const string BindDiamond = "common_ico_diamond_blue";

	private const string Diamond = "common_ico_diamond_gold";

	public void Init(int index, DlgMidas.MidasData data)
	{
		base.Index = index;
		if (DiamondConsumeLabel != null)
		{
			DiamondConsumeLabel.text = data.diamondNum.ToString();
		}
		if (GetGoldLabel != null)
		{
			if (data.critNum > 1)
			{
				GetGoldLabel.text = string.Format("{0} X {1}", data.goldNum + data.critFactor, data.critNum);
			}
			else
			{
				GetGoldLabel.text = data.getMoney.ToString();
			}
		}
		if (data.bind && DiamondSprite != null)
		{
			DiamondSprite.spriteName = "common_ico_diamond_blue";
		}
		else
		{
			DiamondSprite.spriteName = "common_ico_diamond_gold";
		}
	}
}
