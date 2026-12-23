public class UEQuickFreeLottery : UEQuickActionBase
{
	public UEQuickFreeLottery(UEQuickActionMan quickActionMan)
		: base(UEQuickActionMan.ActionType.FREE_LOTTERY, quickActionMan)
	{
	}

	public override void DoAction()
	{
		DlgLottery dlgLottery = UEGlobal.GetUIMan().OpenDialog<DlgLottery>();
		if (dlgLottery != null)
		{
			dlgLottery.ShowLotteryType(DlgLottery.SHOW_LOTTERY_TYPE.LUCK);
		}
	}

	public override bool CanShow()
	{
		if (UEDataUtil.GetSpecialIDConfig() != null && UEGlobal.GetHostPlayer() != null && UEGlobal.GetHostPlayer().Level < UEDataUtil.GetSpecialIDConfig().quick_action_lvl_free_lottery)
		{
			return false;
		}
		if (UEGlobal.GetLottery() != null)
		{
			return UEGlobal.GetLottery().CanFreeLottery();
		}
		return false;
	}
}
