using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class DlgEquipSoulHoverMsg : DlgChild
{
	public DlgEquipSoulItem SoulItem;

	public UISprite LockIcon;

	public GameObject PartNode;

	public UISprite PartIcon;

	public UILabel ReinforceLv;

	public UILabel BasePropTitle;

	public UILabel BasePropLabel;

	public UILabel AddonPropLabel;

	public DlgGridView SuitInfoView;

	private int mSuiteSoulNum;

	private List<SuiteInfo> mSuiteLst;

	public void Init(UEIvtrEquipSoul soul)
	{
		if (SoulItem != null)
		{
			SoulItem.SetItem(soul);
		}
		if (soul.BaseAddonProp != null)
		{
			if (BasePropTitle != null)
			{
				BasePropTitle.text = UEGlobal.GetString("BASE_PROP");
			}
			if (BasePropLabel != null)
			{
				BasePropLabel.text = soul.BaseAddonProp.GetDesc();
			}
			if (ReinforceLv != null)
			{
				ReinforceLv.text = string.Format(UEGlobal.GetString("EQUIP_PROP_REINFORCE_LV"), soul.GetReinforceLv().ToString());
			}
			if (PartNode != null)
			{
				PartNode.SetActive(true);
				UEUITools.SetSpriteName(PartIcon, soul.GetPartIcon());
			}
		}
		else
		{
			List<UIDataIvtrItem> lstIvtrItem = UIDataUtil.GetLstIvtrItem();
			UIDataIvtrItem uIDataIvtrItem = null;
			for (int i = 0; i < lstIvtrItem.Count; i++)
			{
				if (lstIvtrItem[i].tid == soul.Tid)
				{
					uIDataIvtrItem = lstIvtrItem[i];
					break;
				}
			}
			if (uIDataIvtrItem != null && BasePropLabel != null)
			{
				BasePropLabel.text = UIUtility.ParseText(uIDataIvtrItem.desc);
			}
			if (BasePropTitle != null)
			{
				BasePropTitle.text = UEGlobal.GetString("ITEM_INTRODUCE");
			}
			if (ReinforceLv != null)
			{
				ReinforceLv.text = string.Empty;
			}
			if (PartNode != null)
			{
				PartNode.SetActive(false);
			}
		}
		if (soul.AddonPropLst != null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (soul.AddonPropLst.Count == 0)
			{
				for (int j = 0; j < 4; j++)
				{
					stringBuilder.Append(UEGlobal.GetString("EQUIP_SOUL_ADDON_EMPTY"));
					stringBuilder.AppendLine();
				}
			}
			else
			{
				for (int k = 0; k < soul.AddonPropLst.Count; k++)
				{
					stringBuilder.Append(soul.AddonPropLst[k].GetDesc());
					stringBuilder.AppendLine();
				}
			}
			if (AddonPropLabel != null)
			{
				AddonPropLabel.text = stringBuilder.ToString();
			}
		}
		mSuiteSoulNum = 0;
		if (soul.DBEssence != null)
		{
			uint id_suit = soul.DBEssence.id_suit;
			UEInventory hostPack = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_EQUIPMENT);
			if (hostPack != null)
			{
				for (int l = 0; l < hostPack.GetSize(); l++)
				{
					UEIvtrItem item = hostPack.GetItem(l);
					if (item == null || item.ClassID != IVTR_ITEMCLASS.ICID_EQUIP)
					{
						continue;
					}
					UEIvtrEquip uEIvtrEquip = item as UEIvtrEquip;
					if (uEIvtrEquip != null)
					{
						UEIvtrEquipSoul inlayEquipSoul = uEIvtrEquip.GetInlayEquipSoul();
						if (inlayEquipSoul != null && inlayEquipSoul.DBEssence != null && inlayEquipSoul.DBEssence.id_suit == id_suit)
						{
							mSuiteSoulNum++;
						}
					}
				}
			}
		}
		mSuiteLst = soul.GetSuitProp();
		int cellCount = 0;
		if (mSuiteLst != null)
		{
			cellCount = mSuiteLst.Count;
		}
		if (SuitInfoView != null)
		{
			SuitInfoView.Init(cellCount, SuiteCellCreate);
			SuitInfoView.UpdateView();
		}
	}

	private void SuiteCellCreate(DlgGridCell cell, int index)
	{
		SuiteInfo suiteInfo = mSuiteLst[index];
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < suiteInfo.addonLst.Count; i++)
		{
			stringBuilder.Append(suiteInfo.addonLst[i].GetDesc());
			if (i < suiteInfo.addonLst.Count - 1)
			{
				stringBuilder.AppendLine();
			}
		}
		string text = string.Format(UEGlobal.GetString("EQUIP_SOUL_SUITE_PROP"), suiteInfo.SoulNum, stringBuilder.ToString());
		UILabel cellComponent = cell.GetCellComponent<UILabel>(0);
		if (cellComponent != null)
		{
			cellComponent.text = text;
		}
		if (mSuiteSoulNum >= suiteInfo.SoulNum)
		{
			cell.SetGray(false);
		}
		else
		{
			cell.SetGray(true);
		}
	}
}
