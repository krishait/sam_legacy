public class DlgPassiveSkillCell : DlgTabCell
{
	public UISprite _skillIcon;

	public UESkillPassive SkillData;

	public void Init(UESkillPassive skill)
	{
		if (skill == null)
		{
			return;
		}
		SkillData = skill;
		UEPassiveSkillMan passiveSkillMan = UEGlobal.GetPassiveSkillMan();
		if (passiveSkillMan == null)
		{
			DisableAll();
			if (_skillIcon != null)
			{
				_skillIcon.gameObject.SetActive(false);
			}
			return;
		}
		if (_skillIcon == null)
		{
			_skillIcon = UEMonoTools.GetComponentInChildrenByName<UISprite>(base.gameObject, "Icon");
		}
		if (_skillIcon != null)
		{
			UEUITools.SetSpriteName(_skillIcon, UESkill.GetIconName((uint)SkillData.GetSkillID()));
			_skillIcon.SetGray(SkillData.IsLocked());
		}
		ShowRedPoint(SkillData.CanUnlockOrUpgrade());
	}

	private void DisableAll()
	{
		ShowRedPoint(false);
	}

	public override void OnClickCell()
	{
		if (SkillData != null)
		{
			if (SkillData.GetSkillID() > 0)
			{
				base.OnClickCell();
			}
			else
			{
				UEGlobal.ShowNotify("no rune");
			}
		}
	}
}
