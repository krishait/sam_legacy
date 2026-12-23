using System.Collections.Generic;
using UEWelfare;

public class UERedPointWelfareRecharge : UERedPointBase
{
	public override bool CanShow()
	{
		List<UIDataRedPointLevel> lstRedPointLevel = UIDataUtil.GetLstRedPointLevel();
		if (lstRedPointLevel != null && lstRedPointLevel.Count > 0 && UEGlobal.GetHostPlayer() != null && UEGlobal.IsLimited(lstRedPointLevel[0].welfare_recharge))
		{
			return false;
		}
		if (UEGlobal.GetWelfareMan() != null)
		{
			return UEGlobal.GetWelfareMan().CheckNormalActivitysInData(WelfareShowType.WELFARE_RECHARGE);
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
		DlgChargeMain dialog3 = UEGlobal.GetUIMan().GetDialog<DlgChargeMain>();
		if (dialog3 != null)
		{
			AddBtn(dialog3.GetCell(DlgChargeMain.ChargeTab.WELFARE_RECHARE));
		}
	}

	public override DlgButton.RedPointType GetRedPointType()
	{
		return DlgButton.RedPointType.Yellow;
	}
}
