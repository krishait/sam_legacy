public class UERedPointHomeCompose : UERedPointBase
{
	public override bool CanShow()
	{
		UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
		if (homelandMan != null && homelandMan.IsInHomeInstance() && homelandMan.isAnyOneCanCompose())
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
		}
	}
}
