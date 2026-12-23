using System.Collections.Generic;

public class UERedPointSkillPassive : UERedPointBase
{
	private const int OFF_LV = 20;

	public override bool CanShow()
	{
		List<UIDataRedPointLevel> lstRedPointLevel = UIDataUtil.GetLstRedPointLevel();
		if (lstRedPointLevel != null && lstRedPointLevel.Count > 0 && UEGlobal.GetHostPlayer() != null && UEGlobal.IsLimited(lstRedPointLevel[0].passive_skill_limit))
		{
			return false;
		}
		if (UEGlobal.GetPassiveSkillMan() != null)
		{
			return UEGlobal.GetPassiveSkillMan().CheckPassiveSkillUpGrade(20);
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
			AddBtn(dialog2.GetPassiveSkillTab());
		}
	}
}
