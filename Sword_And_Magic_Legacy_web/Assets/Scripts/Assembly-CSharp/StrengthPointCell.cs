using UnityEngine;

public class StrengthPointCell : DlgGridCell
{
	public UILabel ConsumeLabel;

	public UILabel GetNumLabel;

	public UISprite Sprite;

	public GameObject NotFreeObj;

	public GameObject FreeObj;

	private const string BindDiamond = "common_ico_diamond_blue";

	private const string Diamond = "common_ico_diamond_gold";

	private const string Item = "common_ico_diamond_gold";

	public void Init(int index, DlgStrengthPoint.StrengthData data)
	{
		base.Index = index;
		if (data.type == 0)
		{
			if (FreeObj != null)
			{
				FreeObj.SetActive(true);
			}
			if (NotFreeObj != null)
			{
				NotFreeObj.SetActive(false);
			}
			return;
		}
		if (FreeObj != null)
		{
			FreeObj.SetActive(false);
		}
		if (NotFreeObj != null)
		{
			NotFreeObj.SetActive(true);
		}
		if (ConsumeLabel != null)
		{
			ConsumeLabel.text = data.Num.ToString();
		}
		if (GetNumLabel != null)
		{
			GetNumLabel.text = data.NumGet.ToString();
		}
		if (data.type == 1 && Sprite != null)
		{
			UEUITools.SetSpriteName(Sprite, "common_ico_diamond_gold");
		}
		else if (data.type == 2 && Sprite != null)
		{
			UEUITools.SetSpriteName(Sprite, "common_ico_diamond_blue");
		}
		else if (data.type == 3 && Sprite != null)
		{
			UEUITools.SetSpriteName(Sprite, "common_ico_diamond_gold");
		}
	}
}
