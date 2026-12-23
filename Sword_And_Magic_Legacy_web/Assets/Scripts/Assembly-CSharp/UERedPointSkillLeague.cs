using System.Collections.Generic;

public class UERedPointSkillLeague : UERedPointBase
{
	public override bool CanShow()
	{
		List<UIDataRedPointLevel> lstRedPointLevel = UIDataUtil.GetLstRedPointLevel();
		if (lstRedPointLevel != null && lstRedPointLevel.Count > 0 && UEGlobal.GetHostPlayer() != null && UEGlobal.IsLimited(lstRedPointLevel[0].skill_limit))
		{
			return false;
		}
		if (UEGlobal.GetSkillBloodMan() != null)
		{
			return UEGlobal.GetSkillBloodMan().CanUnlockOrUpgrade();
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
			AddBtn(dialog2.GetBloodSkillTab());
		}
		DlgSkillPerfusionTab dialog3 = UEGlobal.GetUIMan().GetDialog<DlgSkillPerfusionTab>();
		if (dialog3 != null)
		{
			AddBtn(dialog3.GetBloodSkillTab());
		}
	}
}
