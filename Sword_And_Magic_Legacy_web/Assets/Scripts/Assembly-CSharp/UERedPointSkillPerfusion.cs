public class UERedPointSkillPerfusion : UERedPointBase
{
	public override bool CanShow()
	{
		if (UEGlobal.IsLimited(74))
		{
			return false;
		}
		if (UEGlobal.GetSkillBloodMan() != null)
		{
			return UEGlobal.GetSkillBloodMan().CanDoSkillPerfusion();
		}
		return true;
	}

	protected override void SetRedPointBtns()
	{
		DlgSkillMain dialog = UEGlobal.GetUIMan().GetDialog<DlgSkillMain>();
		if (dialog != null)
		{
			AddBtn(dialog.GetBloodSkillTab());
		}
		DlgSkillPerfusionTab dialog2 = UEGlobal.GetUIMan().GetDialog<DlgSkillPerfusionTab>();
		if (dialog2 != null)
		{
			AddBtn(dialog2.GetSkillPerfusionTab());
		}
	}
}
