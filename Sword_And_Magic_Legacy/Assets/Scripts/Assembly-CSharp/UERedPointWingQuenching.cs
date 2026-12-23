public class UERedPointWingQuenching : UERedPointBase
{
	public override bool CanShow()
	{
		if (UEGlobal.IsLimited(73))
		{
			return false;
		}
		if (UEGlobal.GetHostPlayer() != null && UEGlobal.GetHostUser() != null)
		{
			UEHostWing hostWing = UEGlobal.GetHostUser().HostWing;
			if (hostWing != null && hostWing.GetCanQuenchingNum() > 0 && hostWing.isWingCanQuenching(5179))
			{
				return true;
			}
		}
		return false;
	}

	protected override void SetRedPointBtns()
	{
		DlgMinionMain dialog = UEGlobal.GetUIMan().GetDialog<DlgMinionMain>();
		if (dialog != null)
		{
			AddBtn(dialog._gridViewTab.GetCell(2));
		}
	}

	public override DlgButton.RedPointType GetRedPointType()
	{
		return DlgButton.RedPointType.Red;
	}
}
