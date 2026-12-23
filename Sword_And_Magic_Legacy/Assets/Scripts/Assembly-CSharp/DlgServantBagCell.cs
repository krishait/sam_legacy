public class DlgServantBagCell : DlgScrollCell
{
	public DlgInventoryItem InventoryItem;

	public UILabel FightPower;

	public DlgContainer SelectBg;

	private UEHostServant.ServantEquipSelectInfo mSelectInfo;

	public void SetItem(UEHostServant.ServantEquipSelectInfo selectInfo)
	{
		if (selectInfo == null)
		{
			if (InventoryItem != null)
			{
				InventoryItem.SetItem(null);
			}
			if (FightPower != null)
			{
				FightPower.text = string.Empty;
			}
			return;
		}
		mSelectInfo = selectInfo;
		if (InventoryItem != null)
		{
			InventoryItem.SetItem(mSelectInfo.ServantEquip);
		}
		if (FightPower != null)
		{
			FightPower.text = mSelectInfo.ServantEquip.GetPower().ToString();
		}
	}

	public void Refresh()
	{
		SetItem(mSelectInfo);
	}

	public void ShowSelectBg(bool isShow)
	{
		if (SelectBg != null)
		{
			SelectBg.Show(isShow);
		}
	}
}
