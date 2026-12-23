public class UERedPointHomeUpgrade : UERedPointBase
{
	public override bool CanShow()
	{
		UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
		UEHomeFunitureUpgradeMan homeFunitureUpgradeMan = UEGlobal.GetHomeFunitureUpgradeMan();
		if (homelandMan != null && homeFunitureUpgradeMan != null && homelandMan.IsInHomeInstance() && homeFunitureUpgradeMan.isAnyOneCanUpgrade())
		{
			return true;
		}
		return false;
	}

	protected override void SetRedPointBtns()
	{
		DlgHomeDecorationPush dialog = UEGlobal.GetUIMan().GetDialog<DlgHomeDecorationPush>();
		if (dialog != null)
		{
			AddBtn(dialog.decorationBtn);
		}
		DlgHomeDecoration dialog2 = UEGlobal.GetUIMan().GetDialog<DlgHomeDecoration>();
		if (dialog2 != null)
		{
			AddBtn(dialog2.shopBtn);
			AddBtn(dialog2.storeBtn);
		}
	}
}
