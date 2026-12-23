using UnityEngine;

public class DlgHomeComposeCell : DlgGridCell
{
	public DlgInventoryItem item;

	public UISprite TweenIcon;

	public UILabel needNum;

	public void Init(FURNITURE_CONFIG mConfig, int index)
	{
		if (mConfig == null || mConfig.mixture == null || mConfig.mixture.Length <= index || mConfig.mixture[index] < 0 || mConfig.mixture_number == null || mConfig.mixture_number.Length <= index)
		{
			return;
		}
		uint num = 0u;
		int num2 = 0;
		UEHomeFunitureUpgradeMan homeFunitureUpgradeMan = UEGlobal.GetHomeFunitureUpgradeMan();
		if (homeFunitureUpgradeMan != null)
		{
			if (homeFunitureUpgradeMan.CanUpgradeBase(mConfig.id))
			{
				FURNITURE_UPGRADE_CONFIG.UpgradeConfig.FurnitureCost upgradeCost = homeFunitureUpgradeMan.GetUpgradeCost(mConfig.id);
				if (upgradeCost != null && index < upgradeCost.cost.Length)
				{
					num = upgradeCost.cost[index].tid;
					num2 = upgradeCost.cost[index].count;
				}
			}
			else
			{
				num = (uint)mConfig.mixture[index];
				num2 = mConfig.mixture_number[index];
			}
		}
		if (!(item != null))
		{
			return;
		}
		item.SetItem(num);
		if (item.IvtrItem != null)
		{
			if (TweenIcon != null)
			{
				UEUITools.SetSpriteName(TweenIcon, item.IvtrItem.GetIconName());
			}
			if (needNum != null && UEGlobal.GetHostPackSet() != null)
			{
				int itemNum = UEGlobal.GetHostPackSet().GetItemNum(item.IvtrItem.Tid);
				needNum.text = itemNum + "/" + num2;
				needNum.color = ((itemNum >= num2) ? Color.green : Color.red);
			}
		}
	}
}
