using UnityEngine;

public class DlgStrengthPointCell : DlgGridCell
{
	public UILabel ConsumeLabel;

	public UILabel GetNumLabel;

	public UISprite Sprite;

	public GameObject NotFreeObj;

	public GameObject FreeObj;

	private const string BindDiamond = "Item_Diamond_Blue";

	private const string Diamond = "Item_Diamond_Gold";

	private const string Item = "Item_EnergyPotion";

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
			Sprite.spriteName = "Item_EnergyPotion";
		}
		else if (data.type == 2 && Sprite != null)
		{
			Sprite.spriteName = "Item_Diamond_Blue";
		}
		else if (data.type == 3 && Sprite != null)
		{
			Sprite.spriteName = "Item_Diamond_Gold";
		}
	}
}
