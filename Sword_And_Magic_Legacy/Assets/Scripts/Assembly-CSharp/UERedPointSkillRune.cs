using System.Collections.Generic;

public class UERedPointSkillRune : UERedPointBase
{
	public override bool CanShow()
	{
		List<UIDataRedPointLevel> lstRedPointLevel = UIDataUtil.GetLstRedPointLevel();
		if (lstRedPointLevel != null && lstRedPointLevel.Count > 0 && UEGlobal.GetHostPlayer() != null && UEGlobal.IsLimited(lstRedPointLevel[0].skill_limit))
		{
			return false;
		}
		if (UEGlobal.GetSkillRuneMan() != null)
		{
			return UEGlobal.GetSkillRuneMan().CanUnlockOrUpgradeRune();
		}
		return true;
	}

	protected override void SetRedPointBtns()
	{
		DlgMainMenu dialog = UEGlobal.GetUIMan().GetDialog<DlgMainMenu>();
		if (dialog != null)
		{
			AddBtn(dialog._skillButton);
		}
		DlgSkillMain dialog2 = UEGlobal.GetUIMan().GetDialog<DlgSkillMain>();
		if (dialog2 != null)
		{
			AddBtn(dialog2.GetActiveSkillTab());
		}
	}
}
