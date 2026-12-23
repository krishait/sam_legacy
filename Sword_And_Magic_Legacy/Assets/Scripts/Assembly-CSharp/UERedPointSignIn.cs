using System.Collections.Generic;

public class UERedPointSignIn : UERedPointBase
{
	public override bool CanShow()
	{
		List<UIDataRedPointLevel> lstRedPointLevel = UIDataUtil.GetLstRedPointLevel();
		if (lstRedPointLevel != null && lstRedPointLevel.Count > 0 && UEGlobal.GetHostPlayer() != null && UEGlobal.IsLimited(lstRedPointLevel[0].welfare_sign_in))
		{
			return false;
		}
		if (UEGlobal.GetWelfareMan() != null)
		{
			UEWelfareActivity accSignInActivity = UEGlobal.GetWelfareMan().GetAccSignInActivity();
			if (accSignInActivity != null)
			{
				return UEGlobal.GetWelfareMan().CanSignInToday() || accSignInActivity.HasUngetedAward();
			}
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
			AddBtn(dialog2._welfareButton);
		}
		DlgWelfare dialog3 = UEGlobal.GetUIMan().GetDialog<DlgWelfare>();
		if (dialog3 != null)
		{
			AddBtn(dialog3.GetSignInTab());
		}
	}

	public override DlgButton.RedPointType GetRedPointType()
	{
		return DlgButton.RedPointType.Yellow;
	}
}
