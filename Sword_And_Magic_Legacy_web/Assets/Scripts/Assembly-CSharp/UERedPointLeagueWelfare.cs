using System.Collections.Generic;

public class UERedPointLeagueWelfare : UERedPointBase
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
			return UEGlobal.GetSkillLeagueMan().CanGetLeagueAward();
		}
		return true;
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
			AddBtn(dialog2.ButtonLeague);
		}
		DlgLeagueMain dialog3 = UEGlobal.GetUIMan().GetDialog<DlgLeagueMain>();
		if (dialog3 != null)
		{
			AddBtn(dialog3.GetLeagueTab());
		}
		DlgLeagueInfoMain dialog4 = UEGlobal.GetUIMan().GetDialog<DlgLeagueInfoMain>();
		if (dialog4 != null)
		{
			AddBtn(dialog4.GetSkillTab());
		}
		DlgLeagueSkill dialog5 = UEGlobal.GetUIMan().GetDialog<DlgLeagueSkill>();
		if (dialog5 != null)
		{
			AddBtn(dialog5.GetLeagueWelfareBtn);
		}
	}

	public override DlgButton.RedPointType GetRedPointType()
	{
		return DlgButton.RedPointType.Yellow;
	}
}
