using System.Collections.Generic;

public class UERedPointSkillBlood : UERedPointBase
{
	public override bool CanShow()
	{
		List<UIDataRedPointLevel> lstRedPointLevel = UIDataUtil.GetLstRedPointLevel();
		if (lstRedPointLevel != null && lstRedPointLevel.Count > 0 && UEGlobal.GetHostPlayer() != null && UEGlobal.IsLimited(lstRedPointLevel[0].league_skill_limit))
		{
			return false;
		}
		if (UEGlobal.GetSkillLeagueMan() != null)
		{
			return UEGlobal.GetSkillLeagueMan().CanUnlockOrUpgrade();
		}
		return true;
	}

	protected override void SetRedPointBtns()
	{
		DlgLeagueInfoMain dialog = UEGlobal.GetUIMan().GetDialog<DlgLeagueInfoMain>();
		if (dialog != null)
		{
			AddBtn(dialog.GetSkillTab());
		}
	}
}
