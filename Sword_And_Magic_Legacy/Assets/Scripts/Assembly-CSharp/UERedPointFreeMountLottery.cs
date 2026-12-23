public class UERedPointFreeMountLottery : UERedPointBase
{
	public override bool CanShow()
	{
		SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
		if (specialIDConfig != null && specialIDConfig.mount_equip_unlock_level <= UEGlobal.GetHostPlayerLevel() && UEGlobal.GetMountSealMan() != null && UEGlobal.GetMountSealMan().GetFirstCanEquipMountId() >= 0 && UEGlobal.GetLottery() != null)
		{
			return UEGlobal.GetLottery().CanFreeLotteryMount();
		}
		return false;
	}

	protected override void SetRedPointBtns()
	{
		DlgMain dialog = UEGlobal.GetUIMan().GetDialog<DlgMain>();
		if (dialog != null)
		{
			AddBtn(dialog._openMainButtons);
		}
		DlgMainMenu dialog2 = UEGlobal.GetUIMan().GetDialog<DlgMainMenu>();
		if (dialog2 != null)
		{
			AddBtn(dialog2._minionButton);
		}
		DlgMinionMain dialog3 = UEGlobal.GetUIMan().GetDialog<DlgMinionMain>();
		if (dialog3 != null)
		{
			AddBtn(dialog3._gridViewTab.GetCell(1));
		}
	}

	public override DlgButton.RedPointType GetRedPointType()
	{
		return DlgButton.RedPointType.Yellow;
	}
}
