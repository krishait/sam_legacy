public class UERedPointHomeGift : UERedPointBase
{
	public override bool CanShow()
	{
		UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
		if (homelandMan != null && (!homelandMan.IsInHomeInstance() || homelandMan.CurrentHouseOwnerId == UEGlobal.GetHostPlayerID()))
		{
			return homelandMan.IsHostHaveGift();
		}
		return false;
	}

	protected override void SetRedPointBtns()
	{
		DlgHostPlayer dialog = UEGlobal.GetUIMan().GetDialog<DlgHostPlayer>();
		if (dialog != null)
		{
			AddBtn(dialog._prof);
		}
		DlgHostMain dialog2 = UEGlobal.GetUIMan().GetDialog<DlgHostMain>();
		if (dialog2 != null)
		{
			AddBtn(dialog2._tabView.GetCell(1));
		}
		DlgHomeInfo dialog3 = UEGlobal.GetUIMan().GetDialog<DlgHomeInfo>();
		if (dialog3 != null)
		{
			AddBtn(dialog3.msgBtn);
		}
	}
}
