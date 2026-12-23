public class DlgServantSummonCell : DlgServantCell
{
	protected override void CheckRedPoint()
	{
		if (Item != null && Item.IsSummoned() && base.ParentPanel is DlgServantEquip)
		{
			bool isShow = Item.CanShowEquipUpgradeRedPoint() || Item.CanShowEquipInlayRedPoint();
			ShowRedPoint(isShow);
		}
	}
}
