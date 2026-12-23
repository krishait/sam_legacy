using System.Collections.Generic;

public class DlgServantEquipHoverMsg : DlgChild
{
	public DlgInventoryItem ServantEquipItem;

	public UISprite LockIcon;

	public UILabel ReinforceLv;

	public UILabel IntroduceTitle;

	public UILabel IntroduceLabel;

	public UILabel AddonPropLabel;

	public DlgGridView SuitInfoView;

	private int mSuiteNum;

	private List<UEIvtrServantEquip.SuitAddon> mSuiteLst;

	public void Init(UEIvtrServantEquip servantEquip, uint servantId = 0u)
	{
		if (ServantEquipItem != null)
		{
			ServantEquipItem.SetItem(servantEquip);
		}
		List<UIDataIvtrItem> lstIvtrItem = UIDataUtil.GetLstIvtrItem();
		UIDataIvtrItem uIDataIvtrItem = null;
		for (int i = 0; i < lstIvtrItem.Count; i++)
		{
			if (lstIvtrItem[i].tid == servantEquip.Tid)
			{
				uIDataIvtrItem = lstIvtrItem[i];
				break;
			}
		}
		if (uIDataIvtrItem != null && IntroduceLabel != null)
		{
			IntroduceLabel.text = UIUtility.ParseText(uIDataIvtrItem.desc);
		}
		if (IntroduceTitle != null)
		{
			IntroduceTitle.text = UEGlobal.GetString("ITEM_INTRODUCE");
		}
		if (servantEquip != null)
		{
			if (ReinforceLv != null)
			{
				ReinforceLv.text = string.Format(UEGlobal.GetString("EQUIP_PROP_REINFORCE_LV"), servantEquip.ReinforceLv);
			}
		}
		else if (ReinforceLv != null)
		{
			ReinforceLv.text = string.Empty;
		}
		if (servantEquip.ServantAddons != null)
		{
			string addonDesc = servantEquip.GetAddonDesc();
			if (AddonPropLabel != null)
			{
				AddonPropLabel.text = addonDesc;
			}
		}
		mSuiteNum = 0;
		if (servantEquip != null && servantId != 0)
		{
			uint suitId = servantEquip.SuitId;
			UEHostServant hostServant = UEGlobal.GetHostServant();
			if (hostServant != null)
			{
				UEHostServant.ServantItem servantItem = hostServant.GetServantItem(servantId);
				if (servantItem != null)
				{
					for (int j = 0; j < servantItem.Equips.Length; j++)
					{
						if (servantItem.Equips[j] != null && servantItem.Equips[j].SuitId == suitId)
						{
							mSuiteNum++;
						}
					}
				}
			}
		}
		mSuiteLst = servantEquip.SuitAddons;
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
		UEIvtrServantEquip.SuitAddon suitAddon = mSuiteLst[index];
		string desc = suitAddon.GetDesc();
		string text = string.Format(UEGlobal.GetString("SERVANT_EQUIP_SUITE_PROP"), suitAddon.ActiveNeedNum, desc);
		UILabel cellComponent = cell.GetCellComponent<UILabel>(0);
		if (cellComponent != null)
		{
			cellComponent.text = text;
		}
		if (mSuiteNum >= suitAddon.ActiveNeedNum)
		{
			cell.SetGray(false);
		}
		else
		{
			cell.SetGray(true);
		}
	}
}
