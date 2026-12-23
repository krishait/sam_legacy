using UnityEngine;

public class DlgEquipWithSoulItem : DlgInventoryItem
{
	public GameObject SoulNode;

	public UISprite SoulIcon;

	public UISprite SoulFrame;

	public UILabel SoulReinforceLabel;

	protected override void SetItemContent()
	{
		base.SetItemContent();
		UEIvtrEquipSoul uEIvtrEquipSoul = null;
		UEIvtrEquip uEIvtrEquip = null;
		if (IvtrItem != null && IvtrItem.ClassID == IVTR_ITEMCLASS.ICID_EQUIP)
		{
			uEIvtrEquip = IvtrItem as UEIvtrEquip;
		}
		if (uEIvtrEquip == null || uEIvtrEquip.DBEssence == null || uEIvtrEquip.DBEssence.equipsoul_limit_star == 0)
		{
			if (SoulNode != null)
			{
				SoulNode.SetActive(false);
			}
			if (SoulReinforceLabel != null)
			{
				SoulReinforceLabel.text = string.Empty;
			}
			return;
		}
		if (SoulNode != null)
		{
			SoulNode.SetActive(true);
		}
		uEIvtrEquipSoul = uEIvtrEquip.GetInlayEquipSoul();
		if (uEIvtrEquipSoul == null)
		{
			if (SoulIcon != null)
			{
				SoulIcon.gameObject.SetActive(false);
			}
			if (SoulReinforceLabel != null)
			{
				SoulReinforceLabel.text = string.Empty;
			}
			if (SoulFrame != null)
			{
				SoulFrame.color = new Color32(128, 128, 128, byte.MaxValue);
			}
			return;
		}
		if (SoulIcon != null)
		{
			SoulIcon.gameObject.SetActive(true);
			UEUITools.SetSpriteName(SoulIcon, uEIvtrEquipSoul.GetIconName());
		}
		int reinforceLv = uEIvtrEquipSoul.GetReinforceLv();
		if (SoulReinforceLabel != null)
		{
			if (reinforceLv > 0)
			{
				SoulReinforceLabel.text = reinforceLv.ToString();
			}
			else
			{
				SoulReinforceLabel.text = string.Empty;
			}
		}
		if (SoulFrame != null)
		{
			SoulFrame.color = UEUtility.GetQualityColor32(uEIvtrEquipSoul.Quality);
		}
	}
}
